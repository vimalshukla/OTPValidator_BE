using VertivAssessment.Models;

namespace VertivAssessment.Services
{
    public interface IOtpService
    {
        OtpResponse GenerateOtp(OtpRequest request);
        OtpValidationResponse ValidateOtp(OtpValidationRequest request);
    }
}