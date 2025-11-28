using System.ComponentModel.DataAnnotations;

namespace Cinema_Api_V9.DTOs.Request
{
    public class CreateBookingDto
    {
        [Required]
        public string UserId { get; set; }

        [Required]
        public int MovieId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;
    }
}
