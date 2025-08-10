using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class GetFeederData
    {
        public Details d { get; set; }
    }

 
    public class Details
    {
        public string Message { get; set; }
        public string Status { get; set; }
        public string dtsID { get; set; }
        public string dtsName { get; set; }
        public string brkID { get; set; }
        public string region { get; set; }
        public string grid { get; set; }
        public string ibc { get; set; }
        public string lossCategory { get; set; }
        public string faultSource { get; set; }
        public string outageType { get; set; }
        public string remarks { get; set; }
        public string feederID { get; set; }
        public string feederName { get; set; }
        public string theftRatio { get; set; }
        public string bfDate { get; set; }
        public string bfTime { get; set; }
        public string feederStatus { get; set; }
        public string areaStatus { get; set; }
        public string faultReportDate { get; set; }
        public string faultReportTime { get; set; }
        public string consCount { get; set; }
        public string groupID { get; set; }
        public string Shift1_from { get; set; }
        public string Shift1_to { get; set; }
        public string Shift2_from { get; set; }
        public string Shift2_to { get; set; }
        public string Shift3_from { get; set; }
        public string Shift3_to { get; set; }
        public string Shift4_from { get; set; }
        public string Shift4_to { get; set; }
        public string Shift5_from { get; set; }
        public string Shift5_to { get; set; }
        public string RemarksLL { get; set; }
        public string TICKET_NO { get; set; }
    }
}
