using LiveRoom.Core.DTOs;

namespace LiveRoom.Core.Interfaces
{
    public interface IAccountService
    {
        Task<AccountResultDto> RegisterAsync(RegisterDto dto);
        Task<AccountResultDto> LoginAsync(LoginDto dto);
        Task LogoutAsync();
    }
}
