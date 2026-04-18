using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Core.Model
{
    /// <summary>
    /// 用户信息表
    /// </summary>
    [SugarTable("users")]
    public class User
    {
        [SugarColumn(IsPrimaryKey = true, Length = 36)]
        public string Id { get; set; }

        [SugarColumn(IsNullable = false, Length = 50)]
        public string Name { get; set; }

        [SugarColumn(ColumnName = "password", IsNullable = true, Length = 500)]
        public string PassWord { get; set; }

        [SugarColumn(IsNullable = false, Length = 100)]
        public string Email { get; set; }

        [SugarColumn(ColumnName = "avatar_url", IsNullable = true, Length = 500)]
        public string AvatarUrl { get; set; }

        [SugarColumn(IsNullable = false, Length = 10)]
        public string Currency { get; set; } = "CNY";

        [SugarColumn(ColumnName = "currency_symbol", IsNullable = false, Length = 5)]
        public string CurrencySymbol { get; set; } = "¥";

        [SugarColumn(ColumnName = "is_dark_mode", IsNullable = false)]
        public bool IsDarkMode { get; set; } = false;

        [SugarColumn(ColumnName = "created_at", IsNullable = false, InsertServerTime = true)]
        public DateTime CreatedAt { get; set; }

        [SugarColumn(ColumnName = "updated_at", IsNullable = false, UpdateServerTime = true)]
        public DateTime UpdatedAt { get; set; }
    }
}
