using System;
using Microsoft.Extensions.Options;
using VertivAssessment.Models;
using VertivAssessment.Repositories;
using VertivAssessment.Services;
using Xunit;

namespace VertivAssessment.Tests.Services
{
    public class OtpServiceTests
    {
        private static OtpService CreateService(IOtpRepository repo, int validitySeconds = 30)
        {
            var options = Options.Create(new OtpOptions { OtpValiditySeconds = validitySeconds });
            return new OtpService(repo, options);
        }

        [Fact]
        public void GenerateOtp_ReturnsSixDigitOtpAndThirtySeconds()
        {
            var repo = new OtpRepository();
            var otpService = CreateService(repo);
            var request = new OtpRequest { UserId = "userA", RequestTime = DateTime.UtcNow };

            var result = otpService.GenerateOtp(request);

            Assert.NotNull(result);
            Assert.Equal(6, result.Otp.Length);
            Assert.Equal(30, result.RemainingSeconds);
        }

        [Fact]
        public void ValidateOtp_ReturnsValid_WhenOtpIsCorrect()
        {
            var repo = new OtpRepository();
            var otpService = CreateService(repo);
            var request = new OtpRequest { UserId = "userB", RequestTime = DateTime.UtcNow };
            var generated = otpService.GenerateOtp(request);
            var validation = new OtpValidationRequest { UserId = "userB", Otp = generated.Otp };

            var result = otpService.ValidateOtp(validation);

            Assert.True(result.IsValid);
            Assert.Equal("OTP is valid.", result.Message);
        }

        [Fact]
        public void ValidateOtp_ReturnsInvalid_WhenOtpIsWrong()
        {
            var repo = new OtpRepository();
            var otpService = CreateService(repo);
            var request = new OtpRequest { UserId = "userC", RequestTime = DateTime.UtcNow };
            otpService.GenerateOtp(request);
            var validation = new OtpValidationRequest { UserId = "userC", Otp = "999999" };

            var result = otpService.ValidateOtp(validation);

            Assert.False(result.IsValid);
            Assert.Equal("Invalid OTP.", result.Message);
        }

        [Fact]
        public void ValidateOtp_ReturnsInvalid_WhenOtpIsExpired()
        {
            var repo = new OtpRepository();
            var otpService = CreateService(repo);
            var request = new OtpRequest { UserId = "userD", RequestTime = DateTime.UtcNow.AddSeconds(-40) };
            var otp = otpService.GenerateOtp(request).Otp;
            repo.SaveOtp("userD", otp, DateTime.UtcNow.AddSeconds(-40));
            var validation = new OtpValidationRequest { UserId = "userD", Otp = otp };

            var result = otpService.ValidateOtp(validation);

            Assert.False(result.IsValid);
            Assert.Equal("OTP expired.", result.Message);
        }

        [Fact]
        public void ValidateOtp_ReturnsInvalid_WhenOtpNotFound()
        {
            var repo = new OtpRepository();
            var otpService = CreateService(repo);
            var validation = new OtpValidationRequest { UserId = "ghost", Otp = "123456" };

            var result = otpService.ValidateOtp(validation);

            Assert.False(result.IsValid);
            Assert.Equal("OTP not found.", result.Message);
        }
    }
}
