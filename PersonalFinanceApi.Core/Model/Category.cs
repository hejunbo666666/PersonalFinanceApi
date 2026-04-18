using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceApi.Core.Model
{
    /// <summary>
    /// 类别表
    /// </summary>
    [SugarTable("categories")]
    public class Category
    {
        [SugarColumn(IsPrimaryKey = true, Length = 36)]
        public string Id { get; set; }

        [SugarColumn(ColumnName = "user_id", IsNullable = false, Length = 36)]
        public string UserId { get; set; }
        /// <summary>
        /// 类别名称
        /// </summary>

        [SugarColumn(IsNullable = false, Length = 30)]
        public string Name { get; set; }
        /// <summary>
        /// 类别类型（收入/支出）
        /// </summary>

        [SugarColumn(IsNullable = false, Length = 10)]
        public string Type { get; set; }

        /// <summary>
        /// 类别图
        /// </summary>
        [SugarColumn(IsNullable = false, Length = 255)]
        public string Icon { get; set; }
        /// <summary>
        /// 是否系统默认类别（0-否，1-是）
        /// </summary>
        [SugarColumn(ColumnName = "is_system", IsNullable = false)]
        public bool IsSystem { get; set; } = false;
        /// <summary>
        /// 排序序号
        /// </summary>

        [SugarColumn(ColumnName = "sort_order", IsNullable = false)]
        public int SortOrder { get; set; } = 0;

        [SugarColumn(ColumnName = "created_at", IsNullable = false, InsertServerTime = true)]
        public DateTime CreatedAt { get; set; }

        [SugarColumn(ColumnName = "updated_at", IsNullable = false, UpdateServerTime = true)]
        public DateTime UpdatedAt { get; set; }
    }
}
