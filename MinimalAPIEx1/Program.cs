using Microsoft.EntityFrameworkCore;
using MinimalAPIEx1.Apis;
using MinimalAPIEx1.Models;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var scon = builder.Configuration.GetConnectionString("scon");
builder.Services.AddDbContext<ProductContext>(
	 opt => opt.UseSqlServer(scon)
	);
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapProductAPI();
app.Run();





