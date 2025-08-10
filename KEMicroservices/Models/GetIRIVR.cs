using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class GetIRIVRInput
    {
        public string CONTRACT_ACCOUNT { get; set; }
        public string CODE { get; set; }
    }
    public class GetIRIVROutput
    {
        public string TICKET_NUMBER { get; set; }
        public BAPIRET2 RETURN { get; set; }
    }
    public static class GetIRIVRMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<GetIRIVRInput>()
                .Property(x => x.CONTRACT_ACCOUNT)
                .HasParameterName("CONTRACT_ACCOUNT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);

            mapper.Parameter<GetIRIVRInput>()
                .Property(x => x.CODE)
                .HasParameterName("CODE")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(4);


            mapper.Parameter<GetIRIVROutput>()
                .Property(x => x.TICKET_NUMBER)
                .HasParameterName("TICKET_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<GetIRIVROutput>()
                .Property(x => x.RETURN)
                .HasParameterName("RETURN")
                .HasParameterType(RfcFieldType.Structure);

            mapper = BAPIRET2Mapper.ParameterMapping(mapper);
        }
    }
}
