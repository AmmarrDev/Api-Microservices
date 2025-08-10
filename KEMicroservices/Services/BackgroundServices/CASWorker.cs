using KEMicroservices.Interfaces;
using KEMicroservices.RequestModels;
using log4net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace KEMicroservices.Services.BackgroundServices
{
    public class CASWorker : BackgroundService
    {

      
     
            ILog log = LogManager.GetLogger(typeof(CASWorker));
            private readonly IAutoRectifier _autoRectifier;

            public CASWorker(IServiceProvider serviceProvider)
            {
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

                        getTicketInfoNewCAS ticketInfoCAS = new getTicketInfoNewCAS
                        {
                                                
                            stan = random,
                            cli = "",
                            agentId = "",
                            callId = "",
                            Q1 = "",
                            Q2 = "",
                            Q3 = "",
                            Q4 = "",
                            code = "",
                            status = ""
                         };


                        log.Debug("ExecuteAsync ==========================================>");
                        log.Debug("Executing Service at: " + DateTimeOffset.Now);
                        this._autoRectifier.ZBAPI_SERVICE_TICKET_INFO_NEW_CAS(ticketInfoCAS);
                        log.Debug("Executed Successfully at: " + DateTimeOffset.Now);
                        log.Debug("ExecuteAsync ==========================================>");
                    }
                    catch (Exception ex)
                    {
                        log.Error("ExecuteAsync: " + ex.Message.ToString());
                        log.Debug("ExecuteAsync End: ==========================================>");
                    }
                    //Delay of 10 minutes 600000
                    await Task.Delay(3600000, stoppingToken);
                }
            }
        }
    }


