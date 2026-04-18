


namespace PersonalFinanceApi.Application.System.Services
{
    public class UseService : IUseService, ITransient
    {
        private readonly Repository<User> _userRepo;
        private readonly Repository<Transaction> _transactionRepo;
        private readonly Repository<Category> _categoryRepo;

        public UseService(
            Repository<User> userRepo,
            Repository<Transaction> transactionRepo,
            Repository<Category> categoryRepo)
        {
            _userRepo = userRepo;
            _transactionRepo = transactionRepo;
            _categoryRepo = categoryRepo;
        }


        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<string> CheckLoginAsync(LoginRequest request)
        {
            var pwd = BCrypt.Net.BCrypt.HashPassword(request.PassWord);

            var user = await _userRepo.AsQueryable().Where(m => m.Email == request.Email).FirstAsync();
            if (user == null)
            {
                throw Oops.Oh("邮箱不存在！");
            }

            var isPwdRight = await IsPasswordRight(request.PassWord, user.PassWord);

            if (!isPwdRight) throw Oops.Oh("密码错误！");

            var accessToken = JWTEncryption.Encrypt(new Dictionary<string, object>()
            {
                { "UserId", user.Id },
                { "Email",user.Email }
            });
            return accessToken;
        }


        /// <summary>
        /// 获取用户信息
        /// </summary>
        public async Task<UserInfoDto> GetUserInfoAsync(string userId)
        {
            var user = await _userRepo.AsQueryable()
                .Where(m => m.Id == userId)
                .FirstAsync();

            if (user == null)
            {
                throw Oops.Oh("用户不存在！");
            }

            return new UserInfoDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                AvatarUrl = user.AvatarUrl,
                Currency = user.Currency,
                CurrencySymbol = user.CurrencySymbol,
                IsDarkMode = user.IsDarkMode,
                CreatedAt = user.CreatedAt
            };
        }

        /// <summary>
        /// 获取用户类别管理
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<List<UserCategoriesDto>> GetUserCategoriesAsync(string userId)
        {
            var categories = await _categoryRepo.AsQueryable().Where(m=>m.UserId == userId).Select(m=>new UserCategoriesDto
            {
                Id =m.Id,
                Name = m.Name,
                Type = m.Type,
                Icon = m.Icon
            }).ToListAsync();

            return categories;
        }

        /// <summary>
        /// 新增用户类别
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> AddUserCategoryAsync(string userId, AddUserCategoryRequest request)
        {
            var projectRootPath = AppContext.BaseDirectory;

            var avatarFolderPath = Path.Combine(projectRootPath, "Images", "icon");

            // 确保目录存在（不存在则创建）
            if (!Directory.Exists(avatarFolderPath))
            {
                Directory.CreateDirectory(avatarFolderPath);
            }

            // 4. 生成唯一的文件名（避免重复覆盖）
            var fileName = $"{Guid.NewGuid().ToString("N")}{request.Icon.FileName.Substring(request.Icon.FileName.LastIndexOf('.'))}";
            var filePath = Path.Combine(avatarFolderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.Icon.CopyToAsync(stream);
            }

           var category =  new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = request.Name, Type = request.Type, Icon = $"http://10.26.5.61:5001/Images/icon/{fileName}", IsSystem = false, SortOrder = 1 };

            await _categoryRepo.InsertAsync(category);

            return true;
        }
        /// <summary>
        /// 更新用户基本信息
        /// </summary>
        public async Task<bool> UpdateUserInfoAsync(string userId, UpdateUserInfoRequest request)
        {
            var user = await _userRepo.AsQueryable()
                .Where(m => m.Id == userId)
                .FirstAsync();

            if (user == null)
            {
                throw Oops.Oh("用户不存在！");
            }

            // 检查邮箱是否被其他用户使用
            if (user.Email != request.Email)
            {
                var existEmail = await _userRepo.AsQueryable()
                    .Where(m => m.Email == request.Email && m.Id != userId)
                    .AnyAsync();

                if (existEmail)
                {
                    throw Oops.Oh("该邮箱已被使用！");
                }
            }

            user.Name = request.Name;
            user.Email = request.Email;
            user.UpdatedAt = DateTime.Now;

            return await _userRepo.UpdateAsync(user);
        }



        /// <summary>
        /// 更新用户头像
        /// </summary>
        public async Task<bool> UpdateAvatarAsync(string userId,IFormFile file)
        {
            var user = await _userRepo.AsQueryable()
                .Where(m => m.Id == userId)
                .FirstAsync();

            if (user == null)
            {
                throw Oops.Oh("用户不存在！");
            }

            var projectRootPath = AppContext.BaseDirectory;

            var avatarFolderPath = Path.Combine(projectRootPath, "Images", "avatar");

            // 确保目录存在（不存在则创建）
            if (!Directory.Exists(avatarFolderPath))
            {
                Directory.CreateDirectory(avatarFolderPath);
            }

            // 4. 生成唯一的文件名（避免重复覆盖）
            var fileName = $"{Guid.NewGuid().ToString("N")}{file.FileName.Substring(file.FileName.LastIndexOf('.'))}";
            var filePath = Path.Combine(avatarFolderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            user.AvatarUrl = $"http://10.26.5.61:5001/Images/avatar/{fileName}";
            user.UpdatedAt = DateTime.Now;

            return await _userRepo.UpdateAsync(user);
        }



        /// <summary>
        /// 更新用户偏好设置
        /// </summary>
        public async Task<bool> UpdateUserPreferenceAsync(string userId, UpdateUserPreferenceRequest request)
        {
            var user = await _userRepo.AsQueryable()
                .Where(m => m.Id == userId)
                .FirstAsync();

            if (user == null)
            {
                throw Oops.Oh("用户不存在！");
            }

            user.Currency = request.Currency;
            user.CurrencySymbol = request.CurrencySymbol;
            user.IsDarkMode = request.IsDarkMode;
            user.UpdatedAt = DateTime.Now;

            return await _userRepo.UpdateAsync(user);
        }


        /// <summary>
        /// 修改密码
        /// </summary>
        public async Task<bool> ChangePasswordAsync(string userId, ChangePasswordRequest request)
        {
            var user = await _userRepo.AsQueryable()
                .Where(m => m.Id == userId)
                .FirstAsync();

            if (user == null)
            {
                throw Oops.Oh("用户不存在！");
            }

            // 验证旧密码
            var isPwdRight = BCrypt.Net.BCrypt.Verify(request.OldPassword, user.PassWord);
            if (!isPwdRight)
            {
                throw Oops.Oh("原密码错误！");
            }

            // 加密新密码
            user.PassWord = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            user.UpdatedAt = DateTime.Now;

            return await _userRepo.UpdateAsync(user);
        }

        /// <summary>
        /// 获取用户数据统计
        /// </summary>
        public async Task<UserDataSummaryDto> GetUserDataSummaryAsync(string userId)
        {
            var user = await _userRepo.AsQueryable()
                .Where(m => m.Id == userId)
                .FirstAsync();

            if (user == null)
            {
                throw Oops.Oh("用户不存在！");
            }

            // 获取当前月份
            var now = DateTime.Now;
            var currentMonth = now.Month;
            var currentYear = now.Year;

            // 统计交易总数
            var totalTransactions = await _transactionRepo.AsQueryable()
                .Where(m => m.UserId == userId)
                .CountAsync();

            // 统计类别总数
            var totalCategories = await _categoryRepo.AsQueryable()
                .Where(m => m.UserId == userId)
                .CountAsync();

            // 统计本月收入
            var monthlyIncome = await _transactionRepo.AsQueryable()
                .Where(m => m.UserId == userId
                    && m.Type == "INCOME"
                    && SqlFunc.DateIsSame(m.TransactionDate, now, DateType.Month))
                .SumAsync(m => m.Amount);

            // 统计本月支出
            var monthlyExpense = await _transactionRepo.AsQueryable()
                .Where(m => m.UserId == userId
                    && m.Type == "EXPENSE"
                    && SqlFunc.DateIsSame(m.TransactionDate, now, DateType.Month))
                .SumAsync(m => m.Amount);

            return new UserDataSummaryDto
            {
                TotalTransactions = totalTransactions,
                TotalCategories = totalCategories,
                MonthlyIncome = monthlyIncome,
                MonthlyExpense = monthlyExpense,
                MonthlyBalance = monthlyIncome - monthlyExpense
            };
        }


        /// <summary>
        /// 注册
        /// </summary>
        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            // 验证两次密码是否一致
            if (request.PassWord != request.ConfirmPassword)
            {
                throw Oops.Oh("两次输入的密码不一致！");
            }

            // 检查邮箱是否已存在
            var existUser = await _userRepo.AsQueryable()
                .Where(m => m.Email == request.Email)
                .FirstAsync();

            if (existUser != null)
            {
                throw Oops.Oh("该邮箱已被注册！");
            }

            // 创建新用户
            var userId = Guid.NewGuid().ToString();
            var newUser = new User
            {
                Id = userId,
                AvatarUrl = "http://10.26.5.61:5001/images/avatar/1.png",
                Name = request.Name,
                Email = request.Email,
                PassWord = BCrypt.Net.BCrypt.HashPassword(request.PassWord),
                Currency = "CNY",
                CurrencySymbol = "¥",
                IsDarkMode = false,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            var result = await _userRepo.InsertAsync(newUser);
            if (!result)
            {
                throw Oops.Oh("注册失败，请稍后重试！");
            }

            // 为新用户创建默认类别
            await CreateDefaultCategoriesAsync(userId);

            // 生成 Token
            var accessToken = JWTEncryption.Encrypt(new Dictionary<string, object>()
            {
                { "UserId", userId },
                { "Email", request.Email }
            });

            return new RegisterResponse
            {
                UserId = userId,
                AccessToken = accessToken,
                Message = "注册成功！"
            };
        }


        /// <summary>
        /// 为新用户创建默认类别
        /// </summary>
        private async Task CreateDefaultCategoriesAsync(string userId)
        {
            var defaultCategories = new List<Category>
            {
                // 支出类别
                new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Shopping", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/购物.png", IsSystem = true, SortOrder = 1 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Fruit", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/水果.png", IsSystem = true, SortOrder = 2 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Relatives", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/亲友.png", IsSystem = true, SortOrder = 3 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Office", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/办公.png", IsSystem = true, SortOrder = 4 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Lottery", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/彩票.png", IsSystem = true, SortOrder = 5 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Dining", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/餐饮.png", IsSystem = true, SortOrder = 6 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Pets", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/宠物.png", IsSystem = true, SortOrder = 7 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Clothing", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/服饰.png", IsSystem = true, SortOrder = 8 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Baby", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/孩子.png", IsSystem = true, SortOrder = 9 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Transportation", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/交通.png", IsSystem = true, SortOrder = 10 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Home", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/居家.png", IsSystem = true, SortOrder = 11 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Donation", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/捐赠.png", IsSystem = true, SortOrder = 12 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Express", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/快递.png", IsSystem = true, SortOrder = 13 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Gift", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/礼金.png", IsSystem = true, SortOrder = 14 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Snacks", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/零食.png", IsSystem = true, SortOrder = 15 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Travel", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/旅行.png", IsSystem = true, SortOrder = 16 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Beauty", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/美容.png", IsSystem = true, SortOrder = 17 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Car", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/汽车.png", IsSystem = true, SortOrder = 18 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "DailyUse", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/日用.png", IsSystem = true, SortOrder = 19 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Social", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/社交.png", IsSystem = true, SortOrder = 20 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Books", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/书籍.png", IsSystem = true, SortOrder = 21 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Vegetables", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/蔬菜.png", IsSystem = true, SortOrder = 22 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Digital", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/数码.png", IsSystem = true, SortOrder = 23 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Communication", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/通讯.png", IsSystem = true, SortOrder = 24 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Maintenance", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/维修.png", IsSystem = true, SortOrder = 25 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Study", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/学习.png", IsSystem = true, SortOrder = 26 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "TobaccoAlcohol", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/烟酒.png", IsSystem = true, SortOrder = 27 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Medical", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/医疗.png", IsSystem = true, SortOrder = 28 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Entertainment", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/娱乐.png", IsSystem = true, SortOrder = 29 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Sports", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/运动.png", IsSystem = true, SortOrder = 30 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Elderly", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/长辈.png", IsSystem = true, SortOrder = 31 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Housing", Type = "EXPENSE", Icon = "http://10.26.5.61:5001/Images/icon/住房.png", IsSystem = true, SortOrder = 32 },
                
                // 收入类别
                new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Salary", Type = "INCOME", Icon = "http://10.26.5.61:5001/Images/icon/工资.png", IsSystem = true, SortOrder = 1 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "PartTime", Type = "INCOME", Icon = "http://10.26.5.61:5001/Images/icon/兼职.png", IsSystem = true, SortOrder = 2 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Financial", Type = "INCOME", Icon = "http://10.26.5.61:5001/Images/icon/理财.png", IsSystem = true, SortOrder = 3 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "GiftMoney", Type = "INCOME", Icon = "http://10.26.5.61:5001/Images/icon/淘礼金.png", IsSystem = true, SortOrder = 4 },
    new Category { Id = Guid.NewGuid().ToString(), UserId = userId, Name = "Other", Type = "INCOME", Icon = "http://10.26.5.61:5001/Images/icon/其他.png", IsSystem = true, SortOrder = 5 }
            };

            await _categoryRepo.InsertRangeAsync(defaultCategories);
        }

        public async Task<bool> IsPasswordRight(string password, string passwordHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }

    }
}
