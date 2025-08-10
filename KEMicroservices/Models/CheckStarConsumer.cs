using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class CheckStarConsumerOutput
    {
        public string FLAG { get; set; }
    }
    public class CheckStarConsumerInput
    {
        public string ACCOUNT_NUMBER { get; set; }
        public string BP { get; set; }
    }

    public class CheckStarConsumerMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<CheckStarConsumerInput>()
                .Property(x => x.ACCOUNT_NUMBER)
                .HasParameterName("ACCOUNT_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);

            mapper.Parameter<CheckStarConsumerInput>()
                .Property(x => x.BP)
                .HasParameterName("BP")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);

            mapper.Parameter<CheckStarConsumerOutput>()
                .Property(x => x.FLAG)
                .HasParameterName("FLAG")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(1);
        }
    }
}
