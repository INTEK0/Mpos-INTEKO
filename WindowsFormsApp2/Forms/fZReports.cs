using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WindowsFormsApp2.Helpers;
using WindowsFormsApp2.Helpers.CacheData;
using WindowsFormsApp2.Helpers.DB;
using WindowsFormsApp2.NKA;
using WindowsFormsApp2.Services;
using static WindowsFormsApp2.Helpers.Enums;

namespace WindowsFormsApp2.Forms
{
    public partial class fZReports : DevExpress.XtraEditors.XtraForm
    {
        public fZReports()
        {
            InitializeComponent();
        }

        private void fZReports_Load(object sender, EventArgs e)
        {
            var date = DatetimeService.CurrentDateTime;

            dateEdit1.DateTime = date;
            dateEdit2.DateTime = date;

            dateEdit1.Properties.MaxDate = date;
            dateEdit2.Properties.MaxDate = date;
        }

        private void dateEdit1_EditValueChanged(object sender, EventArgs e)
        {
            dateEdit2.Properties.MinDate = dateEdit1.DateTime;
        }

        private void GetData(DateTime d1, DateTime d2)
        {
            string query = @"
        SELECT *
        FROM VW_CLOSE_SHIFT_REPORTS
        WHERE CloseShiftDate >= @date1
        AND CloseShiftDate < @date2";

            List<Dtos.CloseShiftReportDto.View_CloseShiftReport> data = new List<Dtos.CloseShiftReportDto.View_CloseShiftReport>();

            using (SqlConnection connection = new SqlConnection(DbHelpers.CurrentConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@date1", SqlDbType.DateTime).Value = d1.Date;
                command.Parameters.Add("@date2", SqlDbType.DateTime).Value = d2.Date.AddDays(1);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new Dtos.CloseShiftReportDto.View_CloseShiftReport
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Uuid = reader["Uuid"]?.ToString(),
                            OpenShiftDate = Convert.ToDateTime(reader["OpenShiftDate"]),
                            CloseShiftDate = Convert.ToDateTime(reader["CloseShiftDate"]),
                            FiscalID = reader["FiscalID"]?.ToString(),
                            GetByName = reader["GetByName"]?.ToString()
                        });
                    }
                }
            }
            gridControl1.DataSource = data;
            gridView1.BestFitColumns();
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            GetData(dateEdit1.DateTime, dateEdit2.DateTime);
        }

        private void bPrint_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            string url = UserCacheService.Terminal.Ip;
            string model = UserCacheService.Terminal.Model;

            var selectData = gridView1.GetFocusedRow() as Dtos.CloseShiftReportDto.View_CloseShiftReport;

            if (selectData != null)
            {
                switch (model)
                {
                    case "1":
                        Sunmi.PrintCheque(url, selectData.FiscalID);
                        break; /*SUNMI*/

                    case "2":

                        break; /*AZSMART*/

                    case "3":
                        Omnitech.ReceiptCopy(url, null, selectData.FiscalID);
                        break; /*OMNITECH*/

                    case "4":
                        FormHelpers.Alert("Xprinter üçün istifadəyə uyğun deyil", MessageType.Warning);
                        break; /*XPRINTER*/

                    case "5":

                        break; /*DATAPAY*/

                    case "6":

                        break; /*NBA*/

                    case "7":

                        break; /*EKASSAM*/
                }

            }
        }


    }
}