using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class CheckConsumerCategoryOtput
    {
        public string FLAG { get; set; }
    }

    public class CheckConsumerCategoryInput
    {
        public string ACCOUNT_NUMBER { get; set; }
    }

    public class CheckConsumerCategoryMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;

            mapper.Parameter<CheckConsumerCategoryInput>()
                .Property(x => x.ACCOUNT_NUMBER)
                .HasParameterName("ACCOUNT_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);


            mapper.Parameter<CheckConsumerCategoryOtput>()
                .Property(x => x.FLAG)
                .HasParameterName("FLAG")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(1);
        }
    }
}
