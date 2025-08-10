using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class GetComplaintStatusNewOutput
    {
        public string STATUS { get; set; }
        public string STATUS_DESCRIPTION { get; set; }
        public BAPIRET2 RETURN { get; set; }
    }

    public class GetComplaintStatusNewInput
    {
        public string COMPLAINT_NUMBER { get; set; }
    }
    public class GetComplaintStatusNewMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<GetComplaintStatusNewInput>()
                .Property(x => x.COMPLAINT_NUMBER)
                .HasParameterName("COMPLAINT_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);


            mapper.Parameter<GetComplaintStatusNewOutput>()
                .Property(x => x.STATUS)
                .HasParameterName("STATUS")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(5);

            mapper.Parameter<GetComplaintStatusNewOutput>()
                .Property(x => x.RETURN)
                .HasParameterName("RETURN")
                .HasParameterType(RfcFieldType.Structure);

            mapper = BAPIRET2Mapper.ParameterMapping(mapper);

            mapper.Parameter<GetComplaintStatusNewOutput>()
                .Property(x => x.STATUS_DESCRIPTION)
                .HasParameterName("STATUS_DESCRIPTION")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(30);
        }
    }
}
