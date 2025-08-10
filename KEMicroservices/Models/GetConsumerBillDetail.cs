using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class GetConsumerBillDetailInput
    {
        public string ACCOUNT_NUMBER { get; set; }
        public DateTime? DATE { get; set; }
    }
    public class GetConsumerBillDetailOuput
    {
        public ConsumerBillDetail[] ConsumerBillDetailTable { get; set; }
    }
    public class ConsumerBillDetail
    {
        public string CONTRACT { get; set; }
        public DateTime? DUE_DATE { get; set; }
        public string UNITS_CHARGED { get; set; }
        public string ARREARS { get; set; }
        public string AMOUNT_BEFORE_DUE_DATE { get; set; }
        public string AMOUNT_AFTER_DUE_DATE { get; set; }
    }

    public class GetConsumerBillDetailMapper
    {
        public static void ParameterMapping()
        {
            var mapper = RfcMapper.DefaultMapper;
            
            mapper.Parameter<GetConsumerBillDetailInput>()
                    .Property(x => x.ACCOUNT_NUMBER)
                    .HasParameterName("ACCOUNT_NUMBER")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(12);

            mapper.Parameter<GetConsumerBillDetailInput>()
                    .Property(x => x.DATE)
                    .HasParameterName("DATE")
                    .HasParameterType(RfcFieldType.Date)
                    .MaxLength(8);

            mapper.Parameter<GetConsumerBillDetailOuput>()
                    .Property(x => x.ConsumerBillDetailTable)
                    .HasParameterName("ITAB_BILL")
                    .HasParameterType(RfcFieldType.Table);

            mapper.Parameter<ConsumerBillDetail>()
                    .Property(x => x.CONTRACT)
                    .HasParameterName("CONTRACT")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(10);

            mapper.Parameter<ConsumerBillDetail>()
                    .Property(x => x.DUE_DATE)
                    .HasParameterName("DUE_DATE")
                    .HasParameterType(RfcFieldType.Date)
                    .MaxLength(8);

            mapper.Parameter<ConsumerBillDetail>()
                    .Property(x => x.UNITS_CHARGED)
                    .HasParameterName("UNITS_CHARGED")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(16);

            mapper.Parameter<ConsumerBillDetail>()
                    .Property(x => x.ARREARS)
                    .HasParameterName("ARREARS")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(15);

            mapper.Parameter<ConsumerBillDetail>()
                    .Property(x => x.AMOUNT_BEFORE_DUE_DATE)
                    .HasParameterName("AMOUNT_BEFORE_DUE_DATE")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(15);

            mapper.Parameter<ConsumerBillDetail>()
                    .Property(x => x.AMOUNT_AFTER_DUE_DATE)
                    .HasParameterName("AMOUNT_AFTER_DUE_DATE")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(15);

        }
    }
}
