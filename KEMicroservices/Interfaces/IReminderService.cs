using KEMicroservices.Models;
using KEMicroservices.RequestModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Interfaces
{
    public interface IReminderService
    {
        StarConsumerOutput ZBAPI_STAR_CONSUMER(starConsumer strConsumer);
        StarConsumerCOutput ZBAPI_STAR_CONSUMER_C(starConsumerC strConsumerC);
    }
}
