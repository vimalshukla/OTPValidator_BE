using VertivAssessment.Models;

namespace VertivAssessment.Repositories
{
    public interface IOtpRepository
    {
        void SaveOtp(string userId, string otp, DateTime generatedAt);
        (string Otp, DateTime GeneratedAt)? GetOtp(string userId);
        void RemoveOtp(string userId);
    }

    public class OtpRepository : IOtpRepository
    {
        static readonly Dictionary<string, (string Otp, DateTime GeneratedAt)> _otpStore = new();

        public void SaveOtp(string userId, string otp, DateTime generatedAt)
        {
            _otpStore[userId] = (otp, generatedAt);
        }

        public (string Otp, DateTime GeneratedAt)? GetOtp(string userId)
        {
            if (_otpStore.TryGetValue(userId, out var value))
                return value;
            return null;
        }

        public void RemoveOtp(string userId)
        {
            _otpStore.Remove(userId);
        }
    }
}
