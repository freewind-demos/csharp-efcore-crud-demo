using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CsharpEfcoreCrudDemo.Models
{
    /// <summary>
    /// 产品分类实体
    /// 用于展示一对多关系：一个分类下有多个产品
    /// </summary>
    public class Category
    {
        // 主键属性，EF Core 默认会将其识别为主键
        public int Id { get; set; }

        // 分类名称，必填，最大长度 100
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // 分类描述，可选
        [MaxLength(500)]
        public string? Description { get; set; }

        // 创建时间
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 导航属性：一个分类对应多个产品
        // 使用 virtual 关键字可以实现延迟加载（Lazy Loading）
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
