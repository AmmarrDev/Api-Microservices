
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System.Threading.Tasks;
using KEMicroservices.Interfaces;
using Microsoft.EntityFrameworkCore;
using KEMicroservices.Database;
using KEMicroservices.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using StackExchange.Redis;
using KEMicroservices.Services.BackgroundServices;

namespace KEMicroservices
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
            services.AddDbContext<DatabaseContext>(options => options.UseSqlServer(
                Configuration.GetConnectionString("DBContext")));
            
            services.AddSingleton<IConnectionMultiplexer>(x =>
                ConnectionMultiplexer.Connect(Configuration.GetValue<string>("RedisConnection")));

            services
                .AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNamingPolicy = null;
                });

            services
                .AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "KEMicroservices", Version = "v1" });
            });

            var tokenConfiguration = Configuration.GetSection("tokenConfiguration");
            string clientId = tokenConfiguration.GetValue<string>("clientId");
            string tokenSecret = tokenConfiguration.GetValue<string>("tokenSecret");
            string encKey = Configuration.GetValue<string>("encryptionKey");

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(tokenSecret)),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
                x.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        var exceptionType = context.Exception.GetType();
                        if (exceptionType == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.StatusCode = 403;
                            context.Response.WriteAsync(
                            JsonConvert.SerializeObject(new
                            {
                                error = "Token Expired"
                            }));
                        }
                        else if (exceptionType == typeof(SecurityTokenInvalidSignatureException))
                        {
                            context.Response.StatusCode = 401;
                            context.Response.WriteAsync(
                            JsonConvert.SerializeObject(new
                            {
                                error = "Invalid Token"
                            }));
                        }
                        return Task.CompletedTask;
                    },
                    //OnMessageReceived = context =>
                    //{ }
                };
            });

            SapCRMConnection sapCRMConnection = new SapCRMConnection(Configuration);
            sapCRMConnection.CheckSAPCRMConnection();
            SapISUConnection sapISUConnection = new SapISUConnection(Configuration);
            sapISUConnection.CheckSAPISUConnection();

            services.AddSingleton<IJwtHandler>(new AuthenticationService(clientId, tokenSecret, encKey));
            services.AddScoped<ILanguage, LanguageInfo>();
            services.AddScoped<IAutoRectifier, AutoRectifier>();
            services.AddScoped<ICustomerIdentification, CustomerIdentification>();
            services.AddScoped<IFaultInformation, FaultInformation>();
            services.AddScoped<ILoadShedding, LoadShedding>();
            services.AddScoped<IComplaints, GetComplaints>();
            services.AddScoped<IBillDetail, BillDetail>();
            services.AddScoped<IReminderService, ReminderService>();
            services.AddScoped<ISaveTransaction, SaveTransaction>();
            services.AddScoped<ICacheService, RedisImplementation>();
            services.AddScoped<ISMSConfiguration, SMSConfiguration>();
            services.AddScoped<ICallLogData, CallLogData>();
            services.AddScoped<IFeedback, Feedback>();
            services.AddScoped<IMenuCount, MenuCount>();
            services.AddHostedService<RedisWorker>();
            services.AddHostedService<AutoRectifierWorker>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "KEMicroservices v1"));
            }

            loggerFactory.AddLog4Net();

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
