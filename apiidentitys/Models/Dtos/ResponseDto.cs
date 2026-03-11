using System.ComponentModel.DataAnnotations;

namespace IdentityApi.Models.Dtos
{
    public class ResponseDto
    {
#nullable enable
        public object? Result { get; set; }
        public bool? IsSuccess { get; set; } = false;
        public string? Message { get; set; } = string.Empty;
#nullable disable
    }
}
