using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class GetOutStandingAmountOutput
    {
        public decimal TOTAL_OST_AMNT { get; set; }
        public string MESSAGE { get; set; }
    }
    public class GetOutStandingAmountInput
    {
        public string CA { get; set; }
        public string CONTRACT { get; set; }
    }
    public class GetOutStandingAmountMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<GetOutStandingAmountInput>()
                    .Property(x => x.CA)
                    .HasParameterName("CA")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(12);

            mapper.Parameter<GetOutStandingAmountInput>()
                    .Property(x => x.CONTRACT)
                    .HasParameterName("CONTRACT")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(8);

            mapper.Parameter<GetOutStandingAmountOutput>()
                .Property(x => x.TOTAL_OST_AMNT)
                .HasParameterName("TOTAL_OST_AMNT")
                .HasParameterType(RfcFieldType.Bcd)
                .MaxLength(13);

            mapper.Parameter<GetOutStandingAmountOutput>()
                .Property(x => x.MESSAGE)
                .HasParameterName("MESSAGE")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(50);
        }
    }
}
