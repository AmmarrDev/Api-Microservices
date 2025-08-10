using KEMicroservices.Interfaces;
using KEMicroservices.RequestModels;
using log4net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KEMicroservices.Services.BackgroundServices
{
    public class AutoRectifierWorker : BackgroundService
    {
        ILog log = LogManager.GetLogger(typeof(AutoRectifierWorker));
        private readonly IConfiguration _configuration;

        private readonly IAutoRectifier _autoRectifier;

        public AutoRectifierWorker(IConfiguration configuration, IServiceProvider serviceProvider)
        {
            this._configuration = configuration;
            this._autoRectifier = serviceProvider.CreateScope().ServiceProvider.GetRequiredService<IAutoRectifier>();
        }
        protected async override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
              
                        Random generator = new Random();
                        string random = generator.Next(0, 1000000).ToString("D6");

                        getTicketInfoNew ticketInfo = new getTicketInfoNew
                        {
                            stan = random,
                            cli = "",
                            agentId = "",
                            callId = "",
                            code = ""
                        };


                        log.Debug("ExecuteAsync ==========================================>");
                        log.Debug("Executing Service at: " + DateTimeOffset.Now);
                        this._autoRectifier.ZBAPI_SERVICE_TICKET_INFO_NEW(ticketInfo);
                        log.Debug("Executed Successfully at: " + DateTimeOffset.Now);
                        log.Debug("ExecuteAsync ==========================================>");

                    
                }
                catch (Exception ex)
                {
                    log.Error("ExecuteAsync: " + ex.Message.ToString());
                    log.Debug("ExecuteAsync End: ==========================================>");
                }
                //Delay of 10 minutes 600000 
                await Task.Delay(14400000, stoppingToken);
            }
        }
    }
}
