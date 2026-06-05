using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Mozo.Comun.Implement;
using System.IO;

namespace Mozo.Maestro
{
    public class Program
    {
       


       
        

        public static IHostBuilder CreateHostBuilder(string[] args) =>
    Host.CreateDefaultBuilder(args)
         .UseServiceProviderFactory(new AutofacServiceProviderFactory())
        .ConfigureWebHostDefaults(webBuilder =>
        {
            webBuilder
             .UseContentRoot(Directory.GetCurrentDirectory())
             .UseIISIntegration()
            .UseStartup<Startup>();
        }).ConfigureAppConfiguration((hostingContext, config) =>
        {
            //Path.Combine(sharedFolder, "appsharedsettings.json")
            //IHostEnvironment env = hostingContext.HostingEnvironment;
            //string sharedFolder = Path.Combine(env.ContentRootPath, "..");
            config.AddJsonFile(hostingContext.HostingEnvironment.PathJsonFileSharedSettings());
            config.AddEnvironmentVariables();
        });

        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();         
        }


        //public static void Main(string[] args)
        //{
        //    // ASP.NET Core 3.0+:
        //    // The UseServiceProviderFactory call attaches the
        //    // Autofac provider to the generic hosting mechanism.
        //    var host = Host.CreateDefaultBuilder(args)
        //                   .UseServiceProviderFactory(new AutofacServiceProviderFactory())
        //                   .ConfigureWebHostDefaults(webHostBuilder =>
        //                   {
        //                       webHostBuilder
        //                        .UseContentRoot(Directory.GetCurrentDirectory())
        //                        .UseIISIntegration()
        //                        .UseStaticWebAssets()
        //                        .UseStartup<Startup>();
        //                   }).Build();

        //    host.Run();
        //}




    }



}
