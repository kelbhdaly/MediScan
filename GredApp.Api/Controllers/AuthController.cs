using GredProject.Services.DTOs.AuthDTOs;
using GredProject.Services.DTOs.DoctorsDTOs;
using GredProject.Services.DTOs.PatientsDtos;
using GredProject.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GredApp.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IServiceManager _serviceManager) : ControllerBase
    {
      
        [HttpPost("DoctorRegister")]
        public async Task<IActionResult> RegisterDoctor([FromForm] RegisterDoctorDTOs registerDTOs)
        {
            try
            {
               var result = await _serviceManager.AuthServices.RegisterDoctorAsync(registerDTOs);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
        [HttpPost("Login")]
        public async Task<ActionResult<UserDTos>> Login([FromBody] LoginDTOs loginDTOs)
        {
            try
            {
                var result = await _serviceManager.AuthServices.LoginAsync(loginDTOs);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
        [HttpPost("ConfirmEmail")]
        public async Task<ActionResult> ConfirmEmail([FromBody] ConfirmEmailDTOs confirmEmailDTOs)
        {
            try
            {
                confirmEmailDTOs.Token = Uri.UnescapeDataString(confirmEmailDTOs.Token);
                await _serviceManager.AuthServices.ConfirmEmailAsync(confirmEmailDTOs);
                return Ok(new { Message = "Email confirmed successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("ForgetPassword")]
        public async Task<ActionResult> ForgetPassword([FromBody] ForgetPasswordDTOs forgetPasswordDT)
        {
            try
            {
                await _serviceManager.AuthServices.ForgetPasswordAsync(forgetPasswordDT);
                return Ok(new { Message = "Password reset email sent successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
        [HttpPost("RestPassword")]
        public async Task<ActionResult> RestPassword([FromBody] RestPasswordDto restPasswordDto)
        {
            try
            {
                await _serviceManager.AuthServices.RestPassword(restPasswordDto);
                return Ok(new { Message = "Password has been reset successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
