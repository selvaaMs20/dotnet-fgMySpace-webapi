using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using FGLIAttendanceApp.Models;
using FGLIAttendanceApp.Helpers;
using FGLIAttendanceApp.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.FileProviders;
using System.IO;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using Microsoft.Data.SqlClient.AlwaysEncrypted.AzureKeyVaultProvider;
using Microsoft.Extensions.Azure;
using Azure.Identity;

namespace FGLIAttendanceApp
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            AppEnvironment = env;
    }

        public IConfiguration Configuration { get; }
        public IWebHostEnvironment AppEnvironment { get; }


        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            //add the CognitiveService to Services    
            services.Configure<CognitiveSettings>(Configuration.GetSection("CognitiveService"));
            services.Configure<AppRemoteConfig>(Configuration.GetSection("AppRemoteConfig"));
            services.Configure<SFInterfaceSettings>(Configuration.GetSection("SFInterfaceSettings"));
            services.Configure<EmailSettings>(Configuration.GetSection("EmailSettings"));
            services.Configure<SystemBusyEmailSettings>(Configuration.GetSection("SystemBusyEmailSettings"));
            services.Configure<SMSSettings>(Configuration.GetSection("SMSSettings"));
            services.Configure<List<APIUser>>(Configuration.GetSection("APIUsers"));
            services.Configure<FireBaseSettings>(Configuration.GetSection("FireBaseSettings"));
            services.AddAzureClients(buildr => { buildr.UseCredential(new DefaultAzureCredential()); });

            var AzureKeyVaultConfigRead = Configuration.GetSection("AzureKeyVaultConfig");
            var keyVaultSettings = AzureKeyVaultConfigRead.Get<AzureKeyVaultSetting>();
            services.Configure<AzureKeyVaultSetting>(AzureKeyVaultConfigRead);
            initializeAzureKeyVaultProviderForSQLEncryption(keyVaultSettings);

            string connectionString = Configuration.GetConnectionString("DBConnection");
            

            //string dbPassword = Configuration.GetConnectionString("DBPassword-" + AppEnvironment.EnvironmentName);
            //connectionString = connectionString.Replace("{PASSWORD}", dbPassword);
            services.AddDbContext<FGDBContext>(item =>
            item.UseSqlServer(connectionString));
            //SqlConnection connection = new SqlConnection(Configuration.GetConnectionString("DBConnection"));
            //services.AddDbContext<FGDBContext>(item =>
            //item.UseSqlServer(connection));

            services.AddScoped<ICognitiveHelper, CognitiveServiceHelper>();
            services.AddScoped<IntegrationHelper>();
            services.AddScoped<PhotoFaceDBHelper>();
            services.AddScoped<APIErrorHelper>();
            services.AddScoped<SFInterfaceHelper>();

            // configure DI for application services
            services.AddScoped<IUserService, UserService>();

            // configure basic authentication 
            services.AddAuthentication("BasicAuthentication")
                .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("BasicAuthentication", null);

            services.AddControllers();
            services.AddControllers(options =>
                        options.Filters.Add(new ApiExceptionFilter()));

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            var supportedCultures = new[] { "en-IN" };
            var localizationOptions = new RequestLocalizationOptions().SetDefaultCulture(supportedCultures[0])
                .AddSupportedCultures(supportedCultures)
                .AddSupportedUICultures(supportedCultures);

            app.UseRequestLocalization(localizationOptions);

            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }


        private ClientCredential _clientCredential;
        private void initializeAzureKeyVaultProviderForSQLEncryption(AzureKeyVaultSetting azureKeyVaultSetting)
        {
            _clientCredential = new ClientCredential(azureKeyVaultSetting.ClientId, azureKeyVaultSetting.ClientSecret);

            SqlColumnEncryptionAzureKeyVaultProvider azureKeyVaultProvider =
              new SqlColumnEncryptionAzureKeyVaultProvider(getTokenFromAzKeyVault);

            Dictionary<string, SqlColumnEncryptionKeyStoreProvider> providers =
              new Dictionary<string, SqlColumnEncryptionKeyStoreProvider>();

            providers.Add(SqlColumnEncryptionAzureKeyVaultProvider.ProviderName, azureKeyVaultProvider);
            SqlConnection.RegisterColumnEncryptionKeyStoreProviders(providers);
        }


        private async Task<string> getTokenFromAzKeyVault(string authority, string resource, string scope)
        {
            var authContext = new AuthenticationContext(authority);
            AuthenticationResult result = await authContext.AcquireTokenAsync(resource, _clientCredential);

            if (result == null)
                throw new InvalidOperationException("Failed to obtain the access token");
            return result.AccessToken;
        }
    }
}
