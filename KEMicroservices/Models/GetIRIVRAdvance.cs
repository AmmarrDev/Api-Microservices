using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class GetIRIVRAdvanceInput
    {
        public string CONTRACT { get; set; }
        public string CODE { get; set; }
    }
    public class GetIRIVRAdvanceOutput
    {
        public string TICKET_NUMBER { get; set; }
        public BAPIRET2 RETURN { get; set; }
    }
    public static class GetIRIVRAdvanceMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<GetIRIVRAdvanceInput>()
                .Property(x => x.CONTRACT)
                .HasParameterName("CONTRACT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<GetIRIVRAdvanceInput>()
                .Property(x => x.CODE)
                .HasParameterName("CODE")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(4);


            mapper.Parameter<GetIRIVRAdvanceOutput>()
                .Property(x => x.TICKET_NUMBER)
                .HasParameterName("TICKET_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<GetIRIVRAdvanceOutput>()
                .Property(x => x.RETURN)
                .HasParameterName("RETURN")
                .HasParameterType(RfcFieldType.Structure);

            mapper = BAPIRET2Mapper.ParameterMapping(mapper);
        }
    }
}
