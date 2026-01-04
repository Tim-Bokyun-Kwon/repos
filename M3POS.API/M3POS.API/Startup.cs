using M3.API.M3P.JWT;
using M3.API.M3P.Users;
using M3.Dal.Harness;
using M3.Email;
using M3.Ordering.StoreCredit;
using M3.Store;
using M3.WebPayment;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;

namespace M3POS.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;

            string mode = Configuration["OperatingMode"];
            int opMode = M3.Dal.Entity.DalConst.KEY_UNDEFINED;
            string sqlConnectionKey = "SQLDBConnection";
            if (int.TryParse(mode, out opMode))
            {
                if (opMode == (int)OperationMode.Debug)
                    sqlConnectionKey += "_DebugMode";
                else if (opMode == (int)OperationMode.Remote)
                    sqlConnectionKey += "_Remote";
            }
            if (opMode != M3.Dal.Entity.DalConst.KEY_UNDEFINED && Enum.IsDefined(typeof(OperationMode), opMode))
            {
                DalHarness.OPERATION_MODE = (OperationMode)opMode;
            }

            string zone = DalHarness.OPERATION_MODE == OperationMode.Production ? "PRD" : "DEV";
            string connectionKey = $"DBConnection_{zone}";
            string connectionString = Configuration.GetConnectionString(connectionKey);
            string appp = Configuration["WCFNetHostUrl"];
            DalHarness.RegisterConnectionString(connectionString);
            M3.SystemSettings.POSSettings.CompanyName = Configuration["CompanyName"];
            M3.SystemSettings.POSSettings.AdminEmail = Configuration["AdminEmail"];
            EmailSettings.FromEmail = Configuration["EmailSettings:From"];
            EmailSettings.AuthPW = Configuration["EmailSettings:Auth"];
            EmailSettings.Host = Configuration["EmailSettings:Host"];
            string port = Configuration["EmailSettings:Port"];
            int intPort;
            if (int.TryParse(port, out intPort))
            {
                EmailSettings.Port = intPort;
            }
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            string issuer = Configuration["Jwt:Issuer"];
            string audience = Configuration["Jwt:Audience"];
            string securityKey = Configuration["Jwt:SecretKey"];

            string appZone = DalHarness.OPERATION_MODE == OperationMode.Production ? "PRD" : "DEV";
            string squareConfig = $"Square_{appZone}";
            M3.TextService.SMS.RegisterInfo(Configuration["Twilio:AccountSid"], Configuration["Twilio:AuthToken"], Configuration["Twilio:FromNumber"]);

            Store_Manager.Initialize();
            WebPaymentManager.Initialize();
            if (DalHarness.OPERATION_MODE != OperationMode.Production)
            {
                string storeEndPoint = Configuration["WCFNetHostUrl"];
                var stores = Store_Manager.GetAllStores();
                foreach (var store in stores)
                {
                    store.IpAddress.Value = storeEndPoint;
                }
                //foreach(var store in WebPaymentManager.GetAllStores())
                //{
                //    store.AccessToken = Configuration[$"{squareConfig}:AccessToken"];
                //    store.ApplicationId = Configuration[$"{squareConfig}:ApplicationId"];
                //    store.LocationId = Configuration[$"{squareConfig}:LocationId"];
                //}
            }
            StoreCreditManager.RegisterStoreCreditMenuCategory();
            StoreCreditManager.RegisterStoreCredit();

            string taxRate = Configuration["TaxRate"];
            double rate = 0.13;
            if (double.TryParse(taxRate, out rate))
            {
                WebPaymentCore.TaxRate = rate;
            }

            bool IsSchemaOk = DBSchemaChecker.CheckDatabaseSchema();
            if (!IsSchemaOk)
            {
                //MessageboxManager msg = new MessageboxManager();
                //msg.ShowMessagebox("Database Schema does not matched with actual database. please contact adminstrator", "Database Schema Error", MessageBoxImage.Error);
                throw new Exception("Database Schema does not matched with actual database. please contact adminstrator");
            }

            services.AddControllers();
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });
            JWTCore.RegisterAuthInfo(issuer, audience);
            JWTCore.RegisterSecurityKey(securityKey);
            services.AddAuthorization(config =>
            {
                config.AddPolicy(Policies.Admin, Policies.AdminPolicy());
                config.AddPolicy(Policies.User, Policies.UserPolicy());
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseRouting();
            app.UseCors(x => x.AllowAnyMethod().AllowAnyOrigin());

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
