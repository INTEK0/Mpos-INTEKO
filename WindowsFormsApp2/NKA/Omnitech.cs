using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraCharts.Native;
using DevExpress.XtraEditors;
using Newtonsoft.Json;
using RestSharp;
using WindowsFormsApp2.Helpers;
using WindowsFormsApp2.Helpers.CacheData;
using WindowsFormsApp2.Helpers.DB;
using WindowsFormsApp2.Helpers.Messages;
using WindowsFormsApp2.Services;
using static DTOs;
using static WindowsFormsApp2.Helpers.DB.DatabaseClasses;
using static WindowsFormsApp2.Helpers.Enums;

namespace WindowsFormsApp2.NKA
{
    public static class Omnitech
    {
        private static readonly bool MessageVisible = FormHelpers.SuccessMessageVisible();
        private static readonly string Username = "SuperApi";
        private static readonly string Pin = "123";
        public static OmnitechResponse RequestPOST(string ipAddress, string json)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                var client = new RestClient();
                var request = new RestRequest(ipAddress, Method.Post);
                request.AddHeader("Content-Type", "application/json;charset=utf-8");
                request.AddStringBody(json, DataFormat.Json);
                RestResponse response = client.Execute(request);
                //return response;
                if (response.ResponseStatus != ResponseStatus.Completed)
                {
                    ReadyMessages.ERROR_SERVER_CONNECTION_MESSAGE();
                    FormHelpers.Log($"Kassa ilə əlaqə zamanı xəta yarandı\n\n {response.ErrorMessage}");
                    return null;
                }
                else
                {
                    OmnitechResponse weatherForecast = System.Text.Json.JsonSerializer.Deserialize<OmnitechResponse>(response.Content);
                    weatherForecast.requestJson = json;
                    weatherForecast.responseJson = response.Content;
                    return weatherForecast;
                }
            }
            catch (Exception ex)
            {
                ReadyMessages.ERROR_DEFAULT_MESSAGE(ex.Message);
                return null;
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        public static string Login(string ipAddress)
        {
            var requestData = new RequestData
            {
                int_ref = null,
                checkData = new CheckData
                {
                    payment_change = null,
                    check_type = 40
                },
                name = Username,
                password = Pin
            };

            var root = new RootObject
            {
                requestData = requestData
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(root, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = RequestPOST(ipAddress, json);

            if (response != null)
            {
                if (response.message == "login success")
                {
                    return response.access_token;
                }

                ReadyMessages.ERROR_LOGIN_MESSAGE(response.message);
                FormHelpers.Log($"{ErrorMessages.ERROR_LOGIN} Xəta mesajı: {response.message}");
                return null;

            }
            else
            {
                return null;
            }
        }

        public static GetInfoResponse GetInfo(string ipAddress)
        {
            string token = Login(ipAddress);
            if (string.IsNullOrWhiteSpace(token))
                return null;

            var requestData = new GetInfoRequest
            {
                requestData = new GetInfoRequest.RequestData
                {
                    access_token = token,
                    checkData = new GetInfoRequest.CheckData
                    {
                        check_type = 41
                    }
                }
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(requestData, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            try
            {
                Cursor.Current = Cursors.WaitCursor;
                var client = new RestClient();
                var request = new RestRequest(ipAddress, Method.Post);
                request.AddHeader("Content-Type", "application/json;charset=utf-8");
                request.AddStringBody(json, DataFormat.Json);
                RestResponse response = client.Execute(request);
                if (response.ResponseStatus != ResponseStatus.Completed)
                {
                    ReadyMessages.ERROR_SERVER_CONNECTION_MESSAGE();
                    FormHelpers.Log($"Kassa ilə əlaqə zamanı xəta yarandı\n\n {response.ErrorMessage}");
                    return null;
                }
                else
                {
                    GetInfoResponse responseData = System.Text.Json.JsonSerializer.Deserialize<GetInfoResponse>(response.Content);
                    return responseData;
                }
            }
            catch (Exception ex)
            {
                ReadyMessages.ERROR_DEFAULT_MESSAGE(ex.Message);
                return null;
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        public static bool GetShiftStatus(string ipAddress, string accessToken)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = Login(ipAddress);
            }

            var requestData = new RequestData
            {
                access_token = accessToken,
                int_ref = null,
                checkData = new CheckData
                {
                    payment_change = null,
                    check_type = 14
                }
            };

            var root = new RootObject
            {
                requestData = requestData
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(root, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = RequestPOST(ipAddress, json);

            if (response.message is "Successful operation")
            {
                if (response.shiftStatus)
                {
                    string open_time = Convert.ToDateTime(response.shift_open_time).ToString("dd.MM.yyyy HH:mm:ss");
                    ReadyMessages.SUCCESS_SHIFT_STATUS_MESSAGE(open_time);
                    return true;
                }
                else
                {
                    OpenShift(ipAddress, accessToken);
                    return false;
                }
            }
            else
            {
                ReadyMessages.ERROR_OPENSHIFT_MESSAGE(response.message);
                return false;
            }
        }

        private static void OpenShift(string ipAddress, string accessToken)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = Login(ipAddress);
            }

            var requestData = new RequestData
            {
                int_ref = null,
                checkData = new CheckData
                {
                    check_type = 15
                },
                access_token = accessToken
            };

            var root = new RootObject
            {
                requestData = requestData
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(root, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = RequestPOST(ipAddress, json);

            if (response.message == "Successful operation")
            {
                ReadyMessages.SUCCESS_OPEN_SHIFT_MESSAGE();
                FormHelpers.Log(CommonData.SUCCESS_OPEN_SHIFT);
            }
            else if (response.message == "document: invalid shift status")
            {
                ReadyMessages.WARNING_DEFAULT_MESSAGE(response.message);
                FormHelpers.Log($"{ErrorMessages.ERROR_OPENSHIFT} Xəta mesajı: {response.message}");
            }
            else
            {
                ReadyMessages.ERROR_OPENSHIFT_MESSAGE(response.message);
                FormHelpers.Log($"{ErrorMessages.ERROR_OPENSHIFT} Xəta mesajı: {response.message}");
            }
        }

        public static void CloseShift(string ipAddress, string accessToken)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = Login(ipAddress);
            }

            var requestData = new RequestData
            {
                int_ref = null,
                checkData = new CheckData
                {
                    payment_change = null,
                    check_type = 13
                },
                access_token = accessToken
            };

            var root = new RootObject
            {
                requestData = requestData
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(root, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = RequestPOST(ipAddress, json);

            if (response != null)
            {
                if (response.message is "Successful operation")
                {
                    if (MessageVisible)
                    {
                        ReadyMessages.SUCCESS_CLOSE_SHIFT_MESSAGE();
                    }
                    FormHelpers.Log($"{CommonData.SUCCESS_CLOSE_SHIFT}\n" +
                                    $"Növbənin açılma vaxtı: {response.data.shiftOpenAtUtc}\n" +
                                    $"Növbənin bağlanma vaxtı: {response.data.createdAtUtc}");

                    DbProsedures.InsertZReport(new DbAccess.Entities.CloseShiftReport
                    {
                        Uuid = UUIDGenerateService.UUID,
                        OpenShiftDate = DateTime.Parse(response.data.shiftOpenAtUtc),
                        CloseShiftDate = DateTime.Parse(response.data.createdAtUtc),
                        FiscalID = response.data.document_id,
                        GetBy = UserCacheService.User.Id
                    });
                }
            }
            else
            {

            }

        }

        public static void XReport(string ipAddress, string accessToken)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = Login(ipAddress);
            }

            var requestData = new RequestData
            {
                int_ref = null,
                checkData = new CheckData
                {
                    check_type = 12
                },
                access_token = accessToken
            };

            var root = new RootObject
            {
                requestData = requestData
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(root, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = RequestPOST(ipAddress, json);

            if (response.message == "Successful operation")
            {
                if (MessageVisible)
                {
                    ReadyMessages.SUCCESS_X_REPORT_MESSAGE();
                }

                FormHelpers.Log(CommonData.SUCCESS_X_REPORT);
            }
            else
            {
                ReadyMessages.ERROR_X_REPORT_MESSAGE(response.message);
                FormHelpers.Log($"{ErrorMessages.ERROR_X_REPORT}  Xəta mesajı: {response.message}");
            }
        }

        public static bool Sales(string ipAddress, string token, string proccessNo, decimal total, decimal cash, decimal card, decimal incomingSum, string cashier, DbAccess.Entities.Customer customer, Doctor doctor, DbAccess.Entities.SalePersonnel personel, string rrn = "")
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                token = Login(ipAddress);
                if (string.IsNullOrWhiteSpace(token))
                    return false;
            }

            List<Item> items = new List<Item>();
            List<VatAmount> vatAmounts = new List<VatAmount>();

            SqlConnection conn = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            conn.ConnectionString = DbHelpers.CurrentConnectionString;
            conn.Open();
            string query = $@"
select 
    t.name,
    t.item_id,
    t.salePrice,
	t.purchasePrice,
    t.quantity,   
	case t.vatType 
        when 1 then '18' 
        when 2 then '18' 
        when 3 then '0'
        when 4 then '2' 
        when 5 then '8'
        when 6 then '2'
    end as vatType, 
		case t.vatType 
        when 1 then '18%' 
		when 2 then N'TİCARƏT ƏLAVƏSİ 18%'
        when 3 then N'ƏDV-SİZ' 
        when 4 then 'SV-2%' 
        when 5 then '8%'
		when 6 then 'SV-2%' 
    end as vatTypeName,
    t.quantityType,
    t.salePrice * t.quantity as ssum
from dbo.item as t
WHERE user_id = {UserCacheService.User.Id}";

            cmd.Connection = conn;
            cmd.CommandText = query;

            SqlDataReader dr = cmd.ExecuteReader();

            decimal vatSumFor18Percent = 0;
            decimal vatSumFor2Percent = 0;
            decimal vatSumFor0Percent = 0;

            while (dr.Read())
            {
                string name = dr["name"].ToString();
                string code = dr["item_id"].ToString();
                decimal salePrice = Convert.ToDecimal(dr["salePrice"]);
                decimal? purchasePrice = Convert.ToDecimal(dr["purchasePrice"]);
                double quantity = Convert.ToDouble(dr["quantity"]);
                int vatType = Convert.ToInt32(dr["vatType"]);
                string vatTypeName = dr["vatTypeName"].ToString();
                int quantityType = Convert.ToInt32(dr["quantityType"]);
                decimal ssum = Convert.ToDecimal(dr["ssum"]);

                decimal? marginSum = purchasePrice * (decimal)quantity;

                if (vatTypeName != "TİCARƏT ƏLAVƏSİ 18%")
                {
                    marginSum = null;
                    purchasePrice = null;
                }


                Item item = new Item
                {
                    itemName = name,
                    itemCode = code,
                    itemQuantityType = quantityType,
                    itemQuantity = quantity,
                    itemPrice = salePrice,
                    itemSum = ssum,
                    itemVatPercent = vatType,
                    itemMarginPrice = purchasePrice,
                    itemMarginSum = marginSum,
                    discount = 0,
                };
                items.Add(item);

                if (vatType == 18)
                {
                    vatSumFor18Percent += ssum;
                }
                else if (vatType == 2)
                {
                    vatSumFor2Percent += ssum;
                }
                else if (vatType == 0)
                {
                    vatSumFor0Percent += ssum;
                }
            }

            if (vatSumFor18Percent > 0)
            {
                vatAmounts.Add(new VatAmount
                {
                    vatPercent = 18,
                    vatSum = vatSumFor18Percent
                });
            }

            if (vatSumFor2Percent > 0)
            {
                vatAmounts.Add(new VatAmount
                {
                    vatPercent = 2,
                    vatSum = vatSumFor2Percent
                });
            }

            if (vatSumFor0Percent > 0)
            {
                vatAmounts.Add(new VatAmount
                {
                    vatPercent = 0,
                    vatSum = vatSumFor0Percent
                });
            }

            Data data = new Data
            {
                sum = total,
                cashSum = cash,
                cashlessSum = card,
                incomingSum = incomingSum,
                cashier = cashier,
                items = items,
                vatAmounts = vatAmounts,
                rrn = rrn,
            };

            Parameters parameters = new Parameters
            {
                doc_type = "sale",
                data = data
            };

            //List<ReceiptDetail> receiptDetails = new List<ReceiptDetail>()
            //{
            //new ReceiptDetail { v = $"Müştəri: {customer.Name} {customer.Surname} {customer.FatherName}" },
            ////new ReceiptDetail { t = 1, k = "Number", v = "new number" },
            ////new ReceiptDetail { t = 2, k = "Number", v = "5258645" }
            //};

            TokenData tokenData = new TokenData
            {
                parameters = parameters
            };

            CheckData checkData = new CheckData
            {
                payment_change = null,
                check_type = 1
            };


            RequestData requestData = new RequestData
            {
                access_token = token,
                tokenData = tokenData,
                checkData = checkData
            };

            RootObject rootObject = new RootObject
            {
                requestData = requestData,
                receiptDetails = null
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(rootObject, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = RequestPOST(ipAddress, json);

            try
            {
                if (response != null)
                {
                    if (response.message == "Successful operation")
                    {
                        var resultId = DbProsedures.InsertPosSales(new PosSales
                        {
                            posNomre = response.document_number.ToString(),
                            longFiskalId = response.long_id,
                            proccessNo = proccessNo,
                            cash = cash,
                            card = card,
                            total = total,
                            json = json,
                            shortFiskalId = response.short_id,
                            customerId = customer?.CustomerID,
                            salePersonelId = personel?.Id,
                            doctorId = doctor?.Id,
                        });

                        if (personel != null)
                            DbProsedures.InsertSalePersonnelBonus(resultId);

                        if (MessageVisible)
                        {
                            ReadyMessages.SUCCESS_SALES_MESSAGE();
                        }

                        FormHelpers.Log($"Pos satışı uğurla edildi. Qəbz №: {response.document_number}");
                        return true;
                    }
                    else if (response.message == "document: invalid shift duration")
                    {
                        XtraMessageBox.Show("GÜN SONU (Z) HESABATI ÇIXARILMAYIB !\n\nZəhmət olmasa pos bağla düyməsinə vuraraq günü sonlandırın.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (response.message == "document: invalid shift status")
                    {
                        XtraMessageBox.Show("NÖVBƏ AÇILMAYIB !\n\nZəhmət olmasa pos aç düyməsinə vuraraq növbəni açın.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        ReadyMessages.ERROR_SALES_MESSAGE(response.message);
                        FormHelpers.Log($"Pos satışı xətası - Xəta mesajı: {response.message}");
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                FormHelpers.Log($"Pos satışı xətası. Xəta mesajı: {ex.Message}");
                ReadyMessages.ERROR_SALES_MESSAGE(ex.Message);
                return false;
            }
            finally
            {
                FormHelpers.OperationLog(new OperationLogs
                {
                    OperationType = OperationType.PosSales,
                    OperationId = (int)OperationType.PosSales,
                    Message = response.message,
                    RequestCode = response.requestJson,
                    ResponseCode = response.responseJson,
                });
            }

        }

        public static bool Prepayment(SalesDto salesData /*string ipAddress, string token, string proccessNo, decimal total, decimal cash, decimal card, decimal incomingSum, string cashier, Customer customer, Doctor doctor, string rrn = ""*/)
        {
            if (string.IsNullOrWhiteSpace(salesData.AccessToken))
            {
                salesData.AccessToken = Login(salesData.IpAddress);
                if (string.IsNullOrWhiteSpace(salesData.AccessToken))
                    return false;
            }

            List<Item> items = new List<Item>();
            List<VatAmount> vatAmounts = new List<VatAmount>();

            using (SqlConnection con = new SqlConnection(DbHelpers.CurrentConnectionString))
            {
                con.Open();
                string query = $@"
select 
    t.name,
    t.item_id,
    t.salePrice,
	t.purchasePrice,
    t.quantity,   
	case t.vatType 
        when 1 then '18' 
        when 2 then '18' 
        when 3 then '0'
        when 4 then '2' 
        when 5 then '8'
    end as vatType, 
		case t.vatType 
        when 1 then '18%' 
		when 2 then N'TİCARƏT ƏLAVƏSİ 18%'
        when 3 then N'ƏDV-SİZ' 
        when 4 then 'SV-2%' 
        when 5 then '8%' 
    end as vatTypeName,
    t.quantityType,
    t.salePrice * t.quantity as ssum
from dbo.item as t
WHERE user_id = {Properties.Settings.Default.UserID}";

                decimal vatSumFor18Percent = 0;
                decimal vatSumFor2Percent = 0;
                decimal vatSumFor0Percent = 0;

                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string name = dr["name"].ToString();
                            string code = dr["item_id"].ToString();
                            decimal salePrice = Convert.ToDecimal(dr["salePrice"]);
                            decimal? purchasePrice = Convert.ToDecimal(dr["purchasePrice"]);
                            double quantity = Convert.ToDouble(dr["quantity"]);
                            int vatType = Convert.ToInt32(dr["vatType"]);
                            string vatTypeName = dr["vatTypeName"].ToString();
                            int quantityType = Convert.ToInt32(dr["quantityType"]);
                            decimal ssum = Convert.ToDecimal(dr["ssum"]);

                            decimal? marginSum = purchasePrice * (decimal)quantity;

                            if (vatTypeName != "TİCARƏT ƏLAVƏSİ 18%")
                            {
                                marginSum = null;
                                purchasePrice = null;
                            }


                            Item item = new Item
                            {
                                itemName = name,
                                itemCode = code,
                                itemQuantityType = quantityType,
                                itemQuantity = quantity,
                                itemPrice = salePrice,
                                itemSum = ssum,
                                itemVatPercent = vatType,
                                itemMarginPrice = purchasePrice,
                                itemMarginSum = marginSum,
                                discount = 0,
                            };
                            items.Add(item);

                            if (vatType == 18)
                            {
                                vatSumFor18Percent += ssum;
                            }
                            else if (vatType == 2)
                            {
                                vatSumFor2Percent += ssum;
                            }
                            else if (vatType == 0)
                            {
                                vatSumFor0Percent += ssum;
                            }
                        }
                    }
                }

                if (vatSumFor18Percent > 0)
                {
                    vatAmounts.Add(new VatAmount
                    {
                        vatPercent = 18,
                        vatSum = vatSumFor18Percent
                    });
                }

                if (vatSumFor2Percent > 0)
                {
                    vatAmounts.Add(new VatAmount
                    {
                        vatPercent = 2,
                        vatSum = vatSumFor0Percent
                    });
                }

                if (vatSumFor0Percent > 0)
                {
                    vatAmounts.Add(new VatAmount
                    {
                        vatPercent = 0,
                        vatSum = vatSumFor0Percent
                    });
                }
            }

            Data data = new Data
            {
                sum = salesData.Cash + salesData.Card,
                cashSum = salesData.Cash,
                cashlessSum = salesData.Card,
                incomingSum = salesData.IncomingSum,
                prepaymentSum = 0,
                cashier = salesData.Cashier,
                items = items,
                vatAmounts = vatAmounts,
            };

            Parameters parameters = new Parameters
            {
                doc_type = "prepay",
                data = data
            };

            TokenData tokenData = new TokenData
            {
                parameters = parameters
            };

            CheckData checkData = new CheckData
            {
                payment_change = null,
                check_type = 34
            };

            RequestData requestData = new RequestData
            {
                access_token = salesData.AccessToken,
                tokenData = tokenData,
                checkData = checkData
            };

            RootObject rootObject = new RootObject
            {
                requestData = requestData,
                receiptDetails = null
            };


            string json = Newtonsoft.Json.JsonConvert.SerializeObject(rootObject, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });


            var response = RequestPOST(salesData.IpAddress, json);

            if (response != null)
            {
                if (response.message == "Successful operation")
                {
                    var resultId = DbProsedures.InsertPosSales(new PosSales
                    {
                        posNomre = response.document_number.ToString(),
                        longFiskalId = response.long_id,
                        proccessNo = salesData.ProccessNo,
                        cash = salesData.Cash,
                        card = salesData.Card,
                        Prepayment = salesData.Cash + salesData.Card,
                        total = salesData.Total,
                        json = json,
                        shortFiskalId = response.short_id,
                        customerId = salesData.Customer?.CustomerID,
                        doctorId = salesData.Doctor?.Id,
                        salePersonelId = salesData.personel?.Id
                    });

                    if (salesData.personel != null)
                        DbProsedures.InsertSalePersonnelBonus(resultId);

                    if (MessageVisible)
                        ReadyMessages.SUCCESS_SALES_MESSAGE();

                    FormHelpers.Log($"Avans satışı uğurla edildi. Qəbz №: {response.document_number}");
                    return true;
                }
                else if (response.message == "document: invalid shift duration")
                {
                    XtraMessageBox.Show("GÜN SONU (Z) HESABATI ÇIXARILMAYIB !\n\nZəhmət olmasa pos bağla düyməsinə vuraraq günü sonlandırın.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else if (response.message == "document: invalid shift status")
                {
                    XtraMessageBox.Show("NÖVBƏ AÇILMAYIB !\n\nZəhmət olmasa pos aç düyməsinə vuraraq növbəni açın.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                {
                    ReadyMessages.ERROR_SALES_MESSAGE(response.message);
                    FormHelpers.Log($"Pos satışı xətası - Xəta mesajı: {response.message}");
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public static bool PrepaymentSale(SalesDto salesData, decimal pos_satis_main_id)
        {
            if (string.IsNullOrWhiteSpace(salesData.AccessToken))
            {
                salesData.AccessToken = Login(salesData.IpAddress);
                if (string.IsNullOrWhiteSpace(salesData.AccessToken))
                    return false;
            }

            List<Item> items = new List<Item>();
            List<VatAmount> vatAmounts = new List<VatAmount>();
            List<string> preList = new List<string>();

            decimal vatSumFor18Percent = 0;
            decimal vatSumFor2Percent = 0;
            decimal vatSumFor0Percent = 0;
            decimal total = 0;

            using (SqlConnection con = new SqlConnection(DbHelpers.CurrentConnectionString))
            {
                con.Open();
                string query = $@"
SELECT 
A.[MEHSUL_ADI] as name,d.item_id,D.satis_giymet as salePrice,D.satis_giymet as purchasePrice,d.count_ as quantity,

case A.VERGI_DERECESI 
        when 1 then '18' 
        when 2 then '18' 
        when 3 then '0'
        when 4 then '2' 
        when 5 then '8'
    end as vatType,

	case  A.VERGI_DERECESI 
        when 1 then '18%' 
		when 2 then N'TİCARƏT ƏLAVƏSİ 18%'
        when 3 then N'ƏDV-SİZ' 
        when 4 then 'SV-2%' 
        when 5 then '8%' 
    end as vatTypeName,

	 D.quantity_type as quantityType,
    d.count_ * d.satis_giymet as ssum,pos.fiscal_id,pos.[Prepayment]
 
  FROM [dbo].[pos_satis_check_details] as D,[dbo].[MAL_ALISI_DETAILS] AS A,[pos_satis_check_main] as pos

  where 
  POS.pos_satis_check_main_id=D.pos_satis_check_main_id AND 
  A.[mal_alisi_details_id]=D.[mal_alisi_details_id]
  AND D.[pos_satis_check_main_id]={pos_satis_main_id}";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            string name = dr["name"].ToString();
                            string code = dr["item_id"].ToString();
                            decimal salePrice = Convert.ToDecimal(dr["salePrice"]);
                            decimal? purchasePrice = Convert.ToDecimal(dr["purchasePrice"]);
                            double quantity = Convert.ToDouble(dr["quantity"]);
                            int vatType = Convert.ToInt32(dr["vatType"]);
                            string vatTypeName = dr["vatTypeName"].ToString();
                            int quantityType = Convert.ToInt32(dr["quantityType"]);
                            decimal ssum = Convert.ToDecimal(dr["ssum"]);

                            decimal? marginSum = purchasePrice * (decimal)quantity;
                            total = total + ssum;
                            if (vatTypeName != "TİCARƏT ƏLAVƏSİ 18%")
                            {
                                marginSum = null;
                                purchasePrice = null;
                            }


                            Item item = new Item
                            {
                                itemName = name,
                                itemCode = code,
                                itemQuantityType = quantityType,
                                itemQuantity = quantity,
                                itemPrice = salePrice,
                                itemSum = ssum,
                                itemVatPercent = vatType,
                                itemMarginPrice = purchasePrice,
                                itemMarginSum = marginSum,
                                discount = 0,
                            };
                            items.Add(item);

                            if (vatType == 18)
                            {
                                vatSumFor18Percent += ssum;
                            }
                            else if (vatType == 2)
                            {
                                vatSumFor2Percent += ssum;
                            }
                            else if (vatType == 0)
                            {
                                vatSumFor0Percent += ssum;
                            }
                        }
                    }
                }
            }

            if (vatSumFor18Percent > 0)
            {
                vatAmounts.Add(new VatAmount
                {
                    vatPercent = 18,
                    vatSum = vatSumFor18Percent - salesData.PrepaymentPay
                });
            }

            if (vatSumFor2Percent > 0)
            {
                vatAmounts.Add(new VatAmount
                {
                    vatPercent = 2,
                    vatSum = vatSumFor0Percent - salesData.PrepaymentPay
                });
            }

            if (vatSumFor0Percent > 0)
            {
                vatAmounts.Add(new VatAmount
                {
                    vatPercent = 0,
                    vatSum = vatSumFor0Percent - salesData.PrepaymentPay
                });
            }

            decimal newprepay = Convert.ToDecimal(salesData.PrepaymentPay);
            //decimal casha = 0;
            //decimal carda = 0;

            //switch (salesData.PayType)
            //{
            //    case PayType.Cash:
            //        casha = total - newprepay;
            //        break;
            //    case PayType.Card:
            //        carda = total - newprepay;
            //        break;
            //    case PayType.CashCard:
            //        casha = salesData.Cash;
            //        carda = salesData.Card;
            //        break;
            //}
            preList.Add(salesData.FiscalId);

            Data data = new Data
            {
                parents = preList,
                prepaymentSum = newprepay,
                sum = salesData.Total,
                cashSum = salesData.Cash,
                cashlessSum = salesData.Card,
                incomingSum = salesData.IncomingSum,
                cashier = salesData.Cashier,
                items = items,
                vatAmounts = vatAmounts,
            };

            Parameters parameters = new Parameters
            {
                doc_type = "sale",
                data = data
            };

            TokenData tokenData = new TokenData
            {
                parameters = parameters
            };

            CheckData checkData = new CheckData
            {
                payment_change = null,
                check_type = 1
            };

            RequestData requestData = new RequestData
            {
                access_token = salesData.AccessToken,
                tokenData = tokenData,
                checkData = checkData
            };

            RootObject rootObject = new RootObject
            {
                requestData = requestData,
                receiptDetails = null
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(rootObject, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = RequestPOST(salesData.IpAddress, json);

            if (response != null)
            {
                if (response.message == "Successful operation")
                {
                    using (SqlConnection con = new SqlConnection(DbHelpers.CurrentConnectionString))
                    {
                        string query = $@"UPDATE [dbo].[pos_satis_check_main] SET 
                                       NEGD_={salesData.Cash.ToString("N2").Replace(',', '.')} + NEGD_,
                                       KART_={salesData.Card.ToString("N2").Replace(',', '.')} + KART_, 
                                       [PREdate_]=getdate(),
                                       PREfiscal_id='{response.short_id}' 
                                       WHERE pos_satis_check_main_id={pos_satis_main_id}";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (MessageVisible)
                    {
                        ReadyMessages.SUCCESS_SALES_MESSAGE();
                    }

                    FormHelpers.Log($"Avans satışı uğurla edildi. Qəbz №: {response.document_number}");
                    return true;
                }
                else if (response.message == "document: invalid shift duration")
                {
                    XtraMessageBox.Show("GÜN SONU (Z) HESABATI ÇIXARILMAYIB !\n\nZəhmət olmasa pos bağla düyməsinə vuraraq günü sonlandırın.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else if (response.message == "document: invalid shift status")
                {
                    XtraMessageBox.Show("NÖVBƏ AÇILMAYIB !\n\nZəhmət olmasa pos aç düyməsinə vuraraq növbəni açın.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                {
                    ReadyMessages.ERROR_SALES_MESSAGE(response.message);
                    FormHelpers.Log($"Avans satışı xətası - Xəta mesajı: {response.message}");
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public static void PeriodicReport(DateTime _start, DateTime _end, string ipAddress)
        {
            string start = _start.ToString("yyyy-MM-dd hh:mm:ss");
            string end = _end.ToString("yyyy-MM-dd hh:mm:ss");

            string accessToken = Login(ipAddress);

            var requestData = new RequestData
            {
                date_start = start,
                date_end = end,
                int_ref = null,
                checkData = new CheckData
                {
                    payment_change = null,
                    check_type = 18
                },
                access_token = accessToken
            };

            var root = new RootObject
            {
                requestData = requestData
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(root, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = RequestPOST(ipAddress, json);

            if (response.message == "success")
            {
                if (MessageVisible)
                {
                    ReadyMessages.SUCCES_PERİODİC_Z_REPORT_MESSAGE();
                }

                FormHelpers.Log(CommonData.SUCCES_PERİODİC_Z_REPORT);
            }
            else
            {
                ReadyMessages.ERROR_DEFAULT_MESSAGE(response.message);
                FormHelpers.Log($"Dövrü hesabat çap edilərkən xəta yarandı. Xəta mesajı: {response.message}");
            }
        }

        public static bool Refund(RefundDto refundDto, SqlConnection con, SqlTransaction transaction)
        {
            if (string.IsNullOrWhiteSpace(refundDto.AccessToken))
            {
                refundDto.AccessToken = Login(refundDto.IpAddress);
                if (string.IsNullOrWhiteSpace(refundDto.AccessToken))
                    return false;
            }

            string _fiskallID = "", _shortFiskallID = "", _checkNum = "", _date = string.Empty;
            decimal _cash = default, _card = default, _total2 = default;

            string query2 = $@"SELECT TOP 1
ps.pos_satis_check_main_id,
ps.pos_nomre,
ps.date_,
ps.fiscal_id,
ps.NEGD_,
ps.KART_,
ps.UMUMI_MEBLEG,
ps.fiscalNum
FROM pos_gaytarma_manual pg
JOIN pos_satis_check_main ps ON ps.pos_satis_check_main_id = pg.pos_satis_check_main_id
WHERE pg.user_id_ = {UserCacheService.User.Id}
ORDER BY pg.pos_gaytarma_manual_id DESC;";

            using (SqlCommand cmd2 = new SqlCommand(query2, con, transaction))
            using (SqlDataReader dr2 = cmd2.ExecuteReader())
            {
                if (dr2.Read())
                {
                    _fiskallID = dr2["fiscal_id"].ToString();
                    _shortFiskallID = dr2["fiscalNum"].ToString();
                    _checkNum = dr2["pos_nomre"].ToString();
                    _cash = Convert.ToDecimal(dr2["NEGD_"]);
                    _card = Convert.ToDecimal(dr2["KART_"]);
                    _total2 = Convert.ToDecimal(dr2["UMUMI_MEBLEG"]);
                    _date = Convert.ToDateTime(dr2["date_"].ToString()).ToString("dd.MM.yyyy");
                }

                refundDto.ParentDocumentId = _fiskallID;
            }

            //if (_date == DateTime.Now.ToString("dd.MM.yyyy"))
            //{
            //    var result = Rollback(refundDto);
            //    return result;
            //}

            List<Item> items = new List<Item>();
            items.Clear();
            string query = $@"(SELECT md.MEHSUL_ADI AS name,
                                p.item_id AS code,
                                pl.say AS say,
                                md.ALIS_GIYMETI as alis_giymet,
                                p.satis_giymet AS satis_giymet,
                                pl.say * p.satis_giymet as tutar,
                                p.quantity_type AS quantity_type,
                                md.VERGI_DERECESI AS vtypes,
                                 case md.VERGI_DERECESI 
                                 when 1 then '18' 
                                 when 2 then '18' 
                                 when 3 then '0' 
                                 when 4 then '2' 
                                 when 5 then '8' 
                                 end as TaxPrc
                                FROM pos_satis_check_details p
                                INNER JOIN MAL_ALISI_DETAILS md ON p.mal_alisi_details_id = md.MAL_ALISI_DETAILS_ID
                                INNER JOIN pos_gaytarma_manual pl ON p.pos_satis_check_details_id = pl.pos_satis_check_details
                                WHERE pl.emeliyyat_nomre = '{refundDto.ProccessNo}')";

            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
            using (SqlDataReader dr = cmd.ExecuteReader())
                while (dr.Read())
                {
                    decimal? purchasePrice = (Convert.ToInt32(dr["vtypes"]) == 2) ? Convert.ToDecimal(dr["alis_giymet"]) : (decimal?)null;
                    double qty = Convert.ToDouble(dr["say"]);
                    decimal ssum = Convert.ToDecimal(dr["tutar"]);
                    decimal? marginSum = purchasePrice * (decimal)qty;

                    Item item = new Item
                    {
                        itemName = dr["name"].ToString(),
                        itemCode = dr["code"].ToString(),
                        itemQuantityType = Convert.ToInt32(dr["quantity_type"]),
                        itemQuantity = qty,
                        itemPrice = Convert.ToDecimal(dr["satis_giymet"]),
                        itemSum = ssum,
                        itemVatPercent = Convert.ToDecimal(dr["TaxPrc"]),
                        itemMarginPrice = purchasePrice,
                        itemMarginSum = marginSum
                    };
                    items.Add(item);

                }

            List<VatAmount> vatAmounts = new List<VatAmount>();


            #region Ticarət əlavəsi olanların alış məbləğlərinin toplamı


            decimal vatSum18 = items.Where(i => i.itemVatPercent == 18)
                                    .Sum(i => i.itemMarginSum.HasValue ? i.itemMarginSum.Value : i.itemSum);
            if (vatSum18 > 0)
            {
                vatAmounts.Add(new VatAmount
                {
                    vatSum = FormHelpers.Truncate2Decimals(vatSum18),
                    vatPercent = 18
                });
            }
            #endregion Ticarət əlavəsi olanların alış məbləğlərinin toplamı 


            #region ƏDV-siz olan məhsulların satış məbləğlərinin toplamı
            var vat0Items = items.Where(i => i.itemVatPercent == 0);
            decimal priceSum0 = vat0Items.Sum(i => i.itemSum);

            if (priceSum0 > 0)
            {
                vatAmounts.Add(new VatAmount
                {
                    vatSum = FormHelpers.Truncate2Decimals(priceSum0),
                    vatPercent = 0
                });
            }
            #endregion ƏDV-siz olan məhsulların satış məbləğlərinin toplamı


            #region %18 ƏDV'li bütün məhsulların itemSumların toplanması (sadəcə marginSum yazanların)
            var vat18Items = items.Where(i => i.itemVatPercent == 18);

            decimal sumOfItemSum18 = vat18Items.Where(x => x.itemVatPercent == 18 && x.itemMarginSum.HasValue).Sum(i => i.itemSum);
            decimal totalMarginSum = vat18Items.Where(i => i.itemMarginSum.HasValue).Sum(i => i.itemMarginSum.Value);
            decimal vatDifference = FormHelpers.Truncate2Decimals(sumOfItemSum18 - totalMarginSum);

            if (vatDifference > 0)
            {
                vatAmounts.Add(new VatAmount
                {
                    vatSum = vatDifference
                });
            }
            #endregion %18 ƏDV'li bütün məhsulların itemSumların toplanması (sadəcə marginSum yazanların)


            #region SV-2 olanların itemSumlarının toplanması
            var vat2Items = items.Where(x => x.itemVatPercent == 2);
            decimal priceSum2 = vat2Items.Sum(x => x.itemSum);
            if (priceSum2 > 0)
            {
                vatAmounts.Add(new VatAmount
                {
                    vatSum = FormHelpers.Truncate2Decimals(priceSum2),
                    vatPercent = 2
                });
            }
            #endregion SV-2 olanların itemSumlarının toplanması


            #region SV-8 olanların itemSumlarının toplanması
            var vat8Items = items.Where(x => x.itemVatPercent == 8);
            decimal priceSum8 = vat8Items.Sum(x => x.itemSum);
            if (priceSum2 > 0)
            {
                vatAmounts.Add(new VatAmount
                {
                    vatSum = FormHelpers.Truncate2Decimals(priceSum8),
                    vatPercent = 8
                });
            }
            #endregion SV-8 olanların itemSumlarının toplanması


            decimal totalSum = items.Sum(x => x.itemSum);
            Data data = new Data
            {
                sum = totalSum,
                cashSum = refundDto.PayType == PayType.Cash ? totalSum : 0,
                cashlessSum = refundDto.PayType == PayType.Card ? totalSum : 0,
                cashier = refundDto.Cashier,
                vatAmounts = vatAmounts,
                items = items,
                refund_short_document_id = _shortFiskallID,
                parentDocument = _fiskallID,
                refund_document_number = _checkNum
            };

            Parameters parameters = new Parameters { doc_type = "money_back", data = data };
            TokenData tokenData = new TokenData { parameters = parameters };
            CheckData checkData = new CheckData { check_type = 100, payment_change = null };

            RequestData requestData = new RequestData { access_token = refundDto.AccessToken, tokenData = tokenData, int_ref = null, checkData = checkData };
            RootObject rootObject = new RootObject { requestData = requestData };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(rootObject, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = Omnitech.RequestPOST(refundDto.IpAddress, json);

            if ($"{response.message}" == "Successful operation" || $"{response.message}" == "Successful operation")
            {
                if (MessageVisible)
                    ReadyMessages.SUCCESS_RETURN_SALES_MESSAGE();

                FormHelpers.Log($"Qəbz geri qaytarması edildi Qəbz №: {response.document_number}");
                return true;
            }
            XtraMessageBox.Show(response.message);
            FormHelpers.Log($"Qəbz geri qaytarma xətası. Xəta mesajı: {response.message}");
            return false;
        }

        public static bool Rollback(DTOs.RefundDto refundDto, SqlConnection con = null, SqlTransaction transaction = null)
        {
            if (string.IsNullOrWhiteSpace(refundDto.AccessToken))
            {
                refundDto.AccessToken = Login(refundDto.IpAddress);
                if (string.IsNullOrWhiteSpace(refundDto.AccessToken))
                    return false;
            }

            string fiskallID = "";
            decimal total = default;
            string rrn = null;
            string transactionId = null;
            string transactionNumber = null;
            string approvalCode = null;

            string query = $@"SELECT 
  [pos_satis_check_main_id], 
  [pos_nomre], 
  [fiscal_id], 
  [date_], 
  [bankttnm], 
  [user_id_], 
  [emeliyyat_nomre], 
  [NEGD_], 
  [KART_], 
  CASE 
        WHEN [NEGD_] > 0 THEN N'NAĞD'
        WHEN [KART_] > 0 THEN N'KART'
        ELSE NULL
    END AS PaymentType,
  [UMUMI_MEBLEG], 
  [json_], 
  [fiscalNum],
  [BankTransactionId],
  [BankTransactionNumber],
  [BankApprovalCode],
  [documentID] 
FROM 
  [pos_satis_check_main] WHERE[pos_satis_check_main_id] IN(
    SELECT[pos_satis_check_main_id] 
    FROM 
      [pos_gaytarma_manual] 
    where 
      [pos_gaytarma_manual_id] =(
        select 
          max([pos_gaytarma_manual_id]) 
        from 
          [pos_gaytarma_manual] WHERE user_id_ = 
            {UserCacheService.User.Id}));";

            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    decimal cash1 = Convert.ToDecimal(dr["NEGD_"].ToString());
                    decimal card1 = Convert.ToDecimal(dr["KART_"].ToString());
                    string fiscal_id = dr["fiscal_id"].ToString();
                    string rrn1 = dr["bankttnm"].ToString();
                    string bankTransactionId = dr["BankTransactionId"].ToString();
                    string bankTransactionNumber = dr["BankTransactionNumber"].ToString();
                    string bankApprovalCode = dr["BankApprovalCode"].ToString();
                    string paymentType = dr["PaymentType"].ToString();

                    refundDto.PayType = paymentType == "KART" ? PayType.Card : PayType.Cash;
                    refundDto.Total = cash1 + card1;
                    refundDto.Cash = cash1;
                    refundDto.Card = card1;
                    refundDto.ParentDocumentId = fiscal_id;
                    rrn = rrn1;
                    transactionId = bankTransactionId;
                    transactionNumber = bankTransactionNumber;
                    approvalCode = bankApprovalCode;
                }
                refundDto.Rrn = string.IsNullOrWhiteSpace(rrn) ? refundDto.Rrn : rrn;
                refundDto.BankTransactionId = transactionId;
                refundDto.BankTransactionNumber = transactionNumber;
                refundDto.BankApprovalCode = approvalCode;
            }

            RollbackRequest.RequestData root = new RollbackRequest.RequestData
            {
                checkData = new RollbackRequest.CheckData()
                {
                    check_type = 10
                },
                access_token = refundDto.AccessToken,
                fiscalId = refundDto.ParentDocumentId
            };

            RollbackRequest request = new RollbackRequest
            {
                requestData = root
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(request, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });
            var response = Omnitech.RequestPOST(refundDto.IpAddress, json);

            if ($"{response.message}" == "Successful operation" || $"{response.message}" == "Successful operation")
            {
                if (MessageVisible)
                {
                    ReadyMessages.SUCCESS_RETURN_SALES_MESSAGE();
                }

                FormHelpers.Log($"Qəbz geri qaytarması edildi Qəbz №: {response.document_number}");
                return true;
            }
            else
            {
                XtraMessageBox.Show(response.message);
                FormHelpers.Log($"Qəbz geri qaytarma xətası. Xəta mesajı: {response.message}");
                return false;
            }
        }

        public static void ReceiptCopy(string ipAdress, string accessToken, string fiskalID = null)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = Login(ipAdress);
                if (string.IsNullOrWhiteSpace(accessToken))
                    return;
            }

            if (string.IsNullOrEmpty(fiskalID))
            {
                using (SqlConnection con = new SqlConnection(DbHelpers.CurrentConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(DbHelpers.LastDocumentFiskalId, con))
                    using (SqlDataReader dr = cmd.ExecuteReader())
                        if (dr.Read())
                            fiskalID = dr[0].ToString();
                }
            }
          

            RequestData requestData = new RequestData
            {
                access_token = accessToken,
                int_ref = null,
                checkData = new CheckData
                {
                    check_type = 11,
                    payment_change = null
                },
                fiscalId = fiskalID,
            };

            RootObject root = new RootObject
            {
                requestData = requestData
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(root, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = RequestPOST(ipAdress, json);

            if (response.message == "Successful operation")
            {
                if (MessageVisible)
                {
                    ReadyMessages.SUCCESS_LAST_DOCUMENT_MESSAGE();
                }

                FormHelpers.Log(CommonData.SUCCESS_LAST_DOCUMENT);
            }
            else
            {
                ReadyMessages.ERROR_LAST_DOCUMENT_MESSAGE(response.message);
                FormHelpers.Log($"Təkrar qəbz çap olunarkən xəta yarandı. Xəta mesajı: {response.message}");
            }
        }

        public static void ControlTape(string ipAddress, string accessToken, DateTime start = default, DateTime end = default)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                if (Login(ipAddress) != null)
                {
                    accessToken = Login(ipAddress);
                }
                else
                {
                    goto FinishCode;

                }
            }

            string _start = start.ToString("2025-03-12 00:12:26");
            //string _start = start.ToString("yyyy-MM-ddHH:mm:ss");
            //string _end = start.ToString("yyyy-MM-ddHH:mm:ss");
            string _end = start.ToString("2025-03-13 11:00:26");
            ControlTapeRequest requestJson = new ControlTapeRequest
            {
                requestData = new ControlTapeRequest.RequestData
                {
                    access_token = accessToken,
                    date_start = _start,
                    date_end = _end,
                    checkData = new ControlTapeRequest.CheckData
                    {
                        check_type = 17
                    }
                }
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(requestJson, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });


            using (var client = new RestClient())
            {
                var request = new RestRequest(ipAddress, Method.Post);
                request.AddHeader("Content-Type", "application/json;charset=utf-8");
                request.AddStringBody(json, DataFormat.Json);
                RestResponse response = client.Execute(request);

                if (response.ResponseStatus != ResponseStatus.Completed)
                {
                    ReadyMessages.ERROR_SERVER_CONNECTION_MESSAGE();
                    FormHelpers.Log($"Kassa ilə əlaqə zamanı xəta yarandı\n\n {response.ErrorMessage}");

                }
                else
                {
                    OmnitechResponse weatherForecast = System.Text.Json.JsonSerializer.Deserialize<OmnitechResponse>(response.Content);
                    if (weatherForecast.message == "Successful operation" || weatherForecast.message == "success")
                    {
                        string message = "Nəzarət lenti uğurla çap olundu";
                        FormHelpers.Alert(message, MessageType.Success);
                        FormHelpers.Log(message);
                        FormHelpers.OperationLog(new OperationLogs
                        {
                            OperationType = OperationType.ControlTape,
                            OperationId = 1,
                            RequestCode = json,
                            ResponseCode = response.Content,
                            Message = Enums.GetEnumDescription(OperationType.ControlTape)
                        });
                    }
                    else
                    {
                        ReadyMessages.ERROR_LAST_DOCUMENT_MESSAGE(weatherForecast.message);
                        FormHelpers.Log($"Nəzarət lenti çap olunarkən xəta yarandı. Xəta mesajı: {weatherForecast.message}");
                        FormHelpers.OperationLog(new OperationLogs
                        {
                            OperationType = OperationType.ControlTape,
                            OperationId = 0,
                            RequestCode = json,
                            ResponseCode = response.Content,
                            Message = Enums.GetEnumDescription(OperationType.ControlTape)
                        });
                    }
                }
            }

        FinishCode:
            string error;
        }

        public static Tuple<bool, string, string, string> CreditSale(DTOs.CreditSaleDto creditData)
        {
            if (string.IsNullOrWhiteSpace(creditData.AccessToken))
            {
                creditData.AccessToken = Login(creditData.Url);
                if (string.IsNullOrWhiteSpace(creditData.AccessToken))
                    return new Tuple<bool, string, string, string>(false, null, null, null); ;
            }

            List<CreditSaleRequest.Item> items = new List<CreditSaleRequest.Item>();
            List<CreditSaleRequest.VatAmount> vatAmounts = new List<CreditSaleRequest.VatAmount>();

            decimal vatSumFor18Percent = 0;
            decimal vatSumFor2Percent = 0;
            decimal vatSumFor0Percent = 0;

            int vatType = 18;
            switch (creditData.item.VatType)
            {
                case 1:
                case 2:
                    vatType = 18;
                    break;
                case 3: vatType = 0; break;
                case 4: vatType = 2; break;
                case 6: vatType = 2; break;
                case 5: vatType = 8; break;
            }

            CreditSaleRequest.Item item = new CreditSaleRequest.Item
            {
                itemName = creditData.item.ProductName,
                itemCode = creditData.item.ProductCode,
                itemQuantityType = creditData.item.QuantityType,
                itemQuantity = creditData.item.Quantity,
                itemPrice = creditData.item.SalePrice,
                itemSum = creditData.item.SalePrice * creditData.item.Quantity,
                itemVatPercent = vatType,
            };
            items.Add(item);

            vatAmounts.Add(new CreditSaleRequest.VatAmount
            {
                vatPercent = vatType,
                vatSum = creditData.Total
            });

            CreditSaleRequest.Data data = new CreditSaleRequest.Data
            {
                sum = creditData.Total,
                cashSum = creditData.CashPayment,
                cashlessSum = creditData.CardPayment,
                creditSum = creditData.creditPayment,
                incomingSum = creditData.IncomingSum,
                cashier = creditData.Cashier,
                items = items,
                vatAmounts = vatAmounts,
                creditContract = creditData.CreditContract
            };

            CreditSaleRequest.RequestData requestData = new CreditSaleRequest.RequestData()
            {
                access_token = creditData.AccessToken,
                tokenData = new CreditSaleRequest.TokenData()
                {
                    parameters = new CreditSaleRequest.Parameters()
                    {
                        data = data
                    },
                },
                checkData = new CreditSaleRequest.CheckData()
                {
                    check_type = 1
                }
            };

            CreditSaleRequest.Root root = new CreditSaleRequest.Root()
            {
                requestData = requestData
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(root, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = RequestPOST(creditData.Url, json);

            if (response != null)
            {
                if (response.message == "Successful operation")
                {
                    if (MessageVisible)
                        ReadyMessages.SUCCESS_CREDIT_SALES_MESSAGE();
                    FormHelpers.Log($"Kredit satışı uğurla edildi. Qəbz No: {response.document_number}");
                    return new Tuple<bool, string, string, string>(true, response.long_id, response.short_id, response.document_number.ToString());
                }
                else if (response.message == "document: invalid shift duration")
                {
                    XtraMessageBox.Show("GÜN SONU (Z) HESABATI ÇIXARILMAYIB !", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return new Tuple<bool, string, string, string>(false, null, null, null);
                }
                else if (response.message == "document: invalid shift status")
                {
                    XtraMessageBox.Show("NÖVBƏ AÇILMAYIB !", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return new Tuple<bool, string, string, string>(false, null, null, null);
                }
                else
                {
                    ReadyMessages.ERROR_SALES_MESSAGE(response.message);
                    FormHelpers.Log($"Kredit satışı xətası - Xəta mesajı: {response.message}");
                    return new Tuple<bool, string, string, string>(false, null, null, null);
                }
            }
            else
            {
                return new Tuple<bool, string, string, string>(false, null, null, null);
            }
        }

        public static bool CreditPay(DTOs.CreditPayDto creditData)
        {
            if (string.IsNullOrWhiteSpace(creditData.AccessToken))
            {
                creditData.AccessToken = Login(creditData.Url);
                if (string.IsNullOrWhiteSpace(creditData.AccessToken))
                    return false;
            }

            List<CreditPayRequest.Item> items = new List<CreditPayRequest.Item>();
            List<CreditPayRequest.VatAmount> vatAmounts = new List<CreditPayRequest.VatAmount>();

            decimal vatSumFor18Percent = 0;
            decimal vatSumFor2Percent = 0;
            decimal vatSumFor0Percent = 0;

            int vatType = 18;
            switch (creditData.item.VatType)
            {
                case 1:
                case 2:
                    vatType = 18;
                    break;
                case 3: vatType = 0; break;
                case 4: vatType = 2; break;
                case 6: vatType = 2; break;
                case 5: vatType = 8; break;
            }

            CreditPayRequest.Item item = new CreditPayRequest.Item
            {
                itemName = creditData.item.Name,
                itemCode = creditData.item.Code,
                itemQuantityType = creditData.item.quantityType,
                itemQuantity = creditData.item.Quantity,
                itemPrice = creditData.item.SalePrice,
                itemSum = creditData.item.SalePrice * creditData.item.Quantity,
                itemVatPercent = vatType,
            };
            items.Add(item);

            vatAmounts.Add(new CreditPayRequest.VatAmount
            {
                vatPercent = vatType,
                vatSum = creditData.Total,
            });

            CreditPayRequest.Data data = new CreditPayRequest.Data
            {
                parentDocument = creditData.ParenDocumentId,
                paymentNumber = creditData.paymentNumber,
                residue = creditData.Residue,
                sum = creditData.Total,
                cashSum = creditData.CashPayment,
                cashlessSum = creditData.CardPayment,
                incomingSum = creditData.IncomingSum,
                cashier = creditData.CashierName,
                items = items,
                vatAmounts = vatAmounts,
                creditContract = creditData.CreditContract,
            };


            CreditPayRequest.RequestData requestData = new CreditPayRequest.RequestData()
            {
                access_token = creditData.AccessToken,
                tokenData = new CreditPayRequest.TokenData()
                {
                    parameters = new CreditPayRequest.Parameters()
                    {
                        data = data
                    },
                },
                checkData = new CreditPayRequest.CheckData() { }
            };

            CreditPayRequest.Root root = new CreditPayRequest.Root()
            {
                requestData = requestData
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(root, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = RequestPOST(creditData.Url, json);

            if (response != null)
            {
                if (response.message == "Successful operation")
                {
                    if (MessageVisible)
                        ReadyMessages.SUCCES_CREDIT_PAYMENT_MESSAGE();

                    short paymentType = (short)(creditData.CashPayment > 0 ? 1 : 2);

                    DbProsedures.UPDATE_CreditPay(response.short_id,
                        response.long_id,
                        response.document_number.ToString(),
                        paymentType,
                        creditData.CreditMonthId);

                    FormHelpers.Log($"{data.creditContract} nömrəli kredit müqaviləsinin ödənişi edildi. Qəbz No: {response.document_number}");
                    return true;
                }
                else if (response.message == "document: invalid shift duration")
                {
                    XtraMessageBox.Show("GÜN SONU (Z) HESABATI ÇIXARILMAYIB !\n\nZəhmət olmasa pos bağla düyməsinə vuraraq günü sonlandırın.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else if (response.message == "document: invalid shift status")
                {
                    XtraMessageBox.Show("NÖVBƏ AÇILMAYIB !\n\nZəhmət olmasa pos aç düyməsinə vuraraq növbəni açın.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                {
                    ReadyMessages.ERROR_SALES_MESSAGE(response.message);
                    FormHelpers.Log($"Kredit ödənişi xətası - Xəta mesajı: {response.message}");
                    return false;
                }
            }
            else
            {
                return false;
            }

            return false;
        }

        public static Tuple<bool, string, string> CreditRefund(DTOs.CreditSaleRefundDto refundDto)
        {
            if (string.IsNullOrWhiteSpace(refundDto.AccessToken))
            {
                refundDto.AccessToken = Login(refundDto.Url);
                if (string.IsNullOrWhiteSpace(refundDto.AccessToken))
                    return new Tuple<bool, string, string>(false, null, null);
            }


            int vatType = 18;
            switch (refundDto.item.VatType)
            {
                case 1:
                case 2:
                    vatType = 18;
                    break;
                case 3: vatType = 0; break;
                case 4: vatType = 2; break;
                case 6: vatType = 2; break;
                case 5: vatType = 8; break;
            }

            var items = new List<CreditSaleRefund.Item>
            {
                new CreditSaleRefund.Item()
                {
                    itemName = refundDto.item.ProductName,
                    itemCode = refundDto.item.ProductCode,
                    itemQuantityType = refundDto.item.QuantityType,
                    itemQuantity = refundDto.item.Quantity,
                    itemPrice = refundDto.item.SalePrice,
                    itemSum = refundDto.item.Total,
                    itemVatPercent = vatType,
                }
            };

            var vatAmounts = new List<CreditSaleRefund.VatAmount>()
            {
                new CreditSaleRefund.VatAmount()
                {
                    vatPercent = vatType,
                    vatSum = refundDto.PaymentTypeId == 0 ? 0 : refundDto.Total
                }
            };

            var data = new CreditSaleRefund.Data()
            {
                cashier = refundDto.Cashier,
                parentDocument = refundDto.ParentLongFiscalId,
                refund_short_document_id = refundDto.ParentShortFiscalId,
                refund_document_number = refundDto.ParentDocumentNumber,
                sum = refundDto.Total,
                items = items,
                cashSum = refundDto.PaymentTypeId == 1 || refundDto.PaymentTypeId == 3 ? refundDto.Total : 0,
                cashlessSum = refundDto.PaymentTypeId == 2 ? refundDto.Total : 0,
                creditSum = refundDto.creditPayment,
                vatAmounts = vatAmounts
            };

            CreditSaleRefund.RequestData requestData = new CreditSaleRefund.RequestData()
            {
                access_token = refundDto.AccessToken,
                tokenData = new CreditSaleRefund.TokenData()
                {
                    parameters = new CreditSaleRefund.Parameters()
                    {
                        data = data
                    },
                },
                checkData = new CreditSaleRefund.CheckData() { }
            };

            CreditSaleRefund root = new CreditSaleRefund()
            {
                requestData = requestData
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(root, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = RequestPOST(refundDto.Url, json);


            if (response != null)
            {
                if (response.message == "Successful operation")
                {
                    if (MessageVisible)
                        ReadyMessages.SUCCESS_RETURN_SALES_MESSAGE();

                    FormHelpers.Log($"Kredit satışı uğurla geri qaytarıldı. Qəbz No: {response.document_number}");
                    return new Tuple<bool, string, string>(true, response.long_id, response.document_number.ToString());
                }
                else if (response.message == "document: invalid shift duration")
                {
                    XtraMessageBox.Show("GÜN SONU (Z) HESABATI ÇIXARILMAYIB !\n\nZəhmət olmasa pos bağla düyməsinə vuraraq günü sonlandırın.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return new Tuple<bool, string, string>(false, null, null);
                }
                else if (response.message == "document: invalid shift status")
                {
                    XtraMessageBox.Show("NÖVBƏ AÇILMAYIB !\n\nZəhmət olmasa pos aç düyməsinə vuraraq növbəni açın.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return new Tuple<bool, string, string>(false, null, null);
                }
                else
                {
                    ReadyMessages.ERROR_SALES_MESSAGE(response.message);
                    FormHelpers.Log($"Kredit geri qaytarma xətası - Xəta mesajı: {response.message}");
                    return new Tuple<bool, string, string>(false, null, null);
                }
            }
            else
            {
                return new Tuple<bool, string, string>(false, null, null);
            }
        }

        public static Tuple<bool, string, string> CreditPayRefund(DTOs.CreditPayRefundDto refundDto)
        {
            if (string.IsNullOrWhiteSpace(refundDto.AccessToken))
            {
                refundDto.AccessToken = Login(refundDto.Url);
                if (string.IsNullOrWhiteSpace(refundDto.AccessToken))
                    return new Tuple<bool, string, string>(false, null, null);
            }

            int vatType = 18;
            switch (refundDto.item.VatType)
            {
                case 1:
                case 2:
                    vatType = 18;
                    break;
                case 3: vatType = 0; break;
                case 4: vatType = 2; break;
                case 6: vatType = 2; break;
                case 5: vatType = 8; break;
            }

            var items = new List<CreditPayRefundRequest.Item>
            {
                new CreditPayRefundRequest.Item()
                {
                    itemName = refundDto.item.ProductName,
                    itemCode = refundDto.item.ProductCode,
                    itemQuantityType = refundDto.item.QuantityType,
                    itemQuantity = refundDto.item.Quantity,
                    itemPrice = refundDto.item.SalePrice,
                    itemSum = refundDto.item.Total,
                    itemVatPercent = vatType,
                }
            };

            var vatAmounts = new List<CreditPayRefundRequest.VatAmount>()
            {
                new CreditPayRefundRequest.VatAmount()
                {
                    vatPercent = vatType,
                    vatSum = refundDto.PaymentTypeId == 0 ? 0 : refundDto.Total
                }
            };

            var data = new CreditPayRefundRequest.Data()
            {
                cashier = refundDto.Cashier,
                parentDocument = refundDto.ParentLongFiscalId,
                refund_short_document_id = refundDto.ParentShortFiscalId,
                refund_document_number = refundDto.ParentDocumentNumber,
                sum = refundDto.Total,
                items = items,
                cashSum = refundDto.PaymentTypeId == 1 || refundDto.PaymentTypeId == 3 ? refundDto.Total : 0,
                cashlessSum = refundDto.PaymentTypeId == 2 ? refundDto.Total : 0,
                vatAmounts = vatAmounts
            };

            CreditPayRefundRequest.RequestData requestData = new CreditPayRefundRequest.RequestData()
            {
                access_token = refundDto.AccessToken,
                tokenData = new CreditPayRefundRequest.TokenData()
                {
                    parameters = new CreditPayRefundRequest.Parameters()
                    {
                        data = data
                    },
                },
                checkData = new CreditPayRefundRequest.CheckData() { }
            };

            CreditPayRefundRequest root = new CreditPayRefundRequest()
            {
                requestData = requestData
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(root, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var response = RequestPOST(refundDto.Url, json);


            if (response != null)
            {
                if (response.message == "Successful operation")
                {
                    if (MessageVisible)
                        ReadyMessages.SUCCESS_RETURN_SALES_MESSAGE();

                    FormHelpers.Log($"Kredit satışı uğurla geri qaytarıldı. Qəbz No: {response.document_number}");
                    return new Tuple<bool, string, string>(true, response.long_id, response.document_number.ToString());
                }
                else if (response.message == "document: invalid shift duration")
                {
                    XtraMessageBox.Show("GÜN SONU (Z) HESABATI ÇIXARILMAYIB !\n\nZəhmət olmasa pos bağla düyməsinə vuraraq günü sonlandırın.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return new Tuple<bool, string, string>(false, null, null);
                }
                else if (response.message == "document: invalid shift status")
                {
                    XtraMessageBox.Show("NÖVBƏ AÇILMAYIB !\n\nZəhmət olmasa pos aç düyməsinə vuraraq növbəni açın.", "Mesaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return new Tuple<bool, string, string>(false, null, null);
                }
                else
                {
                    ReadyMessages.ERROR_SALES_MESSAGE(response.message);
                    FormHelpers.Log($"Kredit geri qaytarma xətası - Xəta mesajı: {response.message}");
                    return new Tuple<bool, string, string>(false, null, null);
                }
            }
            else
            {
                return new Tuple<bool, string, string>(false, null, null);
            }
        }


        #region [..Request Classes..]

        private class ControlTapeRequest
        {
            public class CheckData
            {
                public int check_type { get; set; } = 17;
            }

            public class RequestData
            {
                public string access_token { get; set; }
                public string date_start { get; set; }
                public string date_end { get; set; }
                public CheckData checkData { get; set; }
            }

            public RequestData requestData { get; set; }
        }

        private class CreditSaleRequest
        {
            public class CheckData
            {
                public int check_type { get; set; } = 1;
            }

            public class Data
            {
                public string cashier { get; set; }
                public string currency { get; set; } = "AZN";
                public string creditContract { get; set; }
                public List<Item> items { get; set; }
                public decimal sum { get; set; }
                public decimal cashSum { get; set; }
                public decimal cashlessSum { get; set; }
                public decimal creditSum { get; set; }
                public decimal bonusSum { get; set; }
                public decimal incomingSum { get; set; }
                public List<VatAmount> vatAmounts { get; set; }
            }

            public class Item
            {
                public string itemName { get; set; }
                public int itemCodeType { get; set; }
                public string itemCode { get; set; }
                public int itemQuantityType { get; set; }
                public decimal itemQuantity { get; set; }
                public decimal itemPrice { get; set; }
                public decimal itemSum { get; set; }
                public int itemVatPercent { get; set; }
            }

            public class Parameters
            {
                public string doc_type { get; set; } = "sale";
                public Data data { get; set; }
            }

            public class RequestData
            {
                public string access_token { get; set; }
                public TokenData tokenData { get; set; }
                public CheckData checkData { get; set; }
            }

            public class Root
            {
                public RequestData requestData { get; set; }
            }

            public class TokenData
            {
                public Parameters parameters { get; set; }
                public string operationId { get; set; } = "createDocument";
                public int version { get; set; } = 1;
            }

            public class VatAmount
            {
                public decimal vatSum { get; set; }
                public int? vatPercent { get; set; }
            }
        }

        private class CreditPayRequest
        {
            public class CheckData
            {
                public int check_type { get; set; } = 31;
            }

            public class Data
            {
                public string cashier { get; set; }
                public string currency { get; set; } = "AZN";
                public string parentDocument { get; set; }
                public string creditContract { get; set; }
                public int paymentNumber { get; set; }
                public List<Item> items { get; set; }
                public decimal residue { get; set; }
                public decimal sum { get; set; }
                public decimal cashSum { get; set; }
                public decimal cashlessSum { get; set; }
                public decimal prepaymentSum { get; set; }
                public decimal creditSum { get; set; }
                public decimal bonusSum { get; set; }
                public decimal incomingSum { get; set; }
                public List<VatAmount> vatAmounts { get; set; }
            }

            public class Item
            {
                public string itemName { get; set; }
                public int itemCodeType { get; set; }
                public string itemCode { get; set; }
                public int itemQuantityType { get; set; }
                public decimal itemQuantity { get; set; }
                public decimal itemPrice { get; set; }
                public decimal itemSum { get; set; }
                public int itemVatPercent { get; set; }
            }

            public class Parameters
            {
                public string doc_type { get; set; } = "creditpay";
                public Data data { get; set; }
            }

            public class RequestData
            {
                public string access_token { get; set; }
                public TokenData tokenData { get; set; }
                public CheckData checkData { get; set; }
            }

            public class TokenData
            {
                public Parameters parameters { get; set; }
                public string operationId { get; set; } = "createDocument";
                public int version { get; set; } = 1;
            }

            public class VatAmount
            {
                public decimal vatSum { get; set; }
                public int vatPercent { get; set; }
            }

            public class Root
            {
                public RequestData requestData { get; set; }
            }

            public RequestData requestData { get; set; }
        }

        public class CreditSaleRefund
        {
            public class CheckData
            {
                public int check_type { get; set; } = 100;
            }
            public class Item
            {
                public string itemName { get; set; }
                public int itemCodeType { get; set; } = 0;
                public string itemCode { get; set; }
                public int itemQuantityType { get; set; }
                public decimal itemQuantity { get; set; }
                public decimal itemPrice { get; set; }
                public decimal itemSum { get; set; }
                public decimal itemVatPercent { get; set; }
                public decimal discount { get; set; } = 0;
                public decimal? itemMarginPrice { get; set; } = null;
                public decimal? itemMarginSum { get; set; } = null;
            }
            public class VatAmount
            {
                public int vatPercent { get; set; }
                public decimal vatSum { get; set; }
            }
            public class Data
            {
                public decimal bonusSum { get; set; }
                public decimal cashSum { get; set; }
                public string cashier { get; set; }
                public decimal cashlessSum { get; set; }
                public decimal creditSum { get; set; }
                public string currency { get; set; } = "AZN";
                public List<Item> items { get; set; }
                public string parentDocument { get; set; }
                public decimal prepaymentSum { get; set; }
                public string refund_document_number { get; set; }
                public string refund_short_document_id { get; set; }
                public decimal sum { get; set; }
                public List<VatAmount> vatAmounts { get; set; }
            }
            public class Parameters
            {
                public Data data { get; set; }
                public string doc_type { get; set; } = "money_back";
            }
            public class TokenData
            {
                public string operationId { get; set; } = "createDocument";
                public Parameters parameters { get; set; }
                public int version { get; set; } = 1;
            }
            public class RequestData
            {
                public string access_token { get; set; }
                public TokenData tokenData { get; set; }
                public CheckData checkData { get; set; }
            }
            public RequestData requestData { get; set; }
        }

        public class CreditPayRefundRequest
        {
            public class CheckData
            {
                public int check_type { get; set; } = 100;
            }

            public class Data
            {
                public decimal bonusSum { get; set; }
                public decimal cashSum { get; set; }
                public string cashier { get; set; }
                public decimal cashlessSum { get; set; }
                public decimal creditSum { get; set; }
                public string currency { get; set; } = "AZN";
                public string firstOperationAtUtc { get; set; }
                public int moneyBackType { get; set; } = 7;
                public List<Item> items { get; set; }
                //public string lastOperationAtUtc { get; set; }
                public string parentDocument { get; set; }
                public decimal prepaymentSum { get; set; }
                public string refund_document_number { get; set; }
                public string refund_short_document_id { get; set; }
                public decimal sum { get; set; }
                public List<VatAmount> vatAmounts { get; set; }
            }

            public class Item
            {
                public string itemName { get; set; }
                public int itemCodeType { get; set; }
                public string itemCode { get; set; }
                public int itemQuantityType { get; set; }
                public decimal itemQuantity { get; set; }
                public decimal itemPrice { get; set; }
                public decimal itemSum { get; set; }
                public decimal itemVatPercent { get; set; }
            }

            public class Parameters
            {
                public Data data { get; set; }
                public string doc_type { get; set; } = "money_back";
            }

            public class RequestData
            {
                public string access_token { get; set; }
                public TokenData tokenData { get; set; }
                public CheckData checkData { get; set; }
            }

            public class TokenData
            {
                public string operationId { get; set; } = "createDocument";
                public Parameters parameters { get; set; }
                public int version { get; set; } = 1;
            }

            public class VatAmount
            {
                public decimal vatPercent { get; set; }
                public decimal vatSum { get; set; }
            }

            public RequestData requestData { get; set; }
        }

        private class GetInfoRequest
        {
            public class CheckData
            {
                public int check_type { get; set; } = 41;
            }
            public class RequestData
            {
                public CheckData checkData { get; set; }
                public string access_token { get; set; }
            }
            public RequestData requestData { get; set; }
        }

        private class Item
        {
            public string itemName { get; set; }
            public int itemCodeType { get; set; } = 0;
            public string itemCode { get; set; }
            public int itemQuantityType { get; set; }
            public double itemQuantity { get; set; }
            public decimal itemPrice { get; set; }
            public decimal itemSum { get; set; }
            public decimal itemVatPercent { get; set; }
            public decimal discount { get; set; } = 0;
            public decimal? itemMarginPrice { get; set; } = null;
            public decimal? itemMarginSum { get; set; } = null;
        }

        private class VatAmount
        {
            public decimal vatSum { get; set; }
            public int? vatPercent { get; set; }
        }

        private class Data
        {
            public List<string> parents { get; set; } = null;
            public string cashier { get; set; }
            public string currency { get; set; } = "AZN";
            public List<Item> items { get; set; }
            public decimal sum { get; set; }
            public decimal cashSum { get; set; }
            public decimal cashlessSum { get; set; }
            public decimal prepaymentSum { get; set; } = 0;
            public decimal creditSum { get; set; } = 0;
            public decimal bonusSum { get; set; } = 0;
            public decimal incomingSum { get; set; }
            public string rrn { get; set; } = null;
            public string parentDocument { get; set; } = null;
            public string refund_short_document_id { get; set; } = null;
            public string refund_document_number { get; set; } = null;
            public List<VatAmount> vatAmounts { get; set; }
        }

        private class Parameters
        {
            public string doc_type { get; set; }
            public Data data { get; set; }
        }

        private class TokenData
        {
            public Parameters parameters { get; set; }
            public string operationId { get; set; } = "createDocument";
            public int version { get; set; } = 1;
        }

        private class CheckData
        {
            public int? payment_change { get; set; } = 0;
            public int check_type { get; set; } = 1;
        }

        private class RequestData
        {
            public string date_start { get; set; } = null;
            public string date_end { get; set; } = null;
            public string name { get; set; } = null;
            public string password { get; set; } = null;
            public string access_token { get; set; } = null;
            public string int_ref { get; set; } = "123456";
            public string fiscalId { get; set; } = null;
            public TokenData tokenData { get; set; }
            public CheckData checkData { get; set; }
        }

        private class ReceiptDetail
        {
            public int? t { get; set; } = null;
            public string k { get; set; } = null;
            public string v { get; set; }
        }

        private class RollbackRequest
        {
            public class CheckData
            {
                public short check_type { get; set; }
            }
            public RequestData requestData { get; set; }
            public class RequestData
            {
                public string access_token { get; set; }
                public CheckData checkData { get; set; }
                public string fiscalId { get; set; }
            }
        }

        private class RootObject
        {
            public RequestData requestData { get; set; }
            public List<ReceiptDetail> receiptDetails { get; set; }
        }

        #endregion [..Request Classes..]


        #region [..Response Classes..]

        public abstract class BaseResponse
        {
            public int code { get; set; }
            public string message { get; set; }
        }

        public class OmnitechResponse
        {
            public string requestJson { get; set; }
            public string responseJson { get; set; }
            public int code { get; set; }
            public string message { get; set; }
            public string access_token { get; set; }
            public string serial { get; set; }
            public bool shiftStatus { get; set; }
            public string desc { get; set; }
            public string shift_open_time { get; set; }
            public int document_number { get; set; }
            public string long_id { get; set; }
            public string short_id { get; set; }
            public int shift_document_number { get; set; }
            public OmnitechResponseData data { get; set; }
        }

        public class OmnitechResponseData
        {
            public string createdAtUtc { get; set; }
            public string shiftOpenAtUtc { get; set; }
            public string document_id { get; set; }
            public int firstDocNumber { get; set; }
            public int lastDocNumber { get; set; }
            public int reportNumber { get; set; }
        }

        public class GetInfoResponse : BaseResponse
        {
            public class Data
            {
                public string cashbox_factory_number { get; set; }
                public string cashbox_tax_number { get; set; }
                public string cashregister_factory_number { get; set; }
                public string cashregister_model { get; set; }
                public string company_name { get; set; }
                public string company_tax_number { get; set; }
                public string firmware_version { get; set; }
                public int last_doc_number { get; set; }
                public DateTime last_online_time { get; set; }
                public DateTime not_after { get; set; }
                public DateTime not_before { get; set; }
                public string object_address { get; set; }
                public string object_name { get; set; }
                public string object_tax_number { get; set; }
                public string qr_code_url { get; set; }
                public string state { get; set; }
            }
            public Data data { get; set; }
        }

        #endregion [..Response Classes..]
    }
}