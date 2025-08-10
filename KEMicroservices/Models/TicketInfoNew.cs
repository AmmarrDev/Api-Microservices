using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class TicketInfoNewInput
    {
        public string IBC_CODE { get; set; }
    }
    public class TicketInfoNewOutput
    {
        public TicketInfoNew[] TicketInfoNewTable { get; set; }
    }

    public class TicketInfoNew
    {
        public string TICKET_NO { get; set; }
        public string DATE_CR { get; set; }
        public string TIME_CR { get; set; }
        public string COMP_DATE { get; set; }
        public string COMP_TIME { get; set; }
        public string CONTACT_NUMBER { get; set; }
        public string MOBILE_NUMBER { get; set; }
        public string CA { get; set; }
        public string IBC { get; set; }
        public string ZEXCEPTION { get; set; }
        public string CREATED_BY { get; set; }
    }
    public static class TicketInfoNewMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<TicketInfoNewInput>()
                .Property(x => x.IBC_CODE)
                .HasParameterName("IBC_CODE")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(4);

            mapper.Parameter<TicketInfoNewOutput>()
                .Property(x => x.TicketInfoNewTable)
                .HasParameterName("TICKET_INFO")
                .HasParameterType(RfcFieldType.Table);

            mapper.Parameter<TicketInfoNew>()
                .Property(x => x.TICKET_NO)
                .HasParameterName("TICKET_NO")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<TicketInfoNew>()
                .Property(x => x.DATE_CR)
                .HasParameterName("DATE_CR")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<TicketInfoNew>()
                .Property(x => x.TIME_CR)
                .HasParameterName("TIME_CR")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(8);

            mapper.Parameter<TicketInfoNew>()
                .Property(x => x.COMP_DATE)
                .HasParameterName("COMP_DATE")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<TicketInfoNew>()
                .Property(x => x.COMP_TIME)
                .HasParameterName("COMP_TIME")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(8);

            mapper.Parameter<TicketInfoNew>()
                .Property(x => x.CONTACT_NUMBER)
                .HasParameterName("CONTACT_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(15);

            mapper.Parameter<TicketInfoNew>()
                .Property(x => x.MOBILE_NUMBER)
                .HasParameterName("MOBILE_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(15);

            mapper.Parameter<TicketInfoNew>()
                .Property(x => x.CA)
                .HasParameterName("CA")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);

            mapper.Parameter<TicketInfoNew>()
                .Property(x => x.IBC)
                .HasParameterName("IBC")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(4);

            mapper.Parameter<TicketInfoNew>()
                .Property(x => x.ZEXCEPTION)
                .HasParameterName("ZEXCEPTION")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);

            mapper.Parameter<TicketInfoNew>()
                .Property(x => x.CREATED_BY)
                .HasParameterName("CREATED_BY")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);
        }
    }
}
