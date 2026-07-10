using System.Threading.Tasks;
using PMS.API.Models.DTOs;

namespace PMS.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task ChangePasswordAsync(ChangePasswordDto dto);
    }
}
