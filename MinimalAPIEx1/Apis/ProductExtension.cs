using Microsoft.EntityFrameworkCore;
using MinimalAPIEx1.Models;

namespace MinimalAPIEx1.Apis
{
	public static class ProductExtension
	{
		public static void MapProductAPI(this IEndpointRouteBuilder app)
		{


			app.MapGet("/products", async (ProductContext cntx) => await cntx.Products.ToListAsync());

			app.MapGet("/products/{id}", async (ProductContext cntx, Int64 id) => {
				if (id == 0)
					return Results.BadRequest("Invalid Product ID");
				return Results.Ok(await cntx.Products.FindAsync(id));
			});

			app.MapPost("/products", async (ProductContext cntx, Product
				 rec) =>
			{
				if (rec == null)
					return Results.BadRequest();
				await cntx.Products.AddAsync(rec);
				await cntx.SaveChangesAsync();
				return Results.Ok(rec);
			});


			app.MapPut("/products", async (ProductContext cntx, Int64 id, Product
				 rec) =>
			{
				if (id == 0)
					return Results.BadRequest();
				var oldrec = await cntx.Products.FindAsync(id);

				if (rec == null)
					return Results.NotFound();

				oldrec.ProductName = rec.ProductName;
				oldrec.MfgName = rec.MfgName;
				oldrec.Price = rec.Price;

				await cntx.SaveChangesAsync();
				return Results.Ok(rec);
			});


			app.MapDelete("/products/{id}", async (ProductContext cntx, Int64 id) => {
				if (id == 0)
					return Results.BadRequest();
				var rec = await cntx.Products.FindAsync(id);
				if (rec == null)
					return Results.NotFound();

				cntx.Products.Remove(rec);
				await cntx.SaveChangesAsync();
				return Results.Ok("Record Deleted!");
			});

		}
	}
}
