using IdentityApi.Models.Dtos;

namespace IdentityApi.Services.Interfaces
{
    public interface IAuthService
    {

#nullable enable
        public Task<ResponseDto?> AddUsersAsync(CreateCustomerDto? create);
        public Task<ResponseDto?> LoginAsync(LoginDto login);
        public Task<string?> CreateTokenAsync(string? username);
        public Task<bool?> UserExistsAsync(string? username);

        public void CreatePasswordHash(string? password, out byte[] passwordHash, out byte[] passwordSalt);
        public bool VerifyPasswordHash(string? password, byte[]? passwordHash, byte[]? passwordSalt);
#nullable disable
    }
}
