using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
  
        public class GetComplaintCountOutput
        {
            public string STATUS { get; set; }
            public string TAT { get; set; }
            public int OPEN_TICKET_COUNT { get; set; }
            public GetTicketsTable[] TICKETS { get; set; }
        }

        public class GetComplaintCountInput
        {
            public string CA { get; set; }
        }

        public class GetTicketsTable {

        public string TICKET_NO { get; set; }
        public string STAT { get; set; }
        public string STATUS { get; set; }

        }

        public class GetComplaintCountMapper

        {
            public static void ParameterMapping()
            {
                var mapper = RfcMapper.DefaultMapper;

                mapper.Parameter<GetComplaintCountInput>()
                    .Property(x => x.CA)
                    .HasParameterName("CA")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(13);


                mapper.Parameter<GetComplaintCountOutput>()
                    .Property(x => x.STATUS)
                    .HasParameterName("STATUS")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(1);

                mapper.Parameter<GetComplaintCountOutput>()
                    .Property(x => x.TICKETS)
                    .HasParameterName("TICKETS")
                    .HasParameterType(RfcFieldType.Table);

                mapper.Parameter<GetComplaintCountOutput>()
                    .Property(x => x.TAT)
                    .HasParameterName("TAT")
                    .HasParameterType(RfcFieldType.Char)
                    .MaxLength(5);

                mapper.Parameter<GetTicketsTable>()
                 .Property(x => x.TICKET_NO)
                 .HasParameterName("TICKET_NO")
                 .HasParameterType(RfcFieldType.Char)
                 .MaxLength(10);

                mapper.Parameter<GetTicketsTable>()
                .Property(x => x.STAT)
                .HasParameterName("STAT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(5);

                mapper.Parameter<GetTicketsTable>()
                .Property(x => x.STATUS)
                .HasParameterName("STATUS")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(30);
            }
        }
    }

