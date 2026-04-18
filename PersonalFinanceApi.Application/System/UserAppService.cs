

using PersonalFinanceApi.Application.System.Services;
using System.Security.Claims;

namespace PersonalFinanceApi.Application.System
{
    public class UserAppService : IDynamicApiController
    {
        private readonly IUseService _userService;

        public UserAppService(IUseService userService)
        {
            _userService = userService;
        }

        /// <summary>
        ///  登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<string> Login(LoginRequest request)
        {
            return await _userService.CheckLoginAsync(request);
        }


        /// <summary>
        /// 用户注册
        /// </summary>
        public async Task<RegisterResponse> Register(RegisterRequest request)
        {
            return await _userService.RegisterAsync(request);
        }

        /// <summary>
        /// 获取用户信息
        /// </summary>
        [HttpGet]
        public async Task<UserInfoDto> GetUserInfo()
        {
            var userId = App.User?.FindFirstValue("UserId");
            return await _userService.GetUserInfoAsync(userId);
        }

        /// <summary>
        /// 获取用户类别
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<List<UserCategoriesDto>> GetUserCategoriesAsync()
        {
            var userId = App.User?.FindFirstValue("UserId");
            return await _userService.GetUserCategoriesAsync(userId);
        }


        /// <summary>
        /// 新增用户类别
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<bool> AddUserCategoryAsync([FromForm] AddUserCategoryRequest request)
        {
            var userId = App.User?.FindFirstValue("UserId");
            return await _userService.AddUserCategoryAsync(userId, request);
        }

        /// <summary>
        /// 更新用户基本信息
        /// </summary>
        [HttpPut]
        public async Task<bool> UpdateUserInfo(UpdateUserInfoRequest request)
        {
            var userId = App.User?.FindFirstValue("UserId");
            return await _userService.UpdateUserInfoAsync(userId, request);
        }

        /// <summary>
        /// 更新用户头像
        /// </summary>
        [HttpPut]
        public async Task<bool> UpdateAvatar(IFormFile file)
        {
            var userId = App.User?.FindFirstValue("UserId");
            return await _userService.UpdateAvatarAsync(userId, file);
        }

        /// <summary>
        /// 更新用户偏好设置
        /// </summary>
        [HttpPut]
        public async Task<bool> UpdateUserPreference(UpdateUserPreferenceRequest request)
        {
            var userId = App.User?.FindFirstValue("UserId");
            return await _userService.UpdateUserPreferenceAsync(userId, request);
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        [HttpPut]
        public async Task<bool> ChangePassword(ChangePasswordRequest request)
        {

            var userId = App.User?.FindFirstValue("UserId");
            return await _userService.ChangePasswordAsync(userId, request);
        }

        /// <summary>
        /// 获取用户数据统计
        /// </summary>
        [HttpGet]
        public async Task<UserDataSummaryDto> GetUserDataSummary()
        {
            var userId = App.User?.FindFirstValue("UserId");
            return await _userService.GetUserDataSummaryAsync(userId);
        }
    }
}
