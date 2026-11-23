
using FundRise.Core.DTOs;

namespace FundRise.Core.Repostiory
{
    public interface IUserService
    {
        Task<UserResponseDto> RegisterBackerAsync(RegisterBackerDto dto);
    }
}

