using IdentityApi.Data;
using IdentityApi.Models;
using IdentityApi.Models.Dtos;
using IdentityApi.Services.Interfaces;
using System.Security.Cryptography;

namespace IdentityApi.Services
{
#nullable disable
    public class AuthService : IAuthService
    {
        //    //private readonly ILogger _logger;
        //    //private readonly Task<ResponseDto> _responseDto;
        private readonly APIDbContext _context;
        private readonly ITokenGenerator _tokenService;


        public AuthService(/*ILogger<AuthService> logger,*/ APIDbContext context, ITokenGenerator tokenService = null)
        {
            //_logger = logger;
            _context = context;
            _tokenService = tokenService;
        }

        //    public Task<ResponseDto> AddUsersAsync(CreateCustomerDto create)
        //    {
        //        CreatePasswordHash(create.Password, out byte[] passwordHash, out byte[] passwordSalt);

        //        ApplicationUser user = new ApplicationUser
        //        {
        //            Name = create.Name,
        //            Email = create.Email,
        //            PasswordHash = passwordHash,
        //            PasswordSalt = passwordSalt
        //        };

        //        _context.AddAsync(user);
        //        _context.SaveChangesAsync();

        //        return new Task<ResponseDto>(() => new ResponseDto() 
        //        {
        //                Result = user,
        //                IsSuccess = true
        //        });

        //    }

        //    public Task<string> CreateTokenAsync(string username)
        //    {
        //        throw new NotImplementedException();
        //    }

        //    public Task<bool> LoginAsync(string username, string password)
        //    {
        //        throw new NotImplementedException();
        //    }

        //    public Task<bool> UserExistsAsync(string username)
        //    {
        //        throw new NotImplementedException();
        //    }

        //    public bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        //    {
        //        using (HMACSHA512 hmac = new HMACSHA512(passwordHash))
        //        {
        //            var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password!));
        //            for (int i = 0; i < computedHash.Length; i++)
        //            {
        //                if (computedHash[i] != passwordHash[i]) return false;
        //            }
        //            return true;
        //        }
        //    }

        //    public void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        //    {
        //        using (HMACSHA512 hmac = new HMACSHA512())
        //        {
        //            passwordSalt = hmac.Key;
        //            passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password!));
        //        }
        //    }

        //    Task<bool?> IAuthService.LoginAsync(string username, string password)
        //    {
        //        throw new NotImplementedException();
        //    }

        //    //private string GetCurrentUser()
        //    //{

        //    //}
        public Task<ResponseDto> AddUsersAsync(CreateCustomerDto create)
        {
            throw new NotImplementedException();
        }

        public void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            throw new NotImplementedException();
        }

        public Task<string> CreateTokenAsync(string username)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseDto> LoginAsync(LoginDto login)
        {
            ResponseDto response = new();
            try
            {
                response.Result = await _context.ApplicationUsers.FindAsync(login);
            }
            catch (Exception ex) 
            {
                return response;
            }
            return response;
        }

        public Task<bool?> UserExistsAsync(string username)
        {
            throw new NotImplementedException();
        }

        public bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            throw new NotImplementedException();
        }
    }
#nullable enable
}
