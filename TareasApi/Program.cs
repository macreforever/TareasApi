
using Microsoft.AspNetCore.Authentication;
using TareasApi.Servicios;

namespace TareasApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Elastic Beanstalk (nginx) espera la app en el puerto 5000 por defecto.
            // .NET 9 usa 8080 si no se configura; eso provoca 502 Bad Gateway.
            var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
            builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(opciones =>
            {
                opciones.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Description = "Escribe: Bearer dev"
                });

                opciones.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
            });

            builder.Services.AddSingleton<TareaStore>();
            builder.Services.AddCors(opciones =>
            {
                opciones.AddPolicy("Angular", politica =>
                {

                    politica.WithOrigins(
                            "http://localhost:4200",
                            "https://master.dhsoblr38y9ib.amplifyapp.com",
                            "https://master.d2ho0lrhmqiju2.amplifyapp.com")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });
            builder.Services.AddAuthentication("Dev").AddScheme<AuthenticationSchemeOptions,
                DevAuthHandler>("Dev", null);
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.UseSwagger();
            app.UseSwaggerUI();

            // En Elastic Beanstalk la URL pública es HTTP; no forzar HTTPS aquí.
            // app.UseHttpsRedirection();
            app.UseCors("Angular");

            app.UseAuthentication();

            app.UseAuthorization();      

            app.MapControllers();

            app.Run();
        }
    }
}
