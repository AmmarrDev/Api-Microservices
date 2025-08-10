using KEMicroservices.Interfaces;
using KEMicroservices.Models;
using KEMicroservices.RequestModels;
using log4net;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace KEMicroservices.Services
{
    public class LoadShedding : ILoadShedding
    {
        ILog log = LogManager.GetLogger(typeof(LoadShedding));
        private readonly IConfiguration _configuration;
        private readonly ISaveTransaction _transaction;
        private readonly string _baseUrl;

        public LoadShedding(IConfiguration configuration, ISaveTransaction transaction)
        {
            this._configuration = configuration;
            this._transaction = transaction;
            this._baseUrl = this._configuration.GetValue<string>("OMSUrl");
        }
        public GetFeederData GET_FEEDER_DATA(getFeederData feederData)
        {
            log.Debug(feederData.stan + " ========================================>");
            log.Debug(feederData.stan + " ==> GET_FEEDER_DATA");
            GetFeederData result = null;
            log.Debug(feederData.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(feederData));
            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    string finalUrl = this._baseUrl + feederData.dtsId;
                    log.Debug(feederData.stan + " ==> URL to Consume: " + finalUrl);
                    using (HttpResponseMessage response = httpClient.GetAsync(finalUrl).GetAwaiter().GetResult())
                    {
                        string apiResponse = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                        log.Debug(feederData.stan + " ==> Response From API: " + apiResponse);
                        result = JsonConvert.DeserializeObject<GetFeederData>(apiResponse);

                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(feederData.stan + " ==> " + ex.Message.ToString());
                result = null;
            }
            log.Debug(feederData.stan + " ========================================>");
            _transaction.INSERT_RECORD("GET_FEEDER_DATA", feederData.stan, feederData.cli, feederData.agentId, feederData.callId,
                                     (result == null ? "failure" : "success"), feederData.dtsId, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("GET_FEEDER_DATA"));


            return result;
        }
    }
}
