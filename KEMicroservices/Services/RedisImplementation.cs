using KEMicroservices.Database;
using KEMicroservices.Interfaces;
using log4net;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace KEMicroservices.Services
{
    public class RedisImplementation : ICacheService
    {
        ILog log = LogManager.GetLogger(typeof(RedisImplementation));
        private readonly DatabaseContext _dbContext;
        private readonly IConnectionMultiplexer _connectionMultiplexer;

        public RedisImplementation(DatabaseContext dbContext, IConnectionMultiplexer connectionMultiplexer)
        {
            this._dbContext = dbContext;
            this._connectionMultiplexer = connectionMultiplexer;
        }
        public void SET_CACHE_VALUE(Transactions transaction)
        {
            string stanId = transaction.stan;
            try
            {
                log.Debug(stanId + " ========================================>");
                log.Debug(stanId + " ==> SetCacheValue");
                IDatabase db = _connectionMultiplexer.GetDatabase();
                string obj = JsonConvert.SerializeObject(transaction);
                log.Debug(stanId + " ==> Object to cache: ");
                log.Debug(stanId + " ==> " + obj);
                db.StringSet("key_" + stanId, obj);
            }
            catch(Exception ex)
            {
                log.Error(stanId + " ==> " + ex.Message.ToString());
            }
            log.Debug(stanId + " ========================================>");
        }

        public void REDIS_TO_DATABASE()
        {
            try
            {
                log.Debug("REDIS_TO_DATABASE ========================================>");
                IDatabase db = _connectionMultiplexer.GetDatabase();
                EndPoint endPoint = _connectionMultiplexer.GetEndPoints().First();
                RedisKey[] keys = _connectionMultiplexer.GetServer(endPoint).Keys(pattern: "*").ToArray();
                log.Debug("Keys Count: " + keys.Length);
                foreach (string key in keys)
                {
                    log.Debug("Get Key Value: " + key);
                    string value = db.StringGet(key);
                    log.Debug("Key Value: " + value);
                    Transactions transaction = JsonConvert.DeserializeObject<Transactions>(value);
                    if (checkConnection())
                    {
                        try
                        {
                            _dbContext.transactions.Add(transaction);
                            if(_dbContext.SaveChanges() == 1)
                            {
                                log.Debug(transaction.stan + " ==> Record inserted successfully.");
                                try
                                {
                                    log.Debug("Now deleting key: " + key);
                                    db.KeyDelete(key);
                                }
                                catch(Exception ex)
                                {
                                    log.Debug(transaction.stan + " ==> Error Deleting Key: " + key);
                                    log.Debug(transaction.stan + " ==> " + ex.Message.ToString());
                                }
                            }
                            else
                                log.Debug(transaction.stan + " ==> Unable to insert record in database");
                        }
                        catch (Exception ex)
                        {
                            log.Error(transaction.stan + " ==> Exception Inserting Record from Redis");
                            log.Error(transaction.stan + " ==> " + ex.Message.ToString());
                        }
                        log.Debug(transaction.stan + " ========================================>");
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("REDIS_TO_DATABASE " + ex.Message.ToString());
            }
            log.Debug("REDIS_TO_DATABASE End: ========================================>");
        }

        private bool checkConnection()
        {
            try
            {
                log.Debug("checkConnection  ========================================>");
                var conn = this._dbContext.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open)
                {
                    log.Debug("connection open Request");
                    conn.Open();
                }
                log.Debug("checkConnection End: ========================================>");
                return true;
            }
            catch (Exception ex)
            {
                log.Error("checkConnection: " + ex.Message.ToString());
                log.Debug("checkConnection End:  ========================================>");
                return false;
            }
        }
    }
}
