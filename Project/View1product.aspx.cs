using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace Project
{
    public partial class View1product : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string s = "select * from Product where Product_id=" + Session["pid"] + "";
                DataSet ds = obj.Fn_DataSet(s);
                DataList1.DataSource = ds;
                DataList1.DataBind();
                string st = "select Product_Stock from Product where Product_id=" + Session["pid"] + "";
                int stock = Convert.ToInt32(obj.Fun_Scalar(st));
    
                for (int i = 1; i <=stock; i++)
                {
                    ArrayList items =new ArrayList();
                    items.Add(i);
                    foreach(object item in items)
                    {
                        DropDownList1.Items.Add(new ListItem(item.ToString()));
                    }
                }
            }
            
            
        }

        protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int getid = Convert.ToInt32(e.CommandArgument);
            Session["id"] = getid;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserHome.aspx");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string st = "select Product_Stock from Product where Product_id=" + Session["pid"] + "";
            int sto = Convert.ToInt32(obj.Fun_Scalar(st));
            if (sto > 0)
            {
                int i = Convert.ToInt32(DropDownList1.SelectedItem.Value);
                string price = "select Product_Price from Product where Product_id=" + Session["pid"] + "";
                int amount = Convert.ToInt32(obj.Fun_Scalar(price));
                int total = i * amount;
                string insert = "insert into CartTable values(" + Session["user"] + "," + Session["pid"] + "," + i + "," + total + ",1)";
                int j = obj.Fun_NonQuery(insert);

                Label3.Text = "Inserted";
                Label3.Visible = true;
            }
            else
            {
                Label3.Text = "Not Available";
                Label3.Visible = true;
            }

            
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string c = "select Cart_Id from CartTable where User_Id=" + Session["user"] + "";
            int cid = Convert.ToInt32(obj.Fun_Scalar(c));
            Session["cid"] = cid;

            Response.Redirect("Cart.aspx");
        }
    }
}