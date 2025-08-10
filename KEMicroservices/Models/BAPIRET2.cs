using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class BAPIRET2
    {
        public string TYPE { get; set; }
        public string ID { get; set; }
        public long NUMBER { get; set; }
        public string MESSAGE { get; set; }
        public string LOG_NO { get; set; }
        public long LOG_MSG_NO { get; set; }
        public string MESSAGE_V1 { get; set; }
        public string MESSAGE_V2 { get; set; }
        public string MESSAGE_V3 { get; set; }
        public string MESSAGE_V4 { get; set; }
        public string PARAMETER { get; set; }
        public long ROW { get; set; }
        public string FIELD { get; set; }
        public string SYSTEM { get; set; }
    }

    public class BAPIRET2Mapper
    {
        public static RfcMapper ParameterMapping(RfcMapper mapper)
        {
            mapper.Parameter<BAPIRET2>()
                .Property(x => x.TYPE)
                .HasParameterName("TYPE")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(1);

            mapper.Parameter<BAPIRET2>()
                .Property(x => x.ID)
                .HasParameterName("ID")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(20);

            mapper.Parameter<BAPIRET2>()
                .Property(x => x.NUMBER)
                .HasParameterName("NUMBER")
                .HasParameterType(RfcFieldType.Int)
                .MaxLength(3);

            mapper.Parameter<BAPIRET2>()
                .Property(x => x.MESSAGE)
                .HasParameterName("MESSAGE")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(220);

            mapper.Parameter<BAPIRET2>()
                .Property(x => x.LOG_NO)
                .HasParameterName("LOG_NO")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(20);

            mapper.Parameter<BAPIRET2>()
                .Property(x => x.LOG_MSG_NO)
                .HasParameterName("LOG_MSG_NO")
                .HasParameterType(RfcFieldType.Int)
                .MaxLength(6);

            mapper.Parameter<BAPIRET2>()
                .Property(x => x.MESSAGE_V1)
                .HasParameterName("MESSAGE_V1")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(50);

            mapper.Parameter<BAPIRET2>()
                .Property(x => x.MESSAGE_V2)
                .HasParameterName("MESSAGE_V2")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(50);

            mapper.Parameter<BAPIRET2>()
                .Property(x => x.MESSAGE_V3)
                .HasParameterName("MESSAGE_V3")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(50);

            mapper.Parameter<BAPIRET2>()
                .Property(x => x.MESSAGE_V4)
                .HasParameterName("MESSAGE_V4")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(50);

            mapper.Parameter<BAPIRET2>()
                .Property(x => x.PARAMETER)
                .HasParameterName("PARAMETER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(32);

            mapper.Parameter<BAPIRET2>()
                .Property(x => x.ROW)
                .HasParameterName("ROW")
                .HasParameterType(RfcFieldType.Int)
                .MaxLength(10);

            mapper.Parameter<BAPIRET2>()
                .Property(x => x.FIELD)
                .HasParameterName("FIELD")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(30);

            mapper.Parameter<BAPIRET2>()
                .Property(x => x.SYSTEM)
                .HasParameterName("SYSTEM")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            return mapper;
        }
    }
}
