using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class StarConsumerInput
    {
        public string I_MON { get; set; }
        public DateTime? SYSDATE { get; set; }
    }
    public class StarConsumerOutput
    {
        public ZHGSTRIVRCLI[] ZHG_STR_IVR_CLI { get; set; }
        public ZHGSTRIVRCLI[] ZHG_STR_IVR_CLI5 { get; set; }
        public ZHGSTRIVRCLI[] ZHG_STR_IVR_CLI10 { get; set; }
    }

    public static class StarConsumerMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<StarConsumerInput>()
                .Property(x => x.I_MON)
                .HasParameterName("I_MON")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(30);


            mapper.Parameter<StarConsumerInput>()
                .Property(x => x.SYSDATE)
                .HasParameterName("SYSDATE")
                .HasParameterType(RfcFieldType.Date)
                .MaxLength(12);

            mapper.Parameter<StarConsumerOutput>()
                .Property(x => x.ZHG_STR_IVR_CLI)
                .HasParameterName("ZHG_STR_IVR_CLI")
                .HasParameterType(RfcFieldType.Table);

            mapper = ZHGSTRIVRCLIMapper.ParameterMapping(mapper);

            mapper.Parameter<StarConsumerOutput>()
                .Property(x => x.ZHG_STR_IVR_CLI5)
                .HasParameterName("ZHG_STR_IVR_CLI5")
                .HasParameterType(RfcFieldType.Table);

            mapper = ZHGSTRIVRCLIMapper.ParameterMapping(mapper);

            mapper.Parameter<StarConsumerOutput>()
                .Property(x => x.ZHG_STR_IVR_CLI10)
                .HasParameterName("ZHG_STR_IVR_CLI10")
                .HasParameterType(RfcFieldType.Table);

            mapper = ZHGSTRIVRCLIMapper.ParameterMapping(mapper);
        }
    }
}
