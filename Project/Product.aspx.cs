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
    public partial class Product : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string sel = "select Category_Id,Category_Name from Category";
                DataSet ds = obj.Fn_DataSet(sel);
                DropDownList2.DataSource = ds;
                DropDownList2.DataTextField = "Category_Name";
                DropDownList2.DataValueField = "Category_Id";
                DropDownList2.DataBind();
                DropDownList2.Items.Insert(0, "-select-");
            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string p = "~/Product/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(p));
            string v = DropDownList2.SelectedItem.Value;
            
            string insert = "insert into Product values("+v+",'" + TextBox4.Text + "'," + TextBox5.Text + ",'" + p + "','" + TextBox6.Text + "',"+TextBox7.Text+",'Available')";
            int i = obj.Fun_NonQuery(insert);
            if (i == 1)
            {
                Label1.Text = "Inserted";
                Label1.Visible = true;
            }
            else
            {
                Label1.Text = "Error";
                Label1.Visible = true;
            }
        }
    }
}