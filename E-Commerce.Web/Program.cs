using DomainLayer.Contracts;
using DomainLibrary.Contracts;
using DomainLibrary.Models.IdentityModule;
using E_Commerce.Web.CustomMiddleWares;
using E_Commerce.Web.Extensions;
using E_Commerce.Web.Factories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Presentation.Data.Contexts;
using Presistence;
using Presistence.Identity;
using Presistence.Repositories;
using Service;
using Service.MappingProfiles;
using ServiceAbstraction;
using Shared.ErrorModels;

var builder = WebApplication.CreateBuilder(args);

#region Add services to the container
// Add services to the container.

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddSwaggerServices();

builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddWebApplicationServices();
builder.Services.AddJWTServices(builder.Configuration); 




#endregion
var app = builder.Build();
app.SeedDataAsync();
#region Configure HTTP pipeline
app.UseCustomExceptionMiddleware();
if (app.Environment.IsDevelopment())
{
    
    app.UseSwaggerMiddlewares();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

#endregion
app.Run();

