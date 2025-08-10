using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class GetComplaintStatusOutput
    {
        public string STATUS { get; set; }
        public BAPIRET2 RETURN { get; set; }
    }

    public class GetComplaintStatusInput
    {
        public string COMPLAINT_NUMBER { get; set; }
    }
    public class GetComplaintStatusMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<GetComplaintStatusInput>()
                .Property(x => x.COMPLAINT_NUMBER)
                .HasParameterName("COMPLAINT_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);


            mapper.Parameter<GetComplaintStatusOutput>()
                .Property(x => x.STATUS)
                .HasParameterName("STATUS")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(5);

            mapper.Parameter<GetComplaintStatusOutput>()
                .Property(x => x.RETURN)
                .HasParameterName("RETURN")
                .HasParameterType(RfcFieldType.Structure);

            mapper = BAPIRET2Mapper.ParameterMapping(mapper);
        }
    }
}
