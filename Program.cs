using CsharpEfcoreCrudDemo.Data;
using CsharpEfcoreCrudDemo.Services;
using CsharpEfcoreCrudDemo.Models;

namespace CsharpEfcoreCrudDemo
{
    /// <summary>
    /// EF Core CRUD 演示程序
    /// 展示如何使用 Entity Framework Core 进行数据库操作
    /// </summary>
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("===========================================");
            Console.WriteLine("   EF Core CRUD 完整演示");
            Console.WriteLine("===========================================\n");

            // 创建 DbContext 实例
            using var context = new AppDbContext();

            // 确保数据库已创建并包含种子数据
            // 注意：实际开发中应该使用迁移（Migration），这里为了演示方便使用 EnsureCreated
            Console.WriteLine(">>> 初始化数据库...");
            context.Database.EnsureCreated();
            Console.WriteLine(">>> 数据库初始化完成\n");

            // 创建服务实例
            var productService = new ProductService(context);

            // ========================================
            // 演示 1: Create - 创建数据
            // ========================================
            Console.WriteLine("========== 演示 1: Create ==========");

            // 创建单个产品
            var newProduct = new Product
            {
                Name = "iPad Pro",
                Description = "苹果平板电脑",
                Price = 5999.00m,
                Stock = 80,
                CategoryId = 1,
                IsActive = true
            };
            await productService.CreateProductAsync(newProduct);

            // 批量创建
            var newProducts = new List<Product>
            {
                new Product { Name = "蓝牙耳机", Description = "无线降噪耳机", Price = 1999.00m, Stock = 150, CategoryId = 1 },
                new Product { Name = "运动鞋", Description = "舒适跑步鞋", Price = 499.00m, Stock = 100, CategoryId = 2 }
            };
            await productService.CreateProductsAsync(newProducts);

            // ========================================
            // 演示 2: Read - 读取数据
            // ========================================
            Console.WriteLine("\n========== 演示 2: Read ==========");

            // 查询所有产品
            var allProducts = await productService.GetAllProductsAsync();
            Console.WriteLine($"\n所有产品 (共 {allProducts.Count} 个):");
            foreach (var p in allProducts)
            {
                var categoryName = p.Category?.Name ?? "无分类";
                Console.WriteLine($"  - {p.Name}, 价格: ¥{p.Price}, 库存: {p.Stock}, 分类: {categoryName}");
            }

            // 根据 ID 查询
            var product = await productService.GetProductByIdAsync(1);
            Console.WriteLine($"\n查询 ID=1 的产品: {product?.Name}");

            // 模糊搜索
            var searchedProducts = await productService.GetProductsByNameAsync("iPhone");
            Console.WriteLine($"\n搜索 'iPhone' 的结果: {searchedProducts.Count} 个");

            // 价格范围查询
            var pricedProducts = await productService.GetProductsByPriceRangeAsync(1000, 8000);
            Console.WriteLine($"\n价格 1000-8000 的产品: {pricedProducts.Count} 个");

            // 低库存预警
            var lowStockProducts = await productService.GetLowStockProductsAsync(10);
            Console.WriteLine($"\n库存不足 (≤10) 的产品: {lowStockProducts.Count} 个");

            // 分页查询
            var (pagedItems, totalCount) = await productService.GetProductsPagedAsync(0, 3);
            Console.WriteLine($"\n分页查询 (第1页，每页3条): 共 {totalCount} 条，当前页 {pagedItems.Count} 条");

            // ========================================
            // 演示 3: Update - 更新数据
            // ========================================
            Console.WriteLine("\n========== 演示 3: Update ==========");

            // 更新整个产品
            var productToUpdate = await productService.GetProductByIdAsync(1);
            if (productToUpdate != null)
            {
                productToUpdate.Name = "iPhone 15 Pro";
                productToUpdate.Price = 7999.00m;
                await productService.UpdateProductAsync(productToUpdate);
            }

            // 部分更新：只更新库存
            await productService.UpdateStockAsync(1, 50);

            // 增加库存
            await productService.IncreaseStockAsync(1, 20);

            // 查看更新后的结果
            var updatedProduct = await productService.GetProductByIdAsync(1);
            Console.WriteLine($"\n更新后的产品信息: {updatedProduct?.Name}, 价格: ¥{updatedProduct?.Price}, 库存: {updatedProduct?.Stock}");

            // ========================================
            // 演示 4: Delete - 删除数据
            // ========================================
            Console.WriteLine("\n========== 演示 4: Delete ==========");

            // 删除单个产品
            var productsBeforeDelete = await productService.CountProductsAsync();
            Console.WriteLine($"删除前产品数量: {productsBeforeDelete}");

            await productService.DeleteProductAsync(4);

            var productsAfterDelete = await productService.CountProductsAsync();
            Console.WriteLine($"删除后产品数量: {productsAfterDelete}");

            // ========================================
            // 演示 5: 事务操作
            // ========================================
            Console.WriteLine("\n========== 演示 5: 事务 ==========");

            // 库存转移
            try
            {
                await productService.TransferStockAsync(2, 3, 10);
            }
            catch
            {
                Console.WriteLine("库存转移失败（可能是库存不足）");
            }

            // ========================================
            // 最终状态展示
            // ========================================
            Console.WriteLine("\n========== 最终数据状态 ==========");
            var finalProducts = await productService.GetAllProductsAsync();
            Console.WriteLine($"\n最终产品列表 (共 {finalProducts.Count} 个):");
            foreach (var p in finalProducts)
            {
                var categoryName = p.Category?.Name ?? "无分类";
                Console.WriteLine($"  - ID:{p.Id} {p.Name}, 价格: ¥{p.Price}, 库存: {p.Stock}, 分类: {categoryName}");
            }

            Console.WriteLine("\n===========================================");
            Console.WriteLine("   演示完成！");
            Console.WriteLine("===========================================");
        }
    }
}
