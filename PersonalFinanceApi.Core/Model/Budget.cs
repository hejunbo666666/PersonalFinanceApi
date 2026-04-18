using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Core.Model
{
    /// <summary>
    /// 预算表
    /// </summary>
    [SugarTable("budgets")]
    public class Budget
    {
        [SugarColumn(IsPrimaryKey = true, Length = 36)]
        public string Id { get; set; }
        /// <summary>
        /// 所属用户ID
        /// </summary>

        [SugarColumn(ColumnName = "user_id", IsNullable = false, Length = 36)]
        public string UserId { get; set; }
        /// <summary>
        /// 所属类别ID（NULL表示总预算）
        /// </summary>

        [SugarColumn(ColumnName = "category_id", IsNullable = true, Length = 36)]
        public string CategoryId { get; set; }
        /// <summary>
        /// 预算金额
        /// </summary>

        [SugarColumn(IsNullable = false, DecimalDigits = 2, Length = 15)]
        public decimal Amount { get; set; }
        /// <summary>
        /// 已支出金额
        /// </summary>

        [SugarColumn(IsNullable = false, DecimalDigits = 2, Length = 15)]
        public decimal Spent { get; set; } = 0.00m;
        /// <summary>
        /// 预算月份（1-12）
        /// </summary>

        [SugarColumn(IsNullable = false)]
        public int Month { get; set; }
        /// <summary>
        /// 预算年份
        /// </summary>

        [SugarColumn(IsNullable = false)]
        public int Year { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [SugarColumn(ColumnName = "created_at", IsNullable = false, InsertServerTime = true)]
        public DateTime CreatedAt { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>

        [SugarColumn(ColumnName = "updated_at", IsNullable = false, UpdateServerTime = true)]
        public DateTime UpdatedAt { get; set; }

        [SugarColumn(IsIgnore = true)]
        public decimal Remaining => Amount - Spent;

        [SugarColumn(IsIgnore = true)]
        public float Percentage => Amount > 0 ? (float)(Spent / Amount * 100) : 0f;
    }
}
