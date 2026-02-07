using System.ComponentModel.DataAnnotations;

namespace projectbackend.DTOs{
     public class registerDTO{    
        [Required]
        [MaxLength(100)]
        public string MatricNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Password { get; set; } = string.Empty;
    }
}