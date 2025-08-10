using KEMicroservices.Database;
using KEMicroservices.Interfaces;
using KEMicroservices.RequestModels;
using log4net;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Services
{
    public class LanguageInfo : ILanguage
    {
        ILog log = LogManager.GetLogger(typeof(LanguageInfo));
        private readonly IConfiguration _configuration;
        private readonly DatabaseContext _context;
        private readonly ISaveTransaction _transaction;

        public LanguageInfo(DatabaseContext context, IConfiguration configuration, ISaveTransaction transaction)
        {
            this._configuration = configuration;
            this._context = context;
            this._transaction = transaction;
        }
        public Language GET_LANGUAGE(getLanguage getLang)
        {
            log.Debug(getLang.stan + " ========================================>");
            log.Debug(getLang.stan + "GET_LANGUAGE");
            Language result = null;
            log.Debug(getLang.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(getLang));
            try
            {
                result = _context.language.FirstOrDefault(x => x.ani == getLang.cli);
                log.Debug(getLang.stan + " ==> Response From Database: " + JsonConvert.SerializeObject(result));
                if (result == null)
                {
                    Language res = new Language {
                        existence = "no"
                    };
                    log.Debug(getLang.stan + " ========================================>");
                    _transaction.INSERT_RECORD("GET_LANGUAGE", getLang.stan, getLang.cli, getLang.agentId, getLang.callId,
                                                "failure", null, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("GET_LANGUAGE"));
                    return res;
                }
            }
            catch (Exception ex)
            {
                log.Error(getLang.stan + " ==> " + ex.Message.ToString());
                result = null;
            }
            log.Debug(getLang.stan + " ========================================>");
            _transaction.INSERT_RECORD("GET_LANGUAGE", getLang.stan, getLang.cli, getLang.agentId, getLang.callId,
                                        (result == null ? "failure" : "success"), null, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("GET_LANGUAGE"));
            return result;
        }

        public int SET_LANGUAGE(setLanguage setLang)
        {
            log.Debug(setLang.stan + " ========================================>");
            log.Debug(setLang + "SET_LANGUAGE");
            int result = 0;
            log.Debug(setLang.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(setLang));
            try
            {
                Language lang = new Language
                {
                    ani = setLang.cli,
                    language = setLang.language,
                    inputCount = 1
                };
                _context.language.Add(lang);
                result = _context.SaveChanges();
                log.Debug(setLang + "  ==> Response: Success");
            }
            catch (Exception ex)
            {
                log.Error(setLang.stan + " ==> " + ex.Message.ToString());
                result = 0;
            }
            log.Debug(setLang.stan + " ========================================>");
            _transaction.INSERT_RECORD("SET_LANGUAGE", setLang.stan, setLang.cli, setLang.agentId, setLang.callId,
                                        (result == 0 ? "failure" : "success"), setLang.language, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("SET_LANGUAGE"));
            return result;
        }

        public int UPDATE_LANGUAGE(updateLanguage updateLang)
        {
            log.Debug(updateLang.stan + " ========================================>");
            log.Debug(updateLang.stan + "UPDATE_LANGUAGE");
            int result = 0;
            log.Debug(updateLang.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(updateLang));
            try
            {
                Language lang = _context.language.FirstOrDefault(x => x.ani == updateLang.cli);
                if(lang != null)
                {
                    lang.language = updateLang.language;
                    lang.inputCount = updateLang.count;
                    _context.SaveChanges();
                    log.Debug(updateLang + "  ==> Response: Success");
                    result = 1;
                }
            }
            catch (Exception ex)
            {
                log.Error(updateLang.stan + " ==> " + ex.Message.ToString());
                result = 0;
            }
            log.Debug(updateLang.stan + " ========================================>");
            _transaction.INSERT_RECORD("UPDATE_LANGUAGE", updateLang.stan, updateLang.cli, updateLang.agentId, updateLang.callId,
                                       (result == 0 ? "failure" : "success"), updateLang.language, updateLang.count.ToString(), null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("UPDATE_LANGUAGE"));
            return result;
        }
    }
}
