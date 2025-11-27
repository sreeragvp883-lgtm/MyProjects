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
    public partial class Products : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string s = "select * from Product where Catogery_Id=" + Session["cid"] + "";
                DataSet ds = obj.Fn_DataSet(s);
                DataList1.DataSource = ds;
                DataList1.DataBind();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int i=0;
            Session["qua"] = i;
            string price = "select Product_Price from Product where Product_id=" + Session["pid"] + "";
            int amount = Convert.ToInt32(obj.Fun_Scalar(price));
            int total = i * amount;
            string insert = "insert into CartTable values(" + Session["user"] + "," + Session["pid"] + "," + Session["qua"] + "," + total + ",1)";
            int j = obj.Fun_NonQuery(insert);
        }

        protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int getid = Convert.ToInt32(e.CommandArgument);
            Session["pid"] = getid;
            Response.Redirect("View1product.aspx");

            
        }
    }
}