# C# EF Core CRUD Demo

## 简介

本 demo 演示如何使用 Entity Framework Core (EF Core) 进行完整的增删改查（CRUD）操作，包括 DbContext 配置、Entity 实体定义、数据库迁移等核心功能。

## 基本原理

### 什么是 Entity Framework Core？

Entity Framework Core 是微软官方推出的 ORM（对象关系映射）框架，它可以让开发者使用 C# 对象来操作数据库，而不需要编写原生 SQL 语句。

### 核心概念

1. **Entity（实体）**：对应数据库中的表，是一个普通的 C# 类
2. **DbContext**：数据库上下文，相当于数据库连接会话，管理所有实体
3. **DbSet<T>**：对应数据库中的表，提供增删改查的方法
4. **Migration（迁移）**：将模型变化同步到数据库的工具

### 为什么使用 EF Core？

- **面向对象**：使用 C# 对象操作数据库
- **类型安全**：编译时检查，减少运行时错误
- **数据库无关**：支持多种数据库（SQL Server、SQLite、MySQL、PostgreSQL 等）
- **迁移支持**：自动管理数据库结构变化

## 启动和使用

### 环境要求

- .NET 6.0 或更高版本
- SQLite（通过 NuGet 包自动安装）

### 安装和运行

```bash
# 进入项目目录
cd csharp-efcore-crud-demo

# 还原依赖
dotnet restore

# 运行演示程序
dotnet run
```

## 教程

### 1. 定义实体类

实体类是数据库表的 C# 表示。每个属性对应表中的一个列。

```csharp
// Models/Product.cs
public class Product
{
    // 主键：EF Core 会自动识别 Id 作为主键
    public int Id { get; set; }

    // 必填字段，使用 Required 特性
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    // 可选字段（允许 null）
    public string? Description { get; set; }

    // 精确小数类型，避免浮点精度问题
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    // 外键：指向另一个表
    public int CategoryId { get; set; }

    // 导航属性：表示关联关系
    [ForeignKey("CategoryId")]
    public virtual Category? Category { get; set; }
}
```

### 2. 创建 DbContext

DbContext 是应用程序与数据库之间的桥梁。它负责：

- 管理数据库连接
- 配置实体与表的映射
- 提供 DbSet 属性访问数据

```csharp
// Data/AppDbContext.cs
public class AppDbContext : DbContext
{
    // DbSet 对应数据库表
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // 配置使用 SQLite 数据库
        optionsBuilder.UseSqlite("Data Source=app.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 使用 Fluent API 配置实体
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");  // 指定表名
            entity.HasKey(p => p.Id);    // 配置主键

            // 配置关系：一对多
            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);
        });
    }
}
```

### 3. CRUD 操作详解

#### 添加数据（Create）

```csharp
// 创建单个实体
var product = new Product { Name = "iPhone", Price = 6999m };
context.Products.Add(product);
await context.SaveChangesAsync();

// 批量创建
context.Products.AddRange(products);
await context.SaveChangesAsync();
```

#### 读取数据（Read）

```csharp
// 查询所有
var products = await context.Products.ToListAsync();

// 条件查询
var product = await context.Products
    .FirstOrDefaultAsync(p => p.Id == id);

// 预加载关联数据（避免 N+1 问题）
var products = await context.Products
    .Include(p => p.Category)
    .ToListAsync();

// 模糊搜索
var results = await context.Products
    .Where(p => p.Name.Contains("iPhone"))
    .ToListAsync();
```

#### 更新数据（Update）

```csharp
// 方式1：先查询再修改
var product = await context.Products.FindAsync(id);
product.Price = 7999m;
await context.SaveChangesAsync();

// 方式2：直接附加已修改的实体
context.Products.Update(product);
await context.SaveChangesAsync();
```

#### 删除数据（Delete）

```csharp
var product = await context.Products.FindAsync(id);
context.Products.Remove(product);
await context.SaveChangesAsync();

// 批量删除
context.Products.RemoveRange(products);
await context.SaveChangesAsync();
```

### 4. 数据库迁移

迁移是将模型变化同步到数据库的工具。

#### 创建迁移

```bash
# 在项目目录下执行
dotnet ef migrations add InitialCreate
```

这会在 `Migrations` 文件夹下创建迁移文件，包含 Up() 和 Down() 方法。

#### 应用迁移

```bash
# 将迁移应用到数据库
dotnet ef database update
```

#### 查看迁移状态

```bash
dotnet ef migrations list
```

#### 回滚迁移

```bash
# 回滚到上一个迁移
dotnet ef database update PreviousMigrationName
```

### 5. 事务处理

当需要同时操作多个表时，使用事务确保数据一致性。

```csharp
using var transaction = await context.Database.BeginTransactionAsync();

try
{
    // 执行多个操作
    fromProduct.Stock -= quantity;
    toProduct.Stock += quantity;

    await context.SaveChangesAsync();

    // 提交事务
    await transaction.CommitAsync();
}
catch
{
    // 出错时回滚
    await transaction.RollbackAsync();
    throw;
}
```

### 6. 常见问题和注意事项

1. **延迟加载 vs 预加载**
   - 延迟加载需要 `virtual` 关键字和代理
   - 预加载使用 `Include()` 方法，推荐使用

2. **decimal 类型排序问题**
   - SQLite 不支持 decimal 类型的 ORDER BY
   - 解决：先查询到内存，再使用 LINQ to Objects 排序

3. **并发问题**
   - 使用乐观并发控制：添加 `[ConcurrencyCheck]` 或 rowversion
   - EF Core 会检测并发冲突并抛出异常

4. **性能优化**
   - 使用 `AsNoTracking()` 查询只读数据
   - 避免 N+1 查询问题，使用 Include 预加载

## 关键代码详解

### AppDbContext.cs 核心配置

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // 配置 Product 实体
    modelBuilder.Entity<Product>(entity =>
    {
        // 配置主键（EF Core 会自动识别 Id，这里是演示手动配置）
        entity.HasKey(p => p.Id);

        // 配置必填字段
        entity.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        // 配置小数精度
        entity.Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        // 配置一对多关系
        entity.HasOne(p => p.Category)           // Product → Category
            .WithMany(c => c.Products)           // Category → Products
            .HasForeignKey(p => p.CategoryId)   // 外键
            .OnDelete(DeleteBehavior.Cascade);  // 级联删除
    });

    // 配置种子数据
    modelBuilder.Entity<Category>().HasData(
        new Category { Id = 1, Name = "电子产品" }
    );
}
```

### ProductService.cs 查询模式

```csharp
// 标准查询模式：Include + 条件 + 分页
public async Task<List<Product>> GetProductsAsync(string? search, int page, int size)
{
    var query = _context.Products
        .Include(p => p.Category)  // 预加载关联数据
        .AsQueryable();

    // 条件过滤
    if (!string.IsNullOrEmpty(search))
        query = query.Where(p => p.Name.Contains(search));

    // 分页
    return await query
        .OrderBy(p => p.Id)
        .Skip(page * size)
        .Take(size)
        .ToListAsync();
}
```

## 项目结构

```
csharp-efcore-crud-demo/
├── Models/
│   ├── Product.cs       # 产品实体
│   └── Category.cs     # 分类实体
├── Data/
│   └── AppDbContext.cs # 数据库上下文
├── Services/
│   └── ProductService.cs # CRUD 服务
├── Program.cs           # 演示程序入口
├── CsharpEfcoreCrudDemo.csproj
└── README.md
```

## 扩展学习

- [EF Core 官方文档](https://docs.microsoft.com/zh-cn/ef/core/)
- [Fluent API 配置](https://docs.microsoft.com/zh-cn/ef/core/modeling/)
- [迁移命令](https://docs.microsoft.com/zh-cn/ef/core/cli/dotnet)
