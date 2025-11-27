using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project
{
    public partial class Category : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string p = "~/Cat/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(p));
            string insert = "insert into Category values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + p + "','Available')";
            int ins = obj.Fun_NonQuery(insert);
            if (ins == 1)
            {
                Label1.Text = "Successfully Inserted";
                Label1.Visible = true;
            }
        }
    }
}