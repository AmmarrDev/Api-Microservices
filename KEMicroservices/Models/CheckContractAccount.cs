using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class CheckContractAccountOutput
    {
        public string FLAG { get; set; }
        public string CONSUMER_NUMBER { get; set; }
        public BAPIRET2 RETURN { get; set; }
    }
    public class CheckContractAccountInput
    {
        public string ACCOUNT_NUMBER { get; set; }
    }
    public class CheckContractAccountMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<CheckContractAccountInput>()
                .Property(x => x.ACCOUNT_NUMBER)
                .HasParameterName("ACCOUNT_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);


            mapper.Parameter<CheckContractAccountOutput>()
                .Property(x => x.FLAG)
                .HasParameterName("FLAG")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(1);

            mapper.Parameter<CheckContractAccountOutput>()
                .Property(x => x.RETURN)
                .HasParameterName("RETURN")
                .HasParameterType(RfcFieldType.Structure);

            mapper = BAPIRET2Mapper.ParameterMapping(mapper);

            mapper.Parameter<CheckContractAccountOutput>()
                .Property(x => x.CONSUMER_NUMBER)
                .HasParameterName("CONSUMER_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(20);
        }
    }
}
