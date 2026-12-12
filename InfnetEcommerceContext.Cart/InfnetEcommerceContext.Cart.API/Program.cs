using InfnetEcommerceContext.Cart.API.Repository.DataContext;
using InfnetEcommerceContext.Cart.API.Repository.Repositories;
using InfnetEcommerceContext.Cart.API.Services;
using InfnetEcommerceContext.Cart.API.Services.Payments;
using Microsoft.EntityFrameworkCore;
using Steeltoe.Discovery.Client;
using Steeltoe.Discovery.Eureka;
using Steeltoe.Extensions.Configuration.CloudFoundry;
using InfnetEcommerceContext.Shared;
using System;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.AddCloudFoundryConfiguration();
//builder.Services.AddDiscoveryClient();
builder.Services.AddServiceDiscovery(c => c.UseEureka());

builder.Services.AddDbContext<CartContext>(c =>
{
    c.UseInMemoryDatabase("carts");
});

// ISP: uma implementação, vários papéis. Todos resolvem a mesma instância por escopo.
builder.Services.AddScoped<CartRepository>();
builder.Services.AddScoped<ICartRepository>(sp => sp.GetRequiredService<CartRepository>());
builder.Services.AddScoped<ICartReader>(sp => sp.GetRequiredService<CartRepository>());
builder.Services.AddScoped<ICartWriter>(sp => sp.GetRequiredService<CartRepository>());
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<CheckoutService>();

// DIP: o CheckoutService depende de IPaymentGateway; só aqui se escolhe o adaptador HTTP.
// O endereço vem da configuração (Services:PaymentApi:BaseUrl), com o valor antigo como padrão.
builder.Services.AddHttpClient<IPaymentGateway, HttpPaymentGateway>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("Services:PaymentApi:BaseUrl") ?? "http://localhost:5026");
});

var tokenSecret = Environment.GetEnvironmentVariable("SECRET_TOKEN_JWT");
builder.Services.AddJwtTokenConfiguration(tokenSecret);
builder.Services.AddHttpContextAccessor();

var app = builder.Build();
app.UseCors(c => c.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
