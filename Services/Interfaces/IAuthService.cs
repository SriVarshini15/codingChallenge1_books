using BookApi.DTOs.UserDTOs;

namespace BookApi.Services.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterUserDto dto);

        Task<LoginResponseDto> LoginAsync(LoginDto dto);
    }
}