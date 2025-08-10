using KEMicroservices.Interfaces;
using KEMicroservices.RequestModels;
using log4net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Globalization;


namespace KEMicroservices.Services.BackgroundServices
{
    public class ReminderWorker : BackgroundService
    {

            ILog log = LogManager.GetLogger(typeof(ReminderWorker));
            private readonly IReminderService _reminderService;

            public ReminderWorker(IServiceProvider serviceProvider)
            {
                this._reminderService = serviceProvider.CreateScope().ServiceProvider.GetRequiredService<IReminderService>();
            }
            protected async override Task ExecuteAsync(CancellationToken stoppingToken)
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        Random generator = new Random();
                        string random = generator.Next(0, 1000000).ToString("D6");


                    starConsumerC strConsumerC  = new starConsumerC
                    {

                            stan = random,
                            cli = "",
                            agentId = "",
                            callId = "",
                            sysDate = DateTime.Now.ToString("dd'.'MM'.'yyyy", CultureInfo.InvariantCulture)
                    };


                        log.Debug("ExecuteAsync ==========================================>");
                        log.Debug("Executing Service at: " + DateTimeOffset.Now);
                        this._reminderService.ZBAPI_STAR_CONSUMER_C(strConsumerC);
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
