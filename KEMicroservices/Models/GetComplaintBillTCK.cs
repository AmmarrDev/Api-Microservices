using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
  
        public class GetComplaintBillTCKOutput
        {
            public string STATUS { get; set; }
            public int LV_COUNT { get; set; }
            public string MESSAGE { get; set; }
            public GetResultTable[] TICKETS { get; set; }
    }

        public class GetComplaintBillTCKInput
        {
            public string CA { get; set; }
        }
        public class GetResultTable
        {
            public string TICKET_NO { get; set; }
            //public string STAT { get; set; }
           // public string STATUS { get; set; }

        }

    public class GetComplaintBIllTCKMapper

        {
            public static void ParameterMapping()
            {
                var mapper = RfcMapper.DefaultMapper;

                mapper.Parameter<GetComplaintBillTCKInput>()
                    .Property(x => x.CA)
                    .HasParameterName("CA")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(13);


                mapper.Parameter<GetComplaintBillTCKOutput>()
                    .Property(x => x.STATUS)
                    .HasParameterName("STATUS")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(1);

                mapper.Parameter<GetComplaintBillTCKOutput>()
                    .Property(x => x.LV_COUNT)
                    .HasParameterName("LV_COUNT")
                    .HasParameterType(RfcFieldType.Int);


                mapper.Parameter<GetComplaintBillTCKOutput>()
                        .Property(x => x.MESSAGE)
                        .HasParameterName("MESSAGE")
                        .HasParameterType(RfcFieldType.Char)
                        .MaxLength(100);

                mapper.Parameter<GetComplaintBillTCKOutput>()
                    .Property(x => x.TICKETS)
                    .HasParameterName("TICKETS")
                    .HasParameterType(RfcFieldType.Table);

                mapper.Parameter<GetResultTable>()
                     .Property(x => x.TICKET_NO)
                     .HasParameterName("TICKET_NO")
                     .HasParameterType(RfcFieldType.Char)
                     .MaxLength(10);

                /*mapper.Parameter<GetResultTable>()
                    .Property(x => x.STAT)
                    .HasParameterName("STAT")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(5);*/

                /*mapper.Parameter<GetResultTable>()
                    .Property(x => x.STATUS)
                    .HasParameterName("STATUS")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(30);*/
            }
        }
    }

