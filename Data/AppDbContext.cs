using Microsoft.EntityFrameworkCore;
using CsharpEfcoreCrudDemo.Models;

namespace CsharpEfcoreCrudDemo.Data
{
    /// <summary>
    /// 应用程序数据库上下文
    /// 负责管理数据库连接和实体与数据库表之间的映射
    ///
    /// 重要概念：
    /// - DbContext 相当于数据库连接会话
    /// - DbSet<T> 对应数据库中的表
    /// - OnModelCreating 用于配置实体与表的映射关系
    /// </summary>
    public class AppDbContext : DbContext
    {
        // DbSet 代表数据库中的表
        // Products 表
        public DbSet<Product> Products { get; set; } = null!;

        // Categories 表
        public DbSet<Category> Categories { get; set; } = null!;

        /// <summary>
        /// 配置数据库连接
        /// 这里使用 SQLite 数据库，数据库文件名为 app.db
        /// </summary>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // 检查是否已经配置过（避免重复配置）
            if (!optionsBuilder.IsConfigured)
            {
                // 使用 SQLite，数据库文件放在项目根目录
                optionsBuilder.UseSqlite("Data Source=app.db");
            }
        }

        /// <summary>
        /// 配置实体与数据库表的映射关系
        /// 这里使用 Fluent API 方式进行配置
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 配置 Product 实体
            modelBuilder.Entity<Product>(entity =>
            {
                // 配置表名（可选，默认使用 DbSet 的名称）
                entity.ToTable("Products");

                // 配置主键（可选，EF Core 会自动识别 Id 属性）
                entity.HasKey(p => p.Id);

                // 配置属性
                entity.Property(p => p.Name)
                    .IsRequired()           // 必填
                    .HasMaxLength(200);    // 最大长度

                entity.Property(p => p.Price)
                    .HasColumnType("decimal(18,2)");  // 指定列类型

                // 配置关系：一个 Category 对应多个 Product
                entity.HasOne(p => p.Category)           // Product 有一个 Category
                    .WithMany(c => c.Products)          // Category 有多个 Products
                    .HasForeignKey(p => p.CategoryId)   // 外键是 CategoryId
                    .OnDelete(DeleteBehavior.Cascade);   // 删除分类时级联删除产品

                // 配置索引
                entity.HasIndex(p => p.Name);            // 为 Name 列创建索引
                entity.HasIndex(p => p.CategoryId);     // 为外键创建索引
            });

            // 配置 Category 实体
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(c => c.Description)
                    .HasMaxLength(500);
            });

            // 种子数据：初始化一些测试数据
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "电子产品", Description = "各类电子设备", CreatedAt = DateTime.Now },
                new Category { Id = 2, Name = "服装", Description = "男装和女装", CreatedAt = DateTime.Now }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "iPhone 15", Description = "苹果手机", Price = 6999.00m, Stock = 100, CategoryId = 1, CreatedAt = DateTime.Now },
                new Product { Id = 2, Name = "MacBook Pro", Description = "苹果笔记本", Price = 14999.00m, Stock = 50, CategoryId = 1, CreatedAt = DateTime.Now },
                new Product { Id = 3, Name = "纯棉T恤", Description = "舒适纯棉材质", Price = 99.00m, Stock = 200, CategoryId = 2, CreatedAt = DateTime.Now }
            );
        }
    }
}
