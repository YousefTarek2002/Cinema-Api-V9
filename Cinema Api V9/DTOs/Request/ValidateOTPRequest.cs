using System.ComponentModel.DataAnnotations;

namespace Cinema_Api_V9.DTOs.Request
{
    public class ValidateOTPRequest
    {
        [Required]
        public string OTP { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
    }
}
