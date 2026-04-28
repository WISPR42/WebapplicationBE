using WaveTShirtDigitSell.Entities.Product;
using WaveTShirtDigitSell.Infrastructure.Contracts;

namespace WaveTShirtDigitSell.Infrastructure.Repositories
{
    /// <summary>
    /// In-memory implementation of the Product repository.
    /// Provides thread-safe CRUD operations for product data.
    /// </summary>
    public class ProductRepository : IProductRepository
    {
        private static readonly List<ProductModel> _products = new List<ProductModel>();
        private static readonly object _lock = new object();
        private static int _nextId = 1;
        private static bool _isSeeded = false;

        /// <summary>
        /// Initializes the repository and seeds sample data if not already seeded.
        /// </summary>
        public ProductRepository()
        {
            SeedData();
        }

        /// <inheritdoc />
        public Task<List<ProductModel>> GetAllProductsAsync()
        {
            lock (_lock)
            {
                var activeProducts = _products
                    .Where(p => p.IsActive)
                    .ToList();
                return Task.FromResult(activeProducts);
            }
        }

        /// <inheritdoc />
        public Task<ProductModel> GetProductByIdAsync(int productId)
        {
            lock (_lock)
            {
                var product = _products
                    .FirstOrDefault(p => p.ProductId == productId && p.IsActive);
                return Task.FromResult(product);
            }
        }

        /// <inheritdoc />
        public Task<ProductModel> CreateProductAsync(ProductModel product)
        {
            lock (_lock)
            {
                product.ProductId = _nextId++;
                product.CreatedDate = DateTime.UtcNow;
                product.IsActive = true;
                _products.Add(product);
                return Task.FromResult(product);
            }
        }

        /// <inheritdoc />
        public Task<ProductModel> UpdateProductAsync(ProductModel product)
        {
            lock (_lock)
            {
                var existing = _products
                    .FirstOrDefault(p => p.ProductId == product.ProductId && p.IsActive);

                if (existing == null)
                {
                    return Task.FromResult<ProductModel>(null);
                }

                existing.Name = product.Name;
                existing.Description = product.Description;
                existing.ImageUrl = product.ImageUrl;
                existing.Price = product.Price;
                existing.IsSizeSmallAvailable = product.IsSizeSmallAvailable;
                existing.IsSizeMediumAvailable = product.IsSizeMediumAvailable;
                existing.IsSizeLargeAvailable = product.IsSizeLargeAvailable;
                existing.PopularityScore = product.PopularityScore;
                existing.ModifiedBy = product.ModifiedBy;
                existing.ModifiedDate = DateTime.UtcNow;

                return Task.FromResult(existing);
            }
        }

        /// <inheritdoc />
        public Task<bool> DeleteProductAsync(int productId)
        {
            lock (_lock)
            {
                var product = _products
                    .FirstOrDefault(p => p.ProductId == productId && p.IsActive);

                if (product == null)
                {
                    return Task.FromResult(false);
                }

                product.IsActive = false;
                product.ModifiedDate = DateTime.UtcNow;
                return Task.FromResult(true);
            }
        }

        /// <summary>
        /// Seeds the in-memory store with sample T-shirt products.
        /// </summary>
        private static void SeedData()
        {
            lock (_lock)
            {
                if (_isSeeded)
                {
                    return;
                }

                var sampleProducts = new List<ProductModel>
                {
                    new ProductModel
                    {
                        ProductId = _nextId++,
                        Name = "Classic Wave Tee",
                        Description = "A timeless wave-inspired T-shirt with a minimalist ocean design.",
                        ImageUrl = "/images/classic-wave-tee.jpg",
                        Price = 29.99m,
                        IsSizeSmallAvailable = true,
                        IsSizeMediumAvailable = true,
                        IsSizeLargeAvailable = true,
                        PopularityScore = 95,
                        CreatedBy = "system",
                        CreatedDate = DateTime.UtcNow,
                        IsActive = true
                    },
                    new ProductModel
                    {
                        ProductId = _nextId++,
                        Name = "Sunset Surf Tee",
                        Description = "Vibrant sunset colors with a surfboard silhouette graphic.",
                        ImageUrl = "/images/sunset-surf-tee.jpg",
                        Price = 34.99m,
                        IsSizeSmallAvailable = true,
                        IsSizeMediumAvailable = true,
                        IsSizeLargeAvailable = false,
                        PopularityScore = 88,
                        CreatedBy = "system",
                        CreatedDate = DateTime.UtcNow,
                        IsActive = true
                    },
                    new ProductModel
                    {
                        ProductId = _nextId++,
                        Name = "Digital Pixel Wave",
                        Description = "Modern pixel art wave design for the tech-savvy surfer.",
                        ImageUrl = "/images/digital-pixel-wave.jpg",
                        Price = 39.99m,
                        IsSizeSmallAvailable = false,
                        IsSizeMediumAvailable = true,
                        IsSizeLargeAvailable = true,
                        PopularityScore = 72,
                        CreatedBy = "system",
                        CreatedDate = DateTime.UtcNow,
                        IsActive = true
                    },
                    new ProductModel
                    {
                        ProductId = _nextId++,
                        Name = "Retro Beach Vibes",
                        Description = "Retro-style beach scene with palm trees and waves.",
                        ImageUrl = "/images/retro-beach-vibes.jpg",
                        Price = 24.99m,
                        IsSizeSmallAvailable = true,
                        IsSizeMediumAvailable = false,
                        IsSizeLargeAvailable = true,
                        PopularityScore = 65,
                        CreatedBy = "system",
                        CreatedDate = DateTime.UtcNow,
                        IsActive = true
                    },
                    new ProductModel
                    {
                        ProductId = _nextId++,
                        Name = "Neon Tide Tee",
                        Description = "Bold neon colors with an abstract tidal wave pattern.",
                        ImageUrl = "/images/neon-tide-tee.jpg",
                        Price = 44.99m,
                        IsSizeSmallAvailable = true,
                        IsSizeMediumAvailable = true,
                        IsSizeLargeAvailable = true,
                        PopularityScore = 91,
                        CreatedBy = "system",
                        CreatedDate = DateTime.UtcNow,
                        IsActive = true
                    },
                    new ProductModel
                    {
                        ProductId = _nextId++,
                        Name = "Minimalist Ripple",
                        Description = "Clean and simple ripple design on premium cotton.",
                        ImageUrl = "/images/minimalist-ripple.jpg",
                        Price = 27.99m,
                        IsSizeSmallAvailable = true,
                        IsSizeMediumAvailable = true,
                        IsSizeLargeAvailable = false,
                        PopularityScore = 78,
                        CreatedBy = "system",
                        CreatedDate = DateTime.UtcNow,
                        IsActive = true
                    }
                };

                _products.AddRange(sampleProducts);
                _isSeeded = true;
            }
        }
    }
}
