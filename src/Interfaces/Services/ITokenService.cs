// Interfaces/Services/ITokenService.cs
using ECommerce.Api.Entities;

namespace ECommerce.Api.Interfaces.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateAccessToken(User user);
    string CreateRefreshToken();
    string Hash(string token);
}