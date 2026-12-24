using System;
using WindowsFormsApp2.Entities.Base;

namespace WindowsFormsApp2.Entities
{
    public class CloseShiftReport : BaseEntity
    {
        public string Uuid { get; set; }
        public DateTime OpenShiftDate { get; set; }
        public DateTime CloseShiftDate { get; set; }
        public string FiscalID { get; set; }
    }
}
