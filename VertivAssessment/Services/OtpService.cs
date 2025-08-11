using VertivAssessment.Models;
using VertivAssessment.Repositories;
using Microsoft.Extensions.Options;

namespace VertivAssessment.Services
{
    public class OtpService : IOtpService
    {
        private readonly IOtpRepository _repository;
        private readonly int _otpValiditySeconds;

        public OtpService(IOtpRepository repository, IOptions<OtpOptions> options)
        {
            _repository = repository;
            _otpValiditySeconds = options.Value.OtpValiditySeconds;
        }

        public OtpResponse GenerateOtp(OtpRequest request)
        {
            var now = DateTime.UtcNow;
            var otp = GenerateOtpValue(request.UserId, request.RequestTime);
            _repository.SaveOtp(request.UserId, otp, now);
            return new OtpResponse
            {
                Otp = otp,
                RemainingSeconds = _otpValiditySeconds
            };
        }

        public OtpValidationResponse ValidateOtp(OtpValidationRequest request)
        {
            var record = _repository.GetOtp(request.UserId);
            if (record == null)
                return new OtpValidationResponse { IsValid = false, Message = "OTP not found." };
            var (otp, generatedAt) = record.Value;
            var now = DateTime.UtcNow;
            if ((now - generatedAt).TotalSeconds > _otpValiditySeconds)
            {
                _repository.RemoveOtp(request.UserId);
                return new OtpValidationResponse { IsValid = false, Message = "OTP expired." };
            }
            if (request.Otp != otp)
                return new OtpValidationResponse { IsValid = false, Message = "Invalid OTP." };
            _repository.RemoveOtp(request.UserId);
            return new OtpValidationResponse { IsValid = true, Message = "OTP is valid." };
        }

        /// <summary>
        /// Generates a one-time password (OTP) value based on the specified user ID and request time.
        /// </summary>
        /// <remarks>The generated OTP is deterministic based on the combination of the user ID and
        /// request time. Ensure that the <paramref name="requestTime"/> is accurate to avoid generating incorrect
        /// OTPs.</remarks>
        /// <param name="userId">The unique identifier of the user for whom the OTP is being generated. Cannot be null or empty.</param>
        /// <param name="requestTime">The timestamp used to generate the OTP. This ensures the OTP is time-sensitive.</param>
        /// <returns>A six-digit OTP value as a string. The OTP is derived from the user ID and request time.</returns>
        private string GenerateOtpValue(string userId, DateTime requestTime)
        {
            var input = $"{userId}:{requestTime:yyyyMMddHHmmss}";
            var hash = input.GetHashCode();
            return Math.Abs(hash % 1000000).ToString("D6");
        }
    }
}
