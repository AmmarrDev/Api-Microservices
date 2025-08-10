using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class GetMobileNoOutput
    {
        public string MOBILENUMBER { get; set; }
        public string TEL_NUMBER { get; set; }
        public string EXCEPTION { get; set; }
    }
    public class GetMobileNoInput
    {
        public string CONTRACT_ACCOUNT { get; set; }
    }
    public class GetMobileNoMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<GetMobileNoInput>()
                .Property(x => x.CONTRACT_ACCOUNT)
                .HasParameterName("CONTRACT_ACCOUNT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);

            mapper.Parameter<GetMobileNoOutput>()
                .Property(x => x.MOBILENUMBER)
                .HasParameterName("MOBILENUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(20);

            mapper.Parameter<GetMobileNoOutput>()
                .Property(x => x.TEL_NUMBER)
                .HasParameterName("TEL_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(20);

            mapper.Parameter<GetMobileNoOutput>()
                .Property(x => x.EXCEPTION)
                .HasParameterName("EXCEPTION")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(40);
        }
    }
}
