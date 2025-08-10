using KEMicroservices.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Interfaces
{
    public interface ICacheService
    {
        void SET_CACHE_VALUE(Transactions transaction);
        void REDIS_TO_DATABASE();
    }
}
