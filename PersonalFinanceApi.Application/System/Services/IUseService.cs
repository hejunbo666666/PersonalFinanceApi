using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Application.System.Services
{
    public interface IUseService
    {
        Task<bool> ChangePasswordAsync(string userId, ChangePasswordRequest request);
        Task<string> CheckLoginAsync(LoginRequest request);
        Task<UserDataSummaryDto> GetUserDataSummaryAsync(string userId);
        Task<UserInfoDto> GetUserInfoAsync(string userId);
        Task<bool> IsPasswordRight(string password, string passwordHash);
        Task<RegisterResponse> RegisterAsync(RegisterRequest request);
        Task<bool> UpdateAvatarAsync(string userId, IFormFile file);
        Task<bool> UpdateUserInfoAsync(string userId, UpdateUserInfoRequest request);
        Task<bool> UpdateUserPreferenceAsync(string userId, UpdateUserPreferenceRequest request);

        Task<List<UserCategoriesDto>> GetUserCategoriesAsync(string userId);

        Task<bool> AddUserCategoryAsync(string userId, AddUserCategoryRequest request);
    }
}
