using Microsoft.EntityFrameworkCore;
using CsharpEfcoreCrudDemo.Data;
using CsharpEfcoreCrudDemo.Models;

namespace CsharpEfcoreCrudDemo.Services
{
    /// <summary>
    /// 产品服务类
    /// 封装产品的增删改查（CRUD）操作
    /// </summary>
    public class ProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        #region Create - 添加数据

        /// <summary>
        /// 添加单个产品
        /// </summary>
        public async Task<Product> CreateProductAsync(Product product)
        {
            // 设置创建时间
            product.CreatedAt = DateTime.Now;

            // 将产品添加到 DbSet
            _context.Products.Add(product);

            // 保存到数据库
            await _context.SaveChangesAsync();

            Console.WriteLine($"[创建] 产品创建成功，ID: {product.Id}");
            return product;
        }

        /// <summary>
        /// 批量添加产品
        /// </summary>
        public async Task<List<Product>> CreateProductsAsync(List<Product> products)
        {
            foreach (var product in products)
            {
                product.CreatedAt = DateTime.Now;
            }

            // AddRange 用于批量添加，比循环添加性能更好
            _context.Products.AddRange(products);

            await _context.SaveChangesAsync();

            Console.WriteLine($"[创建] 批量创建了 {products.Count} 个产品");
            return products;
        }

        #endregion

        #region Read - 读取数据

        /// <summary>
        /// 获取所有产品
        /// </summary>
        public async Task<List<Product>> GetAllProductsAsync()
        {
            // Include 用于加载关联的 Category 数据（ eager loading 预加载）
            return await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
        }

        /// <summary>
        /// 根据 ID 获取产品
        /// </summary>
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        /// <summary>
        /// 根据名称查询产品（模糊搜索）
        /// </summary>
        public async Task<List<Product>> GetProductsByNameAsync(string name)
        {
            // Contains 实现 LIKE '%name%' 查询
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Name.Contains(name))
                .ToListAsync();
        }

        /// <summary>
        /// 根据分类 ID 查询产品
        /// </summary>
        public async Task<List<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync();
        }

        /// <summary>
        /// 获取价格范围内的产品
        /// 注意：SQLite 不支持 decimal 类型的 ORDER BY，这里先查询再在内存中排序
        /// </summary>
        public async Task<List<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
                .ToListAsync();
        }

        /// <summary>
        /// 获取库存不足的产品（缺货预警）
        /// </summary>
        public async Task<List<Product>> GetLowStockProductsAsync(int threshold = 10)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Stock <= threshold)
                .ToListAsync();
        }

        /// <summary>
        /// 分页查询产品
        /// </summary>
        public async Task<(List<Product> Items, int TotalCount)> GetProductsPagedAsync(
            int pageIndex, int pageSize, string? searchTerm = null)
        {
            // 构建查询
            var query = _context.Products.Include(p => p.Category).AsQueryable();

            // 添加搜索条件
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(p => p.Name.Contains(searchTerm));
            }

            // 获取总数
            var totalCount = await query.CountAsync();

            // 分页查询
            var items = await query
                .OrderBy(p => p.Id)
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        #endregion

        #region Update - 更新数据

        /// <summary>
        /// 更新产品信息
        /// </summary>
        public async Task<bool> UpdateProductAsync(Product product)
        {
            // 查找现有产品
            var existingProduct = await _context.Products.FindAsync(product.Id);
            if (existingProduct == null)
            {
                Console.WriteLine($"[更新] 产品 ID {product.Id} 不存在");
                return false;
            }

            // 更新属性
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            existingProduct.IsActive = product.IsActive;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.UpdatedAt = DateTime.Now;

            // SaveChangesAsync 会自动检测到实体已被修改
            await _context.SaveChangesAsync();

            Console.WriteLine($"[更新] 产品 ID {product.Id} 更新成功");
            return true;
        }

        /// <summary>
        /// 只更新库存数量（部分更新）
        /// </summary>
        public async Task<bool> UpdateStockAsync(int productId, int newStock)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                return false;
            }

            product.Stock = newStock;
            product.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            Console.WriteLine($"[更新] 产品 ID {productId} 库存更新为 {newStock}");
            return true;
        }

        /// <summary>
        /// 增加库存
        /// </summary>
        public async Task<bool> IncreaseStockAsync(int productId, int quantity)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                return false;
            }

            product.Stock += quantity;
            product.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            Console.WriteLine($"[更新] 产品 ID {productId} 库存增加 {quantity}，当前库存: {product.Stock}");
            return true;
        }

        #endregion

        #region Delete - 删除数据

        /// <summary>
        /// 根据 ID 删除产品
        /// </summary>
        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                Console.WriteLine($"[删除] 产品 ID {id} 不存在");
                return false;
            }

            // 从 DbSet 中移除
            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            Console.WriteLine($"[删除] 产品 ID {id} 删除成功");
            return true;
        }

        /// <summary>
        /// 批量删除产品
        /// </summary>
        public async Task<int> DeleteProductsAsync(List<int> ids)
        {
            // 查找要删除的产品
            var products = await _context.Products
                .Where(p => ids.Contains(p.Id))
                .ToListAsync();

            if (products.Count == 0)
            {
                Console.WriteLine("[删除] 没有找到要删除的产品");
                return 0;
            }

            _context.Products.RemoveRange(products);
            await _context.SaveChangesAsync();

            Console.WriteLine($"[删除] 批量删除了 {products.Count} 个产品");
            return products.Count;
        }

        /// <summary>
        /// 删除所有产品（危险操作）
        /// </summary>
        public async Task<int> DeleteAllProductsAsync()
        {
            // RemoveRange 比循环删除更高效
            var count = await _context.Products.CountAsync();
            _context.Products.RemoveRange(_context.Products);
            await _context.SaveChangesAsync();

            Console.WriteLine($"[删除] 删除了所有 {count} 个产品");
            return count;
        }

        #endregion

        #region Other Operations - 其他操作

        /// <summary>
        /// 统计产品数量
        /// </summary>
        public async Task<int> CountProductsAsync()
        {
            return await _context.Products.CountAsync();
        }

        /// <summary>
        /// 判断产品是否存在
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Products.AnyAsync(p => p.Id == id);
        }

        /// <summary>
        /// 事务示例：同时更新多个表
        /// </summary>
        public async Task TransferStockAsync(int fromProductId, int toProductId, int quantity)
        {
            // 使用事务确保数据一致性
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var fromProduct = await _context.Products.FindAsync(fromProductId);
                var toProduct = await _context.Products.FindAsync(toProductId);

                if (fromProduct == null || toProduct == null)
                {
                    throw new Exception("产品不存在");
                }

                if (fromProduct.Stock < quantity)
                {
                    throw new Exception("库存不足");
                }

                // 执行转移
                fromProduct.Stock -= quantity;
                toProduct.Stock += quantity;

                await _context.SaveChangesAsync();

                // 提交事务
                await transaction.CommitAsync();

                Console.WriteLine($"[事务] 从产品 {fromProductId} 转移 {quantity} 件到产品 {toProductId}");
            }
            catch (Exception ex)
            {
                // 回滚事务
                await transaction.RollbackAsync();
                Console.WriteLine($"[事务] 失败: {ex.Message}");
                throw;
            }
        }

        #endregion
    }
}
