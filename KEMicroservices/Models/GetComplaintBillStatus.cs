using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
  
        public class GetComplaintBillStatusOutput
        {
            public string STATUS { get; set; }
            public string BILL_STATUS  { get; set; }
            public string MESSAGE { get; set; }
        }

        public class GetComplaintBillStatusInput
        {
            public string TICKET_NO  { get; set; }
        }


        public class GetComplaintBIllStatusMapper

        {
            public static void ParameterMapping()
            {
                var mapper = RfcMapper.DefaultMapper;

                mapper.Parameter<GetComplaintBillStatusInput>()
                    .Property(x => x.TICKET_NO)
                    .HasParameterName("TICKET_NO")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(10);


                mapper.Parameter<GetComplaintBillStatusOutput>()
                    .Property(x => x.STATUS)
                    .HasParameterName("STATUS")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(1);

                mapper.Parameter<GetComplaintBillStatusOutput>()
                    .Property(x => x.BILL_STATUS)
                    .HasParameterName("BILL_STATUS")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(5);


            mapper.Parameter<GetComplaintBillStatusOutput>()
                    .Property(x => x.MESSAGE)
                    .HasParameterName("MESSAGE")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(100);



            }
        }
    }

