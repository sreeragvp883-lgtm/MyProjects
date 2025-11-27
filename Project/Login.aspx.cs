using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Security;

namespace Project
{
    public partial class Login : System.Web.UI.Page
    {
        ConnectionClass obj=new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                DropDownList1.Items.Insert(0, "-select-");
            }
            
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string uid = "select Log_Id from Login where Username='" + TextBox1.Text + "' and Password='" + TextBox2.Text + "'";
            int id = Convert.ToInt32(obj.Fun_Scalar(uid));
            Session["user"] = id;

            string str = "select count(Reg_Id) from Login where Username='" + TextBox1.Text + "' and Password='" + TextBox2.Text + "'";
            string cid = obj.Fun_Scalar(str);
            if (cid == "1")
            {

                //string str1 = "select count(Reg_id) from Login where Username='" + TextBox1.Text + "' and Password='" + TextBox2.Text + "'";
                //string selid=obj.Fun_Scalar(str1);
                
                

                string str2 = "select Log_Type from Login where Username='" + TextBox1.Text + "' and Password='" + TextBox2.Text + "'";
                string logtype = obj.Fun_Scalar(str2);
               
                if (/*selid=="1" &&*/  logtype == "Admin")
                {
                    FormsAuthentication.RedirectFromLoginPage(logtype, false);
                    Response.Redirect("AdminHome.aspx");
                }
                else if (/*selid=="1" &&*/  logtype == "User")
                {
                    FormsAuthentication.RedirectFromLoginPage(logtype, false);
                    Response.Redirect("UserHome.aspx");
                }
                else
                {
                    Label1.Text = "Invalid Username or Password";
                    Label1.Visible = true;
                }

            }
            
        }

        protected void Button2_Click1(object sender, EventArgs e)
        {
            string sel = DropDownList1.SelectedItem.Text;
            if (sel == "Admin")
            {
                FormsAuthentication.RedirectFromLoginPage(sel, false);
                Response.Redirect("AdminReg.aspx");
            }
            else if (sel == "User")
            {
                FormsAuthentication.RedirectFromLoginPage(sel, false);
                Response.Redirect("UserReg.aspx");
            }
        }
    }
}