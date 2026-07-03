using CarMaintenance.APIs.Extensions;
using CarMaintenance.APIs.Middlewares;
using CarMaintenance.Core.Service;
using CarMaintenance.Core.Service.Hubs;
using CarMaintenance.Infrastructure;
using CarMaintenance.Infrastructure.Persistence;
using Microsoft.OpenApi.Models;
using System.Text.Json;

namespace CarMaintenance.APIs
{
    public class Program
    {
        public static async Task Main(string[] args)
        {

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var builder = WebApplication.CreateBuilder(args);

            #region Configure Services

            builder.Services.AddControllers()
                .AddApplicationPart(typeof(Controllers.AssemblyInformation).Assembly)
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true; // for RequestBody : ignores case differences in property names
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase; // Converts JSON output property names from PascalCase to camelCase
                });

            #region Swagger Config

            builder.Services.AddEndpointsApiExplorer(); // Collect Info about endpoints to swagger 
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Car Maintenance API",
                    Version = "v1",
                    Description = "Car Maintenance Platform - Graduation Project"
                });

                // for Authentication
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme.",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                // for Authorization
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new List<string>()
                    }
                });
            });

            #endregion

            #region Configure CORS to allow frontend applications to access the API
            
            var allowedOrigins = builder.Configuration
                                        .GetSection("AllowedOrigins")
                                        .Get<string[]>();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins(allowedOrigins!)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          //Required for SignalR WebSocket connections
                          .AllowCredentials();
                });
            }); 
            #endregion

            // Layers
            builder.Services.AddPersistenceServices(builder.Configuration);
            builder.Services.AddApplicationServices(builder.Configuration);
            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddIdentityServices(builder.Configuration);

            //Register SignalR
            builder.Services.AddSignalR();

            #endregion

            var app = builder.Build();

            #region Database Initializer

            await app.InitializeDbContext();
            
            #endregion

            #region Middleware Pipeline

            app.UseMiddleware<ExceptionHandlerMiddleware>();

            if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();  // http -> https
            app.UseRouting();           // Find the matching endpoint
            app.UseCors("AllowFrontend");
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();      // egister controller endpoints

            //  Map the SignalR Hub endpoint
            app.MapHub<NotificationHub>("/hubs/notifications");

            #endregion

            app.Run();

        }
    }
}