using System;
using System.Data;
using System.Data.SqlClient;
using DevExpress.XtraGrid;
using WindowsFormsApp2.Helpers.DB;
using WindowsFormsApp2.Helpers.Messages;
using WindowsFormsApp2.Services;
using static WindowsFormsApp2.Helpers.FormHelpers;

namespace WindowsFormsApp2
{
    public partial class izahli_mehsul_gaytarma : DevExpress.XtraEditors.XtraForm
    {
        public izahli_mehsul_gaytarma()
        {
            InitializeComponent();
            GridPanelText(gridView1);
        }

        private void izahli_mehsul_gaytarma_Load(object sender, EventArgs e)
        {
            var date = DatetimeService.CurrentDateTime;

            dateEdit3.DateTime = date;
            dateEdit4.DateTime = date;

            dateEdit3.Properties.MaxDate = date;
            dateEdit4.Properties.MaxDate = date;
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            ExcelExport(gridControl1, "İzahlı məhsul qaytarma hesabatı");
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            getall(Convert.ToDateTime(dateEdit3.Text), Convert.ToDateTime(dateEdit4.Text).AddDays(1));
        }
        public void getall(DateTime start, DateTime end)
        {
            string queryString = "SELECT * FROM  dbo.IZAHLI_GAYTARMA_HESABAT( @pricepoint,@pricepoint1) order by 1 ASC";
            try
            {
                using (SqlConnection con = new SqlConnection(DbHelpers.CurrentConnectionString))
                using (SqlCommand cmd = new SqlCommand(queryString,con))
                {
                    cmd.Parameters.AddWithValue("@pricepoint", start);
                    cmd.Parameters.AddWithValue("@pricepoint1", end);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    using (DataTable dt = new DataTable())
                    {
                        da.Fill(dt);
                        gridControl1.DataSource = dt;
                        gridView1.BestFitColumns();

                        string saleQuantity = "SaleQuantity";
                        string totalAmount = "TotalAmount";
                        string dicountAmount = "DiscountAmount";
                        string refundQuantity = "RefundQuantity";
                        string refundAmount = "RefundedAmount";

                        gridView1.Columns[saleQuantity].Summary.Clear();
                        gridView1.Columns[totalAmount].Summary.Clear();
                        gridView1.Columns[dicountAmount].Summary.Clear();
                        gridView1.Columns[refundQuantity].Summary.Clear();
                        gridView1.Columns[refundAmount].Summary.Clear();

                        GridColumnSummaryItem saleQuantityColumn = new GridColumnSummaryItem
                        {
                            FieldName = saleQuantity,
                            SummaryType = DevExpress.Data.SummaryItemType.Sum,
                            DisplayFormat = "{0:N2}"
                        };

                        GridColumnSummaryItem totalColumn = new GridColumnSummaryItem
                        {
                            FieldName = totalAmount,
                            SummaryType = DevExpress.Data.SummaryItemType.Sum,
                            DisplayFormat = "{0:N2}"
                        };

                        GridColumnSummaryItem dicountColumn = new GridColumnSummaryItem
                        {
                            FieldName = dicountAmount,
                            SummaryType = DevExpress.Data.SummaryItemType.Sum,
                            DisplayFormat = "{0:N2}"
                        };

                        GridColumnSummaryItem refundQuantityColumn = new GridColumnSummaryItem
                        {
                            FieldName = refundQuantity,
                            SummaryType = DevExpress.Data.SummaryItemType.Sum,
                            DisplayFormat = "{0:N2}"
                        };
                        
                        GridColumnSummaryItem refundAmountColumn = new GridColumnSummaryItem
                        {
                            FieldName = refundAmount,
                            SummaryType = DevExpress.Data.SummaryItemType.Sum,
                            DisplayFormat = "{0:N2}"
                        };

                        gridView1.Columns[saleQuantity].Summary.Add(saleQuantityColumn);
                        gridView1.Columns[totalAmount].Summary.Add(totalColumn);
                        gridView1.Columns[dicountAmount].Summary.Add(dicountColumn);
                        gridView1.Columns[refundQuantity].Summary.Add(refundQuantityColumn);
                        gridView1.Columns[refundAmount].Summary.Add(refundAmountColumn);
                    }
                }
            }
            catch (Exception e)
            {
                ReadyMessages.ERROR_DEFAULT_MESSAGE(e.Message);
            }
        }

        private void dateEdit3_EditValueChanged(object sender, EventArgs e)
        {
            dateEdit4.Properties.MinDate = dateEdit3;
        }
    }
}