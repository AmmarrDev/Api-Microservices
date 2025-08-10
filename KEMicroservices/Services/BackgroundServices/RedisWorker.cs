using KEMicroservices.Interfaces;
using log4net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KEMicroservices.Services.BackgroundServices
{
    public class RedisWorker : BackgroundService
    {
        ILog log = LogManager.GetLogger(typeof(RedisWorker));
        private readonly ICacheService _cacheService;

        public RedisWorker(IServiceProvider serviceProvider)
        {
            this._cacheService = serviceProvider.CreateScope().ServiceProvider.GetRequiredService<ICacheService>();
        }
        protected async override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    log.Debug("ExecuteAsync ==========================================>");
                    log.Debug("Executing Service at: " + DateTimeOffset.Now);
                    this._cacheService.REDIS_TO_DATABASE();
                    log.Debug("Executed Successfully at: " + DateTimeOffset.Now);
                    log.Debug("ExecuteAsync ==========================================>");
                }
                catch (Exception ex)
                {
                    log.Error("ExecuteAsync: " + ex.Message.ToString());
                    log.Debug("ExecuteAsync End: ==========================================>");
                }
                //Delay of 10 minutes 600000
                await Task.Delay(600000, stoppingToken);
            }
        }
    }
}
