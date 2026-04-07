using Store.Services.Services.UserService.Dtos;


namespace Store.Services.Services.UserService
{
    public interface IUserService
    {
        Task<UserDto> LoginAsync(LoginDto loginDto);
        Task<UserDto> RegisterAsync(RegisterDto registerDto);

    }
}
