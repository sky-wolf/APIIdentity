using System.ComponentModel.DataAnnotations;

namespace IdentityApi.Models.Dtos
{
    public class CreateCustomerDto
    {
#nullable disable
        [Required]
        public bool Organisator { get; set; } = false;

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; } = string.Empty;

        [Required]
        [Compare("Password")]
        [DataType(DataType.Password)]
        public string? ConfirmPassword { get; set; } = string.Empty;
    }
#nullable enable
}
