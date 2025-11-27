using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;

namespace Project
{
    public partial class AdminFeedback : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }
        public void BindGrid()
        {
            string f = " SELECT dbo.FeedbackTab.Feedback_Id, dbo.FeedbackTab.User_Id, dbo.FeedbackTab.Feedback_Message FROM  dbo.FeedbackTab INNER JOIN dbo.Login ON dbo.FeedbackTab.User_Id = dbo.Login.Log_Id where FeedbackTab.Feedback_Status ='Sent'";
            DataSet ds = obj.Fn_DataSet(f);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

      

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            TextBox1.Visible = true;
            BindGrid();

            
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;

            string select,sel, n="", g="", tn="", tg="", b="";
            select = "SELECT dbo.Login.Log_Id,dbo.AdminReg.Admin_Name,dbo.AdminReg.Admin_Email FROM dbo.Login INNER JOIN dbo.AdminReg ON dbo.Login.Reg_Id = dbo.AdminReg.Admin_Id where Log_Id="+Session["user"]+"";
            SqlDataReader dr = obj.Fn_Reader(select);
            while (dr.Read())
            {
                n = dr["Admin_Name"].ToString();
                g = dr["Admin_Email"].ToString();
            }
            string getid = "select User_Id from FeedbackTab where Feedback_Id=" + GridView1.DataKeys[i].Value + "";
            int id = Convert.ToInt32(obj.Fun_Scalar(getid));

            sel = "SELECT dbo.Login.Log_Id, dbo.UserReg.User_Name, dbo.UserReg.User_Email FROM     dbo.UserReg INNER JOIN dbo.Login ON dbo.UserReg.User_Reg = dbo.Login.Reg_Id where Log_Id=" + id + "";
            SqlDataReader dr1 = obj.Fn_Reader(sel);
            while (dr1.Read())
            {
                tn = dr1["User_Name"].ToString();
                tg = dr1["User_Email"].ToString();
            }

            b = TextBox1.Text;

            SendEmail2(n, g, "Sree@2004", tn, tg, "Reply", b);


            string update = "update FeedbackTab set Feedback_Reply=" + b + " where Feedback_Id="+ GridView1.DataKeys[i].Value + "";

            GridView1.EditIndex = -1;
            BindGrid();

        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            BindGrid();

        }

        public static void SendEmail2(string yourName, string yourGmailUserName, string yourGmailPassword, string toName, string toEmail, string subject, string body)

        {
            string to = toEmail; //To address    
            string from = yourGmailUserName; //From address    
            MailMessage message = new MailMessage(from, to);

            string mailbody = body;
            message.Subject = subject;
            message.Body = mailbody;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            SmtpClient client = new SmtpClient("smtp.gmail.com", 587); //Gmail smtp    
            System.Net.NetworkCredential basicCredential1 = new
            System.Net.NetworkCredential(yourGmailUserName, yourGmailPassword);
            client.EnableSsl = true;
            client.UseDefaultCredentials = true;
            client.Credentials = basicCredential1;
            try
            {
                client.Send(message);
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }
       




    }
}
