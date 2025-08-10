using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class GetCAFromCLIInput
    {
        public string CLI { get; set; }
    }
    public class GetCAFromCLIOutput
    {
        public string CONTRACT_ACCOUNT { get; set; }
        public string BUSINESS_PARTNER { get; set; }
    }

    public static class GetCAFromCLIMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<GetCAFromCLIInput>()
                .Property(x => x.CLI)
                .HasParameterName("CLI")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(30);


            mapper.Parameter<GetCAFromCLIOutput>()
                .Property(x => x.CONTRACT_ACCOUNT)
                .HasParameterName("CONTRACT_ACCOUNT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);

            mapper.Parameter<GetCAFromCLIOutput>()
                .Property(x => x.BUSINESS_PARTNER)
                .HasParameterName("BUSINESS_PARTNER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);
        }
    }
}
