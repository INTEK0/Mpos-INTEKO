using DevExpress.Utils.Html;
using DevExpress.XtraEditors;
using System;
using System.Windows.Forms;
using static WindowsFormsApp2.Helpers.Enums;

namespace WindowsFormsApp2.Helpers.Messages
{
    public static class ReadyMessages
    {

        #region [...SUCCESS MESSAGES...]

        public static void SUCCESS_OPEN_SHIFT_MESSAGE()
        {
            XtraMessageBox.Show(CommonData.SUCCESS_OPEN_SHIFT, nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void SUCCESS_SHIFT_STATUS_MESSAGE(string message = null)
        {
            if (message == null)
            {
                XtraMessageBox.Show($"{CommonData.SUCCESS_SHIFT_STATUS}", nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                XtraMessageBox.Show($"{CommonData.SUCCESS_SHIFT_STATUS}\n\nNövbənin açılma tarixi:  {message}", nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public static void SUCCESS_CLOSE_SHIFT_MESSAGE()
        {
            XtraMessageBox.Show(CommonData.SUCCESS_CLOSE_SHIFT, nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void SUCCESS_X_REPORT_MESSAGE()
        {
            XtraMessageBox.Show(CommonData.SUCCESS_X_REPORT, nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void SUCCESS_LAST_DOCUMENT_MESSAGE()
        {
            XtraMessageBox.Show(CommonData.SUCCESS_LAST_DOCUMENT, nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void SUCCESS_SALES_MESSAGE()
        {
            XtraMessageBox.Show(CommonData.SUCCESS_SALES, nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void SUCCESS_ADVANCE_SALES_MESSAGE()
        {
            XtraMessageBox.Show(CommonData.SUCCESS_ADVANCE_SALES, nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void SUCCESS_RETURN_SALES_MESSAGE()
        {
            XtraMessageBox.Show(CommonData.SUCCESS_RETURN_SALES, nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void SUCCESS_ROLLBACK_SALES_MESSAGE()
        {
            XtraMessageBox.Show(CommonData.SUCCESS_ROLLBACK_SALES, nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void SUCCESS_CREDIT_SALES_MESSAGE()
        {
            XtraMessageBox.Show(CommonData.SUCCESS_CREDIT_SALES, nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void SUCCES_CREDIT_PAYMENT_MESSAGE()
        {
            XtraMessageBox.Show(CommonData.SUCCESS_CREDIT_PAYMENT, nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void SUCCES_PERİODİC_Z_REPORT_MESSAGE()
        {
            XtraMessageBox.Show(CommonData.SUCCES_PERİODİC_Z_REPORT, nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void SUCCESS_DEFAULT_MESSAGE(string message)
        {
            XtraMessageBox.Show(message, nameof(HeaderMessage.Mesaj), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion [...SUCCESS MESSAGES...]



        #region [...ERROR MESSAGES...]
        public static void ERROR_BANK_MESSAGE(string message = null)
        {
            XtraMessageBox.Show($"{ErrorMessages.ERROR_BANK}\n\n{message}", nameof(HeaderMessage.Xəta), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ERROR_SERVER_CONNECTION_MESSAGE(string exception = null)
        {
            XtraMessageBox.Show($"{ErrorMessages.ERROR_CONNECTION_SERVER}\n\n{exception}", nameof(HeaderMessage.Xəta), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ERROR_LOGIN_MESSAGE(string exception)
        {
            XtraMessageBox.Show($"{ErrorMessages.ERROR_LOGIN}\n\n{exception}", nameof(HeaderMessage.Xəta), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ERROR_X_REPORT_MESSAGE(string message)
        {
            XtraMessageBox.Show($"{ErrorMessages.ERROR_X_REPORT} \n\n Xəta mesajı: {message}", nameof(HeaderMessage.Xəta), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ERROR_LAST_DOCUMENT_MESSAGE(string message)
        {
            XtraMessageBox.Show(message, nameof(HeaderMessage.Xəta), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ERROR_SALES_MESSAGE(string exception)
        {
            XtraMessageBox.Show($"{ErrorMessages.ERROR_SALES}\n\n{exception}", nameof(HeaderMessage.Xəta), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ERROR_CREDIT_SALES_MESSAGE(string exception)
        {
            XtraMessageBox.Show($"{ErrorMessages.ERROR_CREDIT_SALES}\n\n{exception}", nameof(HeaderMessage.Xəta), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ERROR_RETURN_SALES_MESSAGE(string exception)
        {
            XtraMessageBox.Show($"{ErrorMessages.RETURN_SALES}\n\n{exception}", nameof(HeaderMessage.Xəta), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ERROR_OPENSHIFT_MESSAGE(string exception)
        {
            XtraMessageBox.Show($"{ErrorMessages.ERROR_OPENSHIFT}\n\n{exception}", nameof(HeaderMessage.Xəta), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ERROR_DATALOAD_MESSAGE(string exception)
        {
            XtraMessageBox.Show($"{exception}", nameof(HeaderMessage.Xəta), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ERROR_DEFAULT_MESSAGE(string exception)
        {
            XtraMessageBox.Show($"{exception}", nameof(HeaderMessage.Xəta), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ERROR_DATETIME_MESSAGE(string exception = null)
        {
            XtraMessageBox.Show($"{ErrorMessages.ERROR_DATETIME}\n\n{exception}", nameof(HeaderMessage.Xəta), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion [...ERROR MESSAGES...]



        #region [...WARNING MESSAGES...]

        public static void WARNING_DEFAULT_MESSAGE(string message)
        {
            XtraMessageBox.Show(message, nameof(HeaderMessage.Bildiriş), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        #endregion [...WARNING MESSAGES...]


        private static readonly string css = @"
body{
	padding: 15px;
	font-size: 12pt;
	font-family: 'Nunito';
	text-align: center;
}
.frame{
	color: @ControlText;
	background-color: @White;
	border: 1px solid @Black/0.2;
	border-radius: 10px;
	box-shadow: 0px 5px 10px 0px rgba(0, 0, 0, 0.2);
}
.content {
	padding: 15px;
}
.text {
	padding: 10px;
	text-align: left;
}
.caption {
	font-size: 15pt;
	font-family: 'Nunito';
}
.message {
	white-space: pre;
}
.buttons {
	background-color: @Control;
	padding: 20px;
	display: flex;
	flex-direction: row;
	justify-content: center;
	border-top: 1px solid @Black/0.1;
	border-radius: 0px 0px 10px 10px;
}
.button {
	color: @WindowText;
	background-color: @White;
	min-width: 80px;
	margin: 0px 5px;
	padding: 5px;
    border: 1px solid @Black/0.15;
    border-radius: 5px;
}
.button:hover {
	background-color: @Black/0.1;
}
.button:focus {
	background-color: @HighlightAlternate;
	border: 1px solid @HighlightAlternate;
	color: @White;
}";

        public static XtraMessageBoxArgs DialogResultYesNo(string message, string caption = "Bildiriş")
        {
            HtmlTemplateCollection templates = new HtmlTemplateCollection();

            string html = @"<div class=""frame"" id=""frame"">
	<div class=""content"">
	    <div class=""text caption"">${Caption}</div>
		<div id=""content"">
		   	<div class=""text message"">${MessageText}</div>
		</div>
	</div>
	<div class=""buttons"">
		<div class=""button"" tabindex=""1"" id=""dialogresult-yes"">Bəli</div>
    	<div class=""button"" tabindex=""2"" id=""dialogresult-no"">Xeyr</div>
    </div>
</div>";


            HtmlTemplate template = new HtmlTemplate
            {
                Template = html,
                Styles = css
            };


            templates.Add(template);


            XtraMessageBoxArgs args = GetMessageArgs();
            args.HtmlTemplate.Assign(templates[0]);
            args.Caption = caption;
            args.Text = message;
            args.DefaultButtonIndex = 0;
            return args;
        }

        private static XtraMessageBoxArgs GetMessageArgs()
        {
            XtraMessageBoxArgs args = new XtraMessageBoxArgs();
            //args.Caption = "Xəbərdarlıq";
            //args.Text = "Verilənlər bazasının ehtiyat nüsxəsi saxlanılsınmı ?";
            //args.ImageOptions.SvgImage = SvgImage;
            return args;
        }
    }
}
