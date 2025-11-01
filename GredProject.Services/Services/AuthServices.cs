using Domain.Models.DoctorModuls;
using GredProject.DataAccess.Data.DbContexts;
using GredProject.DataAccess.UnitOfWorkImplement;
using GredProject.Services.DTOs.AuthDTOs;
using GredProject.Services.DTOs.DoctorsDTOs;
using GredProject.Services.Email;
using GredProject.Services.EmailService;
using GredProject.Services.IServices;
using LungCare.Data.Data.Models.DoctorModuls;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
public class AuthServices(UserManager<ApplicationUser> _userManager, IConfiguration _configuration, IMailService _mailService, IUnitOfWork _unitOfWork) : IAuthServices
{

    //Login(Doctor - Patient)
    public async Task<UserDTos> LoginAsync(LoginDTOs loginDTOs)
    {
        ApplicationUser? user = await _userManager.FindByEmailAsync(loginDTOs.Email);

        if (user == null)
            user = await _userManager.FindByNameAsync(loginDTOs.Email);

        if (user == null)
            throw new Exception("Invalid email or username.");

        var passwordIsValid = await _userManager.CheckPasswordAsync(user, loginDTOs.Password);
        if (!passwordIsValid)
            throw new Exception("Invalid password.");

        return new UserDTos
        {
            Email = user.Email!,
            DisplayName = user.UserName!,
            Token = await GenerateJwtToken(user)
        };
    }
   
    //Doctor Register
    public async Task<string> RegisterDoctorAsync(RegisterDoctorDTOs registerDoctorDTOs)
    {
        if (await _userManager.FindByEmailAsync(registerDoctorDTOs.Email) is not null)
            throw new Exception("Email is already in use");

        if (await _userManager.FindByNameAsync(registerDoctorDTOs.UserName) is not null)
            throw new Exception("Username is already in use");

        var user = new ApplicationUser
        {
            Email = registerDoctorDTOs.Email,
            PhoneNumber = registerDoctorDTOs.PhoneNumber,
            UserName = registerDoctorDTOs.UserName,
            Address = registerDoctorDTOs.Address!,
            EmailConfirmed = false
        };

        var result = await _userManager.CreateAsync(user, registerDoctorDTOs.Password);
        if (!result.Succeeded)
            throw new Exception($"User registration failed: " +
                $"{string.Join(", ", result.Errors.Select(e => e.Description))}");


        // Add Role
        await _userManager.AddToRoleAsync(user, "Doctor");
        // Add to PendingDoctor
        var pendingdoctor = new PendingDoctor()
        {
            UserId = user.Id,
            FullName = registerDoctorDTOs.FullName,
            NationalId = registerDoctorDTOs.NationalId,
            MedicalLicense = registerDoctorDTOs.MedicalLicense,
            DateOfBirth = registerDoctorDTOs.DateOfBirth
        };

        var pendingRepo = _unitOfWork.GetRepository<PendingDoctor, int>();
        await pendingRepo.AddAsync(pendingdoctor);
        await _unitOfWork.SaveChangesAsync();

        // ConfirmEmail
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var confirmationLink =
            $"{_configuration["FlutterSettings:URL"]}/confirm-email?email={user.Email}&token={Uri.EscapeDataString(token)}";

        await _mailService.SendEmailAsync(new EmailMessage
        {
            To = user.Email!,
            Subject = "Confirm your email",
            Body = confirmationLink
        });

        return "Registration successful! Please check your email to confirm your account.";
    }
    //Confirm Email
    public async Task<string> ConfirmEmailAsync(ConfirmEmailDTOs confirmEmailDTOs)
    {

        var user = await _userManager.FindByEmailAsync(confirmEmailDTOs.Email);
        if (user == null)
            throw new Exception("User not found. Please register first.");


        var result = await _userManager.ConfirmEmailAsync(user, confirmEmailDTOs.Token);
        if (!result.Succeeded)
            throw new Exception("Email confirmation failed. Please try again or request a new link.");


        var roles = await _userManager.GetRolesAsync(user);

        if (roles.Contains("Doctor"))
        {
            var pendingRepo = _unitOfWork.GetRepository<PendingDoctor, int>();
            var doctorRepo = _unitOfWork.GetRepository<Doctor, int>();

            var pendingDoctor = await pendingRepo
                .GetTable().FirstOrDefaultAsync(p => p.UserId == user.Id);

            if (pendingDoctor == null)
                return "No pending doctor data found for this user.";

            var doctor = new Doctor
            {
                UserId = user.Id,
                FullName = pendingDoctor.FullName,
                NationalId = pendingDoctor.NationalId,
                MedicalLicense = pendingDoctor.MedicalLicense,
                DateOfBirth = pendingDoctor.DateOfBirth,
            };

            await doctorRepo.AddAsync(doctor);
            pendingRepo.Delete(pendingDoctor);
            await _unitOfWork.SaveChangesAsync();
        }
        else if (roles.Contains("Patient"))
        {
            // نفس فكرة pending patient
        }

        return "Email confirmed successfully. You can now log in.";
    }

    //Forget Password
    public async Task ForgetPasswordAsync(ForgetPasswordDTOs forgetPasswordDTOs)
    {
        var user = await _userManager.FindByEmailAsync(forgetPasswordDTOs.Email);
        if (user == null)
            throw new Exception("User with the provided email does not exist.");
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        var resetPasswordUrl =
           $"{_configuration["FulterSettings:URL"]}/reset-password?email={user.Email}&token={Uri.EscapeDataString(token)}";
        var mail = new EmailMessage
        {
            To = user.Email!,
            Subject = "Reset Your Password",
            Body = resetPasswordUrl
        };
        await _mailService.SendEmailAsync(mail);

    }
    //Reset Password
    public async Task RestPassword(RestPasswordDto restPasswordDto)
    {
        if (string.IsNullOrWhiteSpace(restPasswordDto.Email) ||
       string.IsNullOrWhiteSpace(restPasswordDto.Token) ||
       string.IsNullOrWhiteSpace(restPasswordDto.NewPassword))
        {
            throw new ArgumentException("All fields (Email, Token, NewPassword) are required.");
        }
        restPasswordDto.Token = Uri.UnescapeDataString(restPasswordDto.Token);
        var user = await _userManager.FindByEmailAsync(restPasswordDto.Email);
        if (user == null)
            throw new Exception("User with the provided email does not exist.");
        var result = await _userManager.ResetPasswordAsync(user, restPasswordDto.Token, restPasswordDto.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Password reset failed: {errors}");
        }

    }


    #region Private Method
    private async Task<string> GenerateJwtToken(ApplicationUser user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Email , user.Email!),
            new Claim(ClaimTypes.Name , user.UserName!),
            new Claim(ClaimTypes.NameIdentifier , user.Id)
        };

        var roles = await _userManager.GetRolesAsync(user);
        foreach (var Role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, Role));
        }
        var secKey = _configuration["JWTOptions:SecretKey"];
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secKey!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _configuration["JWTOptions:validIssuer"],
            audience: _configuration["JWTOptions:validAudience"],
            claims: claims,
            expires: DateTime.Now.AddDays(7),
            signingCredentials: creds
            );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    #endregion
}
