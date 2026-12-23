using System;
using DbAccess.Entities.Base;

namespace DbAccess.Entities
{
    public class CloseShiftReport : BaseEntity
    {
        public string Uuid { get; set; }
        public DateTime OpenShiftDate { get; set; }
        public DateTime CloseShiftDate { get; set; }
        public string FiscalID { get; set; }
    }
}
