
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using AutoMapper;
using Nucleo.Visitas.Domain.Repositories.Interfaces;
using Nucleo.Visitas.Infra.Data;
using Nucleo.Visitas.Infra.Repositories;
using Nucleo.Visitas.AppService.Interfaces;
using Nucleo.Visitas.AppService.Services;
using Nucleo.Visitas.AppService.Mappings;
using Nucleo.Visitas.AppService.Validators;

namespace Nucleo.Visitas.Host
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Database Configuration
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<VisitasDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Unit of Work
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Repositories
            builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
            builder.Services.AddScoped<IImovelRepository, ImovelRepository>();
            builder.Services.AddScoped<IVisitaRepository, VisitaRepository>();

            // App Services
            builder.Services.AddScoped<IClienteAppService, ClienteAppService>();
            builder.Services.AddScoped<IImovelAppService, ImovelAppService>();
            builder.Services.AddScoped<IVisitaAppService, VisitaAppService>();

            // FluentValidation
            builder.Services
                .AddValidatorsFromAssemblyContaining<CreateClienteDtoValidator>();

            // AutoMapper
            builder.Services.AddAutoMapper(typeof(MappingProfile));

            // Controllers
            builder.Services.AddControllers();

            // Swagger / OpenAPI
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Swagger UI durante o desenvolvimento
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.MapControllers();

            app.Run();
        }
    }
}
