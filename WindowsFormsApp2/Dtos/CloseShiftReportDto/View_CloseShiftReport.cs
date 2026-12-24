using System;

namespace WindowsFormsApp2.Dtos.CloseShiftReportDto
{
    public class View_CloseShiftReport
    {
        public int Id { get; set; }
        public string Uuid { get; set; }
        public DateTime OpenShiftDate { get; set; }
        public DateTime CloseShiftDate { get; set; }
        public string FiscalID { get; set; }
        public string GetByName { get; set; }
    }
}
