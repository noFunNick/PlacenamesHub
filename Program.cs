using Microsoft.EntityFrameworkCore;
using simpleMapperAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Rest of your configuration...