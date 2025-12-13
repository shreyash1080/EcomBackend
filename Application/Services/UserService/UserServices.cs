using Application.Interfaces.ECommerce.Users;
using Application.Models;
using AutoMapper;
using Common.HelperFunctions;
using Core.Entities.Ecommerce.data;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Core.Interfaces;
using Common.Response;

namespace Application.Service.UserService
{
    public class UserService : IUserServices
    {
        private readonly IUserRepository _repository;
        private readonly ILogger<UserService> _logger;
        private readonly IConfiguration configuration;

        public UserService(IUserRepository repository, IMapper mapper, ILogger<UserService> logger, IConfiguration configuration)
        {
            _repository = repository;
            _logger = logger;
            this.configuration = configuration;
        }

        public async Task<string> GetUserLoginServiceAsync(string email, string password,string expectedRole)
        {
            UserHelperFunc.ValidateCredentials(email, password);
            try
            {
                var existingUser = await _repository.GetUserLoginAsync(email, password);

                if (existingUser == null)
                {
                    _logger.LogWarning("Invalid login attempt for email: {Email}", email);
                    return "Invalid credentials";
                }
                if (!string.Equals(existingUser.Role, expectedRole, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("Unauthorized role access for user {Email}. Expected: {Expected}, Actual: {Actual}",
                        email, expectedRole, existingUser.Role);
                    return "Unauthorized access for this portal";
                }

                var claims = new[]
                {
                   new Claim(JwtRegisteredClaimNames.Sub, configuration["Jwt:Subject"] ?? string.Empty),
                   new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                   new Claim("email", existingUser.Email.ToString()),
                   new Claim("user_id", existingUser.UserId.ToString()),
                   new Claim("firstName",existingUser.FirstName.ToString()),
                   new Claim("lastName",existingUser.LastName.ToString()),
                   new Claim(ClaimTypes.Role, existingUser.Role)
               };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"] ?? string.Empty));
                var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);



                var token = new JwtSecurityToken(
                    issuer: configuration["Jwt:Issuer"],
                    audience: configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(900),
                    signingCredentials: signIn
                );

                string tokenValue = new JwtSecurityTokenHandler().WriteToken(token);


                return tokenValue;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Authentication error");
                return "Authentication failed";
            }
        }

        public async Task<ServiceResponse<ResponseUserModel>> AddUsersAsync(UserModel user)
        {
            // Map UserModel to Users entity
            var userEntity = new User
            {
                Email = user.Email,
                PasswordHash = UserHelperFunc.HashPassword(user.Password), // Ensure password is hashed
                FirstName = user.FirstName,
                LastName = user.LastName,
            };

            // Call repository to add user
            var addedUser = await _repository.AddUsersAsync(userEntity);
            if (addedUser != null)
            {
                _logger.LogInformation($"User created successfully.");
            }
            else
            {
                _logger.LogError($"Failed to created user in DB ");
                return new ServiceResponse<ResponseUserModel>
                {
                    Data = null,
                    Message = "Failed to create user.",
                    Success = false
                };
            }
            return new ServiceResponse<ResponseUserModel>
            {
                Data = new ResponseUserModel {
                    Email = addedUser.Email,
                    FirstName = addedUser.FirstName,
                    LastName = addedUser.LastName,
                    AddressId = addedUser.AddressId
                },
                Message = "User added successfully.",
                Success = true
            };
            
        }       
    }
}
