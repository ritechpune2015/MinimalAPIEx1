using Microsoft.EntityFrameworkCore;

namespace MinimalAPIEx1.Models
{
	class ProductContext : DbContext
	{
		public ProductContext(DbContextOptions<ProductContext> opt) : base(opt)
		{ }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Product>().HasData(
				 new Product()
				 {
					 ProductID = 1,
					 ProductName = "Mouse",
					 MfgName = "Intex",
					 Price = 450
				 },
				 new Product()
				 {
					 ProductID = 2,
					 ProductName = "Keyboard",
					 MfgName = "Logitech",
					 Price = 850
				 },
				 new Product()
				 {
					 ProductID = 3,
					 ProductName = "Monitor",
					 MfgName = "LG",
					 Price = 9850
				 }
				);
		}

		public DbSet<Product> Products { get; set; }

	}

}
