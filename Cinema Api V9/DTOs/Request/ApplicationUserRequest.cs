using System.ComponentModel.DataAnnotations;

namespace Cinema_Api_V9.DTOs.Request
{
    public class ApplicationUserRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        [DataType(DataType.EmailAddress), Editable(false)]
        public string Email { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        public string? CurrentPassword { get; set; }
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }
    }
}
