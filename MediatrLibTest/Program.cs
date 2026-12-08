using MediatrLibTest.Domain.Interfaces;
using MediatrLibTest.Infrastructure.Persistence;
using MediatrLibTest.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
        
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// should we add repository as scoped or transient? I think scoped is better because we want to use the same instance of the repository for a single request. Transient will create a new instance of the repository for each request. So, we will use scoped.
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());

builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"))
);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
