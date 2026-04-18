using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Core.Model
{
    /// <summary>
    /// 交易记录表
    /// </summary>
    [SugarTable("transactions")]
    public class Transaction
    {
        [SugarColumn(IsPrimaryKey = true, Length = 36)]
        public string Id { get; set; }
        /// <summary>
        /// 所属用户ID
        /// </summary>
        [SugarColumn(ColumnName = "user_id", IsNullable = false, Length = 36)]
        public string UserId { get; set; }
        /// <summary>
        /// 所属类别ID
        /// </summary>

        [SugarColumn(ColumnName = "category_id", IsNullable = false, Length = 36)]
        public string CategoryId { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>

        [SugarColumn(IsNullable = false, DecimalDigits = 2, Length = 15)]
        public decimal Amount { get; set; }
        /// <summary>
        /// 交易类型（收入/支出）
        /// </summary>

        [SugarColumn(IsNullable = false, Length = 10)]
        public string Type { get; set; }
        /// <summary>
        /// 交易发生时间
        /// </summary>
        [SugarColumn(ColumnName = "transaction_date", IsNullable = false)]
        public DateTime TransactionDate { get; set; }
        /// <summary>
        /// 交易描述
        /// </summary>

        [SugarColumn(IsNullable = false, Length = 200)]
        public string Description { get; set; }
        /// <summary>
        /// 交易备注（长文本）
        /// </summary>

        [SugarColumn(IsNullable = true, ColumnDataType = "text")]
        public string Note { get; set; }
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
    }
}
