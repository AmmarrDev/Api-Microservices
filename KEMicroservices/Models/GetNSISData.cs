using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class GetNSISDataInput
    {
        public string CONTRACT_ACCOUNT { get; set; }
        public string FEEDER_ID { get; set; }
        public string DTS_ID { get; set; }
    }
    public class GetNSISDataOutput
    {
        public IT_NSIS[] IT_NSIS { get; set; }
    }

    public class IT_NSIS
    {
        public string DTS_ID { get; set; }
        public string DTS_NAME { get; set; }
        public string FDR_ID { get; set; }
        public string ORIGINAL_FDR { get; set; }
        public string CURRENT_FDR { get; set; }
        public string CURRENT_FDR_ID { get; set; }
        public string BRK_TYPE { get; set; }
        public string FAULT_TYPE { get; set; }
        public string OUTAGE_REASON { get; set; }
        public string LEVEL2 { get; set; }
        public string TRIP_DATE { get; set; }
        public string TRIP_TIME { get; set; }
        public string EST_TIME_HH { get; set; }
        public string EST_TIME_MIN { get; set; }
        public string TICKET_NO { get; set; }
    }

    public class GetNSISDataMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<GetNSISDataInput>()
                .Property(x => x.CONTRACT_ACCOUNT)
                .HasParameterName("CONTRACT_ACCOUNT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);


            mapper.Parameter<GetNSISDataInput>()
                .Property(x => x.FEEDER_ID)
                .HasParameterName("FEEDER_ID")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);

            mapper.Parameter<GetNSISDataInput>()
                .Property(x => x.DTS_ID)
                .HasParameterName("DTS_ID")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);

            mapper.Parameter<GetNSISDataOutput>()
                .Property(x => x.IT_NSIS)
                .HasParameterName("IT_NSIS")
                .HasParameterType(RfcFieldType.Table)
                .MaxLength(40);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.DTS_ID)
                .HasParameterName("DTS_ID")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.DTS_NAME)
                .HasParameterName("DTS_NAME")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(200);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.FDR_ID)
                .HasParameterName("FDR_ID")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.ORIGINAL_FDR)
                .HasParameterName("ORIGINAL_FDR")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(200);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.CURRENT_FDR_ID)
                .HasParameterName("CURRENT_FDR_ID")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.CURRENT_FDR)
                .HasParameterName("CURRENT_FDR")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(200);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.BRK_TYPE)
                .HasParameterName("BRK_TYPE")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.FAULT_TYPE)
                .HasParameterName("FAULT_TYPE")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(50);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.OUTAGE_REASON)
                .HasParameterName("OUTAGE_REASON")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(255);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.LEVEL2)
                .HasParameterName("LEVEL2")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(20);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.TRIP_DATE)
                .HasParameterName("TRIP_DATE")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.TRIP_TIME)
                .HasParameterName("TRIP_TIME")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.EST_TIME_HH)
                .HasParameterName("EST_TIME_HH")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.EST_TIME_MIN)
                .HasParameterName("EST_TIME_MIN")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<IT_NSIS>()
                .Property(x => x.TICKET_NO)
                .HasParameterName("TICKET_NO")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);
        }
    }
}
