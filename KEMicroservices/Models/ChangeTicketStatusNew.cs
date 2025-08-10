using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class ChangeTicketStatusNewOutput
    {
        public string RET { get; set; }
        public string ZEXCEPTION { get; set; }
    }
    public class ChangeTicketStatusNewInput
    {
        public string TICKTNO { get; set; }
        public string NSTAT { get; set; }
        public string RESOLUTIONHOURS { get; set; }
        public string STATUS { get; set; }
    }

    public class ChangeTicketStatusNewMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<ChangeTicketStatusNewInput>()
                .Property(x => x.TICKTNO)
                .HasParameterName("TICKTNO")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<ChangeTicketStatusNewInput>()
                .Property(x => x.NSTAT)
                .HasParameterName("NSTAT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(7);

            mapper.Parameter<ChangeTicketStatusNewInput>()
                .Property(x => x.RESOLUTIONHOURS)
                .HasParameterName("RESOLUTIONHOURS")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(3);

            mapper.Parameter<ChangeTicketStatusNewInput>()
                .Property(x => x.STATUS)
                .HasParameterName("STATUS")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);

            mapper.Parameter<ChangeTicketStatusNewOutput>()
                .Property(x => x.RET)
                .HasParameterName("RET")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(45);

            mapper.Parameter<ChangeTicketStatusNewOutput>()
                .Property(x => x.ZEXCEPTION)
                .HasParameterName("ZEXCEPTION")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);
        }
    }
}
