using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Threading.Tasks;
using LogicDashboardApi.Api.Configurations;
using LogicDashboardApi.Infrastructure.Configuration;
using LogicDashboardApi.Infrastructure.Filters;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using LogicDashboardApi.Core.Interfaces.Services;
using Microsoft.Extensions.FileProviders;
using System.IO;

namespace LogicDashboardApi.Api
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {


            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });



            services.AddMemoryCache();
            services.AddIdentityConfiguration(Configuration);


            services.AppServicesConfiguration(Configuration);
            services.AddDatabaseConfiguration(Configuration);
            services.AddDocumentationConfiguration();
            services.SchedulerServicesConfiguration(Configuration);
            string cors = Configuration.GetValue<string>("cors");
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                {
                    if (string.IsNullOrWhiteSpace(cors) || cors.Trim() == "*")
                    {
                        builder
                            .AllowAnyOrigin()
                            .AllowAnyMethod()
                            .AllowAnyHeader();
                    }
                    else
                    {
                        var origins = cors.Split(",", StringSplitOptions.RemoveEmptyEntries)
                            .Select(o => o.Trim())
                            .ToArray();
                        builder
                            .WithOrigins(origins)
                            .AllowAnyMethod()
                            .AllowAnyHeader()
                            .AllowCredentials();
                    }
                });
            });

            services.AddControllers(config =>
            {
                config.Filters.Add<GlobalExceptionFilter>();
            })
                .AddJsonOptions(opt =>
                {
                    opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                    opt.JsonSerializerOptions.IgnoreNullValues = true;
                    opt.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseStaticFiles();
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                      //Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads")),
                      Path.Combine(env.WebRootPath, "uploads")),

                RequestPath = "/uploads"

            });
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "LogicDashboard API v1");
                c.RoutePrefix = "";
            });


            app.UseHttpsRedirection();
            app.UseRouting();

            // Handle Private Network Access (PNA) preflight requests.
            // Chrome 94+ blocks HTTP origins from accessing private network IPs
            // unless the server responds with Access-Control-Allow-Private-Network: true.
            app.Use(async (context, next) =>
            {
                if (context.Request.Method == "OPTIONS" &&
                    context.Request.Headers.ContainsKey("Access-Control-Request-Private-Network"))
                {
                    context.Response.Headers["Access-Control-Allow-Private-Network"] = "true";
                }
                await next();
            });

            app.UseCors("CorsPolicy");

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseExceptionHandler(builder =>
            {
                builder.Run(
                    async context =>
                    {
                        var error = context.Features.Get<IExceptionHandlerFeature>();
                        var exception = error.Error;

                        var logger = context.RequestServices.GetService<ILoggerService<Startup>>();
                        logger.LogError(exception);

                        var (responseModel, statusCode) = GlobalExceptionFilter.GetStatusCode<object>(exception);
                        context.Response.StatusCode = (int)statusCode;
                        context.Response.ContentType = "application/json";

                        var responseJson = JsonConvert.SerializeObject(responseModel, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
                        await context.Response.WriteAsync(responseJson);
                    });
            });


            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
