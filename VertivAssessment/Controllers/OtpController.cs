using Microsoft.AspNetCore.Mvc;
using VertivAssessment.Models;
using VertivAssessment.Services;

namespace VertivAssessment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OtpController : ControllerBase
    {
        private readonly IOtpService _otpService;

        public OtpController(IOtpService otpService)
        {
            _otpService = otpService;
        }

        [HttpPost("generate")]
        public ActionResult<OtpResponse> Generate([FromBody] OtpRequest request)
        {
            var response = _otpService.GenerateOtp(request);
            return Ok(response);
        }

        [HttpPost("validate")]
        public ActionResult<OtpValidationResponse> Validate([FromBody] OtpValidationRequest request)
        {
            var response = _otpService.ValidateOtp(request);
            return Ok(response);
        }
    }
}
