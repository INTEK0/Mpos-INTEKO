using DevExpress.XtraGrid;
using Microsoft.Win32;
using System;
using System.Data;
using System.Data.SqlClient;
using WindowsFormsApp2.Helpers.DB;
using WindowsFormsApp2.Helpers.Messages;
using WindowsFormsApp2.Services;
using static WindowsFormsApp2.Helpers.FormHelpers;

namespace WindowsFormsApp2
{
    public partial class IZAHLI_MEHSUL_SATISI : DevExpress.XtraEditors.XtraForm
    {
        public IZAHLI_MEHSUL_SATISI()
        {
            InitializeComponent();
            GridPanelText(gridView1);
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            ExcelExport(gridControl1, "İzahlı məhsul satışı hesabatı");
        }

        private void IZAHLI_MEHSUL_SATISI_Load(object sender, EventArgs e)
        {
            ClinicModuleShow();

            DateTime dateTime = DatetimeService.CurrentDateTime;

            dateEdit3.DateTime = dateTime;
            dateEdit4.DateTime = dateTime;
            
            dateEdit3.Properties.MaxDate = dateTime;
            dateEdit4.Properties.MaxDate = dateTime;
            gridView1.OptionsView.ShowColumnHeaders = false;
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            getall(dateEdit3.DateTime, dateEdit4.DateTime.AddDays(1));
        }

        public void getall(DateTime D1_, DateTime D2_)
        {
            try
            {
                string queryString = "SELECT * FROM  dbo.fn_IZAHLI_SATIS_HESABAT(@pricepoint,@pricepoint1) order by 1 asc";

                using (SqlConnection connection = new SqlConnection(DbHelpers.CurrentConnectionString))
                using (SqlCommand command = new SqlCommand(queryString, connection))
                {
                    command.Parameters.AddWithValue("@pricepoint", D1_);
                    command.Parameters.AddWithValue("@pricepoint1", D2_);
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gridView1.OptionsView.ShowColumnHeaders = true;
                    gridControl1.DataSource = dt;
                    gridView1.BestFitColumns();


                    string totalAmount = "CƏM ÖDƏNİŞ";
                    string quantityAmount = "MİQDARI";
                    string dicountAmount = "ENDİRİM AZN";
                    string taxAmount = "VERGİ %";

                    gridView1.Columns[totalAmount].Summary.Clear();
                    gridView1.Columns[quantityAmount].Summary.Clear();
                    gridView1.Columns[dicountAmount].Summary.Clear();
                    gridView1.Columns[taxAmount].Summary.Clear();

                    GridColumnSummaryItem totalColumn = new GridColumnSummaryItem
                    {
                        FieldName = totalAmount,
                        SummaryType = DevExpress.Data.SummaryItemType.Sum,
                        DisplayFormat = "{0:N2}"
                    };

                    GridColumnSummaryItem quantityColumn = new GridColumnSummaryItem
                    {
                        FieldName = quantityAmount,
                        SummaryType = DevExpress.Data.SummaryItemType.Sum,
                        DisplayFormat = "{0:N2}"
                    };

                    GridColumnSummaryItem dicountColumn = new GridColumnSummaryItem
                    {
                        FieldName = dicountAmount,
                        SummaryType = DevExpress.Data.SummaryItemType.Sum,
                        DisplayFormat = "{0:N2}"
                    };

                    GridColumnSummaryItem taxColumn = new GridColumnSummaryItem
                    {
                        FieldName = taxAmount,
                        SummaryType = DevExpress.Data.SummaryItemType.Sum,
                        DisplayFormat = "{0:N2}"
                    };

                    gridView1.Columns[totalAmount].Summary.Add(totalColumn);
                    gridView1.Columns[quantityAmount].Summary.Add(quantityColumn);
                    gridView1.Columns[dicountAmount].Summary.Add(dicountColumn);
                    gridView1.Columns[taxAmount].Summary.Add(taxColumn);
                }
            }
            catch (Exception e)
            {
                ReadyMessages.ERROR_DEFAULT_MESSAGE(e.Message);
            }
        }

        private void ClinicModuleShow()
        {
            bool control = Convert.ToBoolean(Registry.CurrentUser.OpenSubKey("Mpos").GetValue("ClinicModule").ToString());
            if (control)
            {
                colCustomer.Visible = true;
                colDoctor.Visible = true;
            }
            else
            {
                colCustomer.Visible = false;
                colDoctor.Visible = false;
            }
        }

        private void dateEdit3_EditValueChanged(object sender, EventArgs e)
        {
            dateEdit4.Properties.MinDate = dateEdit3.DateTime;
        }
    }
}