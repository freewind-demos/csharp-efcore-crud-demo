using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CsharpEfcoreCrudDemo.Models
{
    /// <summary>
    /// 产品实体
    /// 展示常用的属性配置：主键、必填字段、浮点数精度、关系配置等
    /// </summary>
    public class Product
    {
        // 主键：EF Core 默认会查找名为 Id 或 [类型名]Id 的属性作为主键
        public int Id { get; set; }

        // 产品名称，必填字段，最大长度 200
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        // 产品描述，可选字段
        public string? Description { get; set; }

        // 价格，使用 decimal 类型避免浮点精度问题
        // Precision(18,2) 表示总共18位数字，小数点后2位
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // 库存数量
        public int Stock { get; set; }

        // 是否上架
        public bool IsActive { get; set; } = true;

        // 创建时间
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 更新时间
        public DateTime? UpdatedAt { get; set; }

        // 外键属性：指向 Category 的主键
        public int CategoryId { get; set; }

        // 导航属性：指向关联的 Category
        // 使用 virtual 关键字支持延迟加载
        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }
    }
}
