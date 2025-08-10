using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class StarConsumerCInput
    {
        public DateTime? SYSDATE { get; set; }
    }
    public class StarConsumerCOutput
    {
        public ZHGSTRIVRCLI[] ZHG_STR_IVR_CLI { get; set; }
        public ZHGSTRIVRCLI[] ZHG_STR_IVR_CLI5 { get; set; }
        public ZHGSTRIVRCLI[] ZHG_STR_IVR_CLI10 { get; set; }
    }

    public static class StarConsumerCMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<StarConsumerCInput>()
                .Property(x => x.SYSDATE)
                .HasParameterName("SYSDATE")
                .HasParameterType(RfcFieldType.Date)
                .MaxLength(12);

            mapper.Parameter<StarConsumerCOutput>()
                .Property(x => x.ZHG_STR_IVR_CLI)
                .HasParameterName("ZHG_STR_IVR_CLI")
                .HasParameterType(RfcFieldType.Table);

            mapper = ZHGSTRIVRCLIMapper.ParameterMapping(mapper);

            mapper.Parameter<StarConsumerCOutput>()
                .Property(x => x.ZHG_STR_IVR_CLI5)
                .HasParameterName("ZHG_STR_IVR_CLI5")
                .HasParameterType(RfcFieldType.Table);

            mapper = ZHGSTRIVRCLIMapper.ParameterMapping(mapper);

            mapper.Parameter<StarConsumerCOutput>()
                .Property(x => x.ZHG_STR_IVR_CLI10)
                .HasParameterName("ZHG_STR_IVR_CLI10")
                .HasParameterType(RfcFieldType.Table);

            mapper = ZHGSTRIVRCLIMapper.ParameterMapping(mapper);
        }
    }
}
