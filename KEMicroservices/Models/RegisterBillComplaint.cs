using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class RegisterBillComplaintInput
    {
        public string ACCOUNT_NUMBER { get; set; }
        public string CODE_GROUP { get; set; }
        public string CODE { get; set; }
        public string CONTRACT { get; set; }
        public string CATALOG_TYPE { get; set; }
    }
    public class RegisterBillComplaintOutput
    {
        public string TICKET_NUMBER { get; set; }
        public BAPIRET2 RETURN { get; set; }
    }
    public class RegisterBillComplaintMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<RegisterBillComplaintInput>()
                .Property(x => x.ACCOUNT_NUMBER)
                .HasParameterName("ACCOUNT_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);

            mapper.Parameter<RegisterBillComplaintInput>()
                .Property(x => x.CODE_GROUP)
                .HasParameterName("CODE_GROUP")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(8);

            mapper.Parameter<RegisterBillComplaintInput>()
                .Property(x => x.CODE)
                .HasParameterName("CODE")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(4);

            mapper.Parameter<RegisterBillComplaintInput>()
                .Property(x => x.CONTRACT)
                .HasParameterName("CONTRACT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);

            mapper.Parameter<RegisterBillComplaintInput>()
                .Property(x => x.CATALOG_TYPE)
                .HasParameterName("CATALOG_TYPE")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(2);

            mapper.Parameter<RegisterBillComplaintOutput>()
                .Property(x => x.TICKET_NUMBER)
                .HasParameterName("TICKET_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);


            mapper.Parameter<RegisterBillComplaintOutput>()
                .Property(x => x.RETURN)
                .HasParameterName("RETURN")
                .HasParameterType(RfcFieldType.Structure);

            mapper = BAPIRET2Mapper.ParameterMapping(mapper);
        }
    }
}
