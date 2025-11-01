using GredProject.Services.DTOs.AuthDTOs;
using GredProject.Services.DTOs.DoctorsDTOs;
using GredProject.Services.DTOs.PatientsDtos;

namespace GredProject.Services.IServices
{
    public interface IAuthServices
    {
        Task<string> RegisterDoctorAsync(RegisterDoctorDTOs registerDoctorDTOs);
        Task<UserDTos> LoginAsync(LoginDTOs loginDTOs);
        Task<string> ConfirmEmailAsync(ConfirmEmailDTOs confirmEmailDTOs);
        Task ForgetPasswordAsync(ForgetPasswordDTOs forgetPasswordDTOs);
        Task RestPassword(RestPasswordDto restPasswordDto);
    }
}
