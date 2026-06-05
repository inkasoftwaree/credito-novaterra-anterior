using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Mozo.Comun.Implement.Api;

namespace Mozo.Comun.Implement;
public static class ConfigStartupMvcAndApi
{

    public static void AddMvcAndApiConfigureServices(this IServiceCollection services)
    {       

        services.AddCors();

        services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.WriteIndented = true;
            options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        });


        services.AddMemoryCache();
        //services.AddVerify();
        services.AddDistributedMemoryCache();


        services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromHours(2);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });

        


        //JsonOptions jsonOptions = new JsonOptions();
        //jsonOptions.JsonSerializerOptions.WriteIndented = true;
        //jsonOptions.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        //services.AddControllers().AddJsonOptions(options => options = jsonOptions);

      

        services.AddHttpContextAccessor();
        //services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

       
    }

    public static void AddMvcAndApiConfigure(this IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseCors(builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());

        app.UseExceptionHandler(err => err.UseCustomErrors(env));

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCookiePolicy();
        app.UseSession();


        app.UseAuthentication();
        app.UseAuthorization();  
    }


}

