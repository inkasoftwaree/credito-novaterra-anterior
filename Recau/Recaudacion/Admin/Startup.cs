using Mozo.Comun.Implement;
using Mozo.Comun.Implement.Mvc;
using System.Globalization;

namespace Mozo.Maestro
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            ServiceProviderYo.Configuration = configuration;

            CultureInfo cultureInfo = new CultureInfo("es-PE");
            CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {

            //services.AddMvcAndApiConfigureServices();
            services.AddMvcConfigureServices(Configuration, new string[] { "Seguridad", "Maestro", "Empresa" });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //app.AddMvcAndApiConfigure(env);
            app.AddMvcConfigure(env, Configuration);
           
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(name: "default", pattern: "{controller=Account}/{action=Login}/{id?}");

                endpoints.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller}/{action}/{id?}", defaults: new { action = "Index" });

                endpoints.MapAreaControllerRoute(name: "MaestroRuta", "Maestro", pattern: "{controller}/{action}/{id?}");

                endpoints.MapControllers();
                endpoints.MapRazorPages();

            });

        }



    }
}
