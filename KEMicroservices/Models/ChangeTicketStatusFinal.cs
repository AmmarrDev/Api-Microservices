using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class ChangeTicketStatusFinalOutput
    {
        public string RET { get; set; }
        public string ZEXCEPTION { get; set; }
    }
    public class ChangeTicketStatusFinalInput
    {
        public string TICKTNO { get; set; }
        public string NSTAT { get; set; }
        public string RESOLUTIONHOURS { get; set; }
        public string STATUS { get; set; }
    }

    public class ChangeTicketStatusFinalMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<ChangeTicketStatusFinalInput>()
                .Property(x => x.TICKTNO)
                .HasParameterName("TICKTNO")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<ChangeTicketStatusFinalInput>()
                .Property(x => x.NSTAT)
                .HasParameterName("NSTAT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(7);

            mapper.Parameter<ChangeTicketStatusFinalInput>()
                .Property(x => x.RESOLUTIONHOURS)
                .HasParameterName("RESOLUTIONHOURS")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(3);

            mapper.Parameter<ChangeTicketStatusFinalInput>()
                .Property(x => x.STATUS)
                .HasParameterName("STATUS")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);

            mapper.Parameter<ChangeTicketStatusFinalOutput>()
                .Property(x => x.RET)
                .HasParameterName("RET")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(45);

            mapper.Parameter<ChangeTicketStatusFinalOutput>()
                .Property(x => x.ZEXCEPTION)
                .HasParameterName("ZEXCEPTION")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);
        }
    }
}
