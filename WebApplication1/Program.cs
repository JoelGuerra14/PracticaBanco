
using PracticaBanco.Application.Extension;
using PracticaBanco.Application.Interfaces;
using PracticaBanco.Application.Services;
using PracticaBanco.Persistence.Interfaces;
using PracticaBanco.Persistence.Repositories;

namespace WebApplication1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            //builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();

            builder.Services.AddSingleton<ICuentaRepository, CuentaRepository>();
            builder.Services.AddScoped<ITransferenciaService, TransferenciaService>();

            builder.Services.AddScoped<IComisionFactory, ComisionFactory>();



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {

                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
