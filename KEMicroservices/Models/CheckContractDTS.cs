using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class CheckContractDTSOutput
    {
        public string FLAG { get; set; }
        public string CONSUMER_NUMBER { get; set; }
        public string DTS_ID { get; set; }
        public string FEEDER_ID { get; set; }
        public string FEEDER_NAME { get; set; }
        public BAPIRET2 RETURN { get; set; }
    }
    public class CheckContractDTSInput
    {
        public string CONTRACT { get; set; }
    }

    public class CheckContractDTSMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<CheckContractDTSInput>()
                .Property(x => x.CONTRACT)
                .HasParameterName("CONTRACT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);

            mapper.Parameter<CheckContractDTSOutput>()
                .Property(x => x.FLAG)
                .HasParameterName("FLAG")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(1);

            mapper.Parameter<CheckContractDTSOutput>()
                .Property(x => x.RETURN)
                .HasParameterName("RETURN")
                .HasParameterType(RfcFieldType.Structure);

            mapper = BAPIRET2Mapper.ParameterMapping(mapper);

            mapper.Parameter<CheckContractDTSOutput>()
                .Property(x => x.CONSUMER_NUMBER)
                .HasParameterName("CONSUMER_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(20);

            mapper.Parameter<CheckContractDTSOutput>()
                .Property(x => x.DTS_ID)
                .HasParameterName("DTS_ID")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);

            mapper.Parameter<CheckContractDTSOutput>()
               .Property(x => x.FEEDER_ID)
               .HasParameterName("FEEDER_ID")
               .HasParameterType(RfcFieldType.Char)
               .MaxLength(40);

            mapper.Parameter<CheckContractDTSOutput>()
               .Property(x => x.FEEDER_NAME)
               .HasParameterName("FEEDER_NAME")
               .HasParameterType(RfcFieldType.Char)
               .MaxLength(40);
        }
    }
}
