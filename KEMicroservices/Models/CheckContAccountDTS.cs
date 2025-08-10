using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class CheckContAccountDTSOutput
    {
        public string FLAG { get; set; }
        public string CONSUMER_NUMBER { get; set; }
        public string DTS_ID { get; set; }
        public string FEEDER_ID { get; set; }
        public string FEEDER_NAME { get; set; }
        public string EX_CODE { get; set; }
        public string EX_NAME { get; set; }
        public string EX_REG { get; set; }
        public BAPIRET2 RETURN { get; set; }
    }
    public class CheckContAccountDTSInput
    {
        public string ACCOUNT_NUMBER { get; set; }
    }

    public class CheckContAccountDTSMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<CheckContAccountDTSInput>()
                .Property(x => x.ACCOUNT_NUMBER)
                .HasParameterName("ACCOUNT_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);


            mapper.Parameter<CheckContAccountDTSOutput>()
                .Property(x => x.FLAG)
                .HasParameterName("FLAG")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(1);

            mapper.Parameter<CheckContAccountDTSOutput>()
                .Property(x => x.RETURN)
                .HasParameterName("RETURN")
                .HasParameterType(RfcFieldType.Structure);

            mapper = BAPIRET2Mapper.ParameterMapping(mapper);

            mapper.Parameter<CheckContAccountDTSOutput>()
                .Property(x => x.CONSUMER_NUMBER)
                .HasParameterName("CONSUMER_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(20);

            mapper.Parameter<CheckContAccountDTSOutput>()
                .Property(x => x.DTS_ID)
                .HasParameterName("DTS_ID")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);

            mapper.Parameter<CheckContAccountDTSOutput>()
               .Property(x => x.FEEDER_ID)
               .HasParameterName("FEEDER_ID")
               .HasParameterType(RfcFieldType.Char)
               .MaxLength(40);

            mapper.Parameter<CheckContAccountDTSOutput>()
               .Property(x => x.FEEDER_NAME)
               .HasParameterName("FEEDER_NAME")
               .HasParameterType(RfcFieldType.Char)
               .MaxLength(40);

            mapper.Parameter<CheckContAccountDTSOutput>()
               .Property(x => x.EX_CODE)
               .HasParameterName("EX_CODE")
               .HasParameterType(RfcFieldType.Char)
               .MaxLength(50);

            mapper.Parameter<CheckContAccountDTSOutput>()
               .Property(x => x.EX_NAME)
               .HasParameterName("EX_NAME")
               .HasParameterType(RfcFieldType.Char)
               .MaxLength(50);

            mapper.Parameter<CheckContAccountDTSOutput>()
               .Property(x => x.EX_REG)
               .HasParameterName("EX_REG")
               .HasParameterType(RfcFieldType.Char)
               .MaxLength(50);
        }
    }
}
