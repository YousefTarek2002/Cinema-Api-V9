using System.ComponentModel.DataAnnotations;

namespace Cinema_Api_V9.DTOs.Request
{
    public class ResendEmailConfirmationRequest
    {
        [Required]
        public string UserNameOREmail { get; set; } = string.Empty;
    }
}
