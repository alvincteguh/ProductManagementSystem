using System;
using PMS.API.Models;

namespace PMS.API.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
        DateTime GetExpiryUtc();
    }
}
