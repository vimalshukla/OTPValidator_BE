namespace VertivAssessment.Models
{
    public class OtpRequest
    {
        public string UserId { get; set; } = string.Empty;
        public DateTime RequestTime { get; set; }
    }

    public class OtpResponse
    {
        public string Otp { get; set; } = string.Empty;
        public int RemainingSeconds { get; set; }
    }

    public class OtpValidationRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string Otp { get; set; } = string.Empty;
    }

    public class OtpValidationResponse
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
