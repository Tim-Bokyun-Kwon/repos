using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Owin;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace M3.API.OnlineRequest
{
    //    public class StartUp
    //{
    //        private readonly IHost _host;
    //        public void Configuration(IAppBuilder appBuilder)
    //        {
    //            // Configure Web API for self-host. 
    //            //HttpConfiguration config = new HttpConfiguration();
    //            //config.EnableCors();
    //            //config.Routes.MapHttpRoute(
    //            //    name: "DefaultApi",
    //            //    routeTemplate: "api/{controller}/{id}",
    //            //    defaults: new { id = RouteParameter.Optional }
    //            //);

    //            //config.MapHttpAttributeRoutes();
    //            //appBuilder.UseWebApi(config);
    //            //Owin.CorsExtensions.UseCors(appBuilder,
    //            //Microsoft.Owin.Cors.CorsOptions.AllowAll);

    //            _host = Host.CreateDefaultBuilder()
    //                           .ConfigureWebHostDefaults(webHostBuilder =>
    //                           {
    //                               webHostBuilder.UseStartup<Startup>();
    //                           })
    //                           .Build();

    //            _host.Start();
    //        }

    //        //protected override void OnClosing(CancelEventArgs e)
    //        //{
    //        //    _host.Dispose();
    //        //    base.OnClosing(e);
    //        //}
    //    }
    //    }

    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
        }

        public void Configure(IApplicationBuilder app)
        {
            app.UseRouting();

            app.UseEndpoints(routes =>
            {
                routes.MapControllers();
            });
        }
    }

    public class HomeController
    {
        [HttpGet("/")]
        public string Get() => "Hello World";
    }
}
