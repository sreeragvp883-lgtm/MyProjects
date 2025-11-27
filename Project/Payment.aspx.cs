using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace Project
{
    public partial class Payment : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string bill = "select * from BillTab where User_Id=" + Session["user"] + " and Status='Not paid'";
                DataSet ds = obj.Fn_DataSet(bill);
                GridView1.DataSource = ds;
                GridView1.DataBind();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string s = "select Acc_No from Account_Table where User_Id=" + Session["user"] + "";
            int select = Convert.ToInt32(obj.Fun_Scalar(s));
            string g = "select SUM(Grandtotal) from BillTab where User_Id=" + Session["user"] + " and Status='Not paid'";
            int gtotal = Convert.ToInt32(obj.Fun_Scalar(g));
            WCF.ServiceClient ob = new WCF.ServiceClient();
            string bal = ob.Bal_Check(select);
            int b = Convert.ToInt32(bal);
            if (b > gtotal)
            {
                int balance = b - gtotal;
                string a = ob.Update_Bal(select, balance);

                string up = "update OrderTable set Order_Status='Paid' where User_Id=" + Session["user"] + "";
                obj.Fun_NonQuery(up);
                string bt = "update BillTab set Status='Paid' where User_Id=" + Session["user"] + "";
                obj.Fun_NonQuery(bt);

                string p = "select Product_Id from OrderTable where User_Id=" + Session["user"] + " and Order_Status='Paid'";
                SqlDataReader dr = obj.Fn_Reader(p);
                List<int> lstpdid = new List<int>();
                while (dr.Read())
                {
                    lstpdid.Add(Convert.ToInt32(dr["Product_Id"]));
                }
                foreach(int i in lstpdid)
                {
                    string st = "select Product_Stock from Product where Product_id=" + i + "";
                    int stock = Convert.ToInt32(obj.Fun_Scalar(st));

                    string q = "select Quantity from OrderTable where Product_Id=" + i + " and Order_Status='Paid'";
                    int qua = Convert.ToInt32(obj.Fun_Scalar(q));

                    int ns = stock - qua;
                    string upd = "update Product set Product_Stock=" + ns + " where Product_id=" + i + "";
                    obj.Fun_NonQuery(upd);
                }
                

                Label1.Text = "Payment Successful";
                Label1.Visible = true;
            }
            else
            {
                Label1.Text = "Insufficient Balance";
                Label1.Visible = true;
            }
        }
    }
}