using KEMicroservices.Models;
using KEMicroservices.RequestModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Interfaces
{
    public interface IAutoRectifier
    {
        TicketInfoNewOutput ZBAPI_SERVICE_TICKET_INFO_NEW(getTicketInfoNew ticketInfo);
        ChangeTicketStatusNewOutput ZBAPI_CHNG_TKT_STAT_NEW(changeTicketStatusNew ticketStatusNew);
        ChangeTicketStatusFinalOutput ZBAPI_CHNG_TKT_STAT_HT_LT_FINL(changeTicketStatusFinal ticketStatusFinal);
        TicketInfoNewOutput ZBAPI_SERVICE_TICKET_INFO_NEW_CAS(getTicketInfoNewCAS ticketInfoCAS);
        int ZBAPI_SERVICE_TICKET_INFO_NEW_CAS_UPDATE(getTicketInfoNewCAS ticketInfoCAS);
        int ZBAPI_SERVICE_TICKET_INFO_NEW_UPDATE_STATUS(getTicketInfoNew ticketInfo);
        int ZBAPI_SERVICE_TICKET_INFO_NEW_UPDATE_TAT(getTicketInfoNew ticketInfo);


    }
}
