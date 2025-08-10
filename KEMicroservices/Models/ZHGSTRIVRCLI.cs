using NwRfcNet.TypeMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class ZHGSTRIVRCLI
    {
        public string MANDT { get; set; }
        public string PRTN { get; set; }
        public string BLCD { get; set; }
        public string BPNO { get; set; }
        public string CANO { get; set; }
        public string BLMN { get; set; }
        public string CNAM { get; set; }
        public DateTime? BLDT { get; set; }
        public string IBCD { get; set; }
        public string DDAT { get; set; }
        public string IDAT { get; set; }
        public string NAMT { get; set; }
        public DateTime? VALUT { get; set; }
        public string TEL_NUMBER { get; set; }
        public string MOB_NUMBER { get; set; }
    }
    public class ZHGSTRIVRCLIMapper
    {
        public static RfcMapper ParameterMapping(RfcMapper mapper)
        {
            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.MANDT)
                .HasParameterName("MANDT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(3);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.PRTN)
                .HasParameterName("PRTN")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(8);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.BLCD)
                .HasParameterName("BLCD")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(6);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.BPNO)
                .HasParameterName("BPNO")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(10);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.CANO)
                .HasParameterName("CANO")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(12);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.BLMN)
                .HasParameterName("BLMN")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(6);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.CNAM)
                .HasParameterName("CNAM")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(60);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.BLDT)
                .HasParameterName("BLDT")
                .HasParameterType(RfcFieldType.Date)
                .MaxLength(8);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.IBCD)
                .HasParameterName("IBCD")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(3);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.DDAT)
                .HasParameterName("DDAT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(9);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.IDAT)
                .HasParameterName("IDAT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(9);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.NAMT)
                .HasParameterName("NAMT")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(15);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.VALUT)
                .HasParameterName("VALUT")
                .HasParameterType(RfcFieldType.Date)
                .MaxLength(8);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.TEL_NUMBER)
                .HasParameterName("TEL_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(30);

            mapper.Parameter<ZHGSTRIVRCLI>()
                .Property(x => x.MOB_NUMBER)
                .HasParameterName("MOB_NUMBER")
                .HasParameterType(RfcFieldType.Char)
                .MaxLength(30);

            return mapper;
        }
    }
}
