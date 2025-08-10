using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class GetConsumerDetailInput
    {
        public string ACCOUNT_NUMBER { get; set; }
    }
    public class GetConsumerDetailOuput
    {
        public string CONSUMER_NAME { get; set; }
        public string CONSUMER_ADDRESS { get; set; }
        public BAPIRET2 RETURN { get; set; }
    }

    public class GetConsumerDetailMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;
            
            mapper.Parameter<GetConsumerDetailInput>()
                    .Property(x => x.ACCOUNT_NUMBER)
                    .HasParameterName("ACCOUNT_NUMBER")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(12);

            mapper.Parameter<GetConsumerDetailOuput>()
                    .Property(x => x.CONSUMER_NAME)
                    .HasParameterName("CONSUMER_NAME")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(80);

            mapper.Parameter<GetConsumerDetailOuput>()
                    .Property(x => x.CONSUMER_ADDRESS)
                    .HasParameterName("CONSUMER_ADDRESS")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(120);

            mapper.Parameter<GetConsumerDetailOuput>()
                .Property(x => x.RETURN)
                .HasParameterName("RETURN")
                .HasParameterType(RfcFieldType.Structure);

            mapper = BAPIRET2Mapper.ParameterMapping(mapper);
        }
    }
}
