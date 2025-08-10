using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class RegisterComplaintInput
    {
        public string ACCOUNT_NUMBER { get; set; }
        public string CONTRACT { get; set; }
        public string CAT_ID { get; set; }
    }
    public class RegisterComplaintOutput
    {
        public string TICKET_NUMBER { get; set; }
        public BAPIRET2 RETURN { get; set; }
    }
    public class RegisterComplaintMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<RegisterComplaintInput>()
                .Property(x => x.ACCOUNT_NUMBER)
                .HasParameterName("ACCOUNT_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);


            mapper.Parameter<RegisterComplaintInput>()
                .Property(x => x.CONTRACT)
                .HasParameterName("CONTRACT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<RegisterComplaintInput>()
                .Property(x => x.CAT_ID)
                .HasParameterName("CAT_ID")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);

            mapper.Parameter<RegisterComplaintOutput>()
                .Property(x => x.TICKET_NUMBER)
                .HasParameterName("TICKET_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<RegisterComplaintOutput>()
                .Property(x => x.RETURN)
                .HasParameterName("RETURN")
                .HasParameterType(RfcFieldType.Structure);

            mapper = BAPIRET2Mapper.ParameterMapping(mapper);
        }
    }
}
