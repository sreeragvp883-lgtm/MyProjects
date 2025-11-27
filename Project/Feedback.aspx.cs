using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project
{
    public partial class Feedback : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string a = "";
            string f="insert into FeedbackTab values("+Session["user"]+",'"+TextBox1.Text+"','"+a+"','Sent')";
            obj.Fun_NonQuery(f);

            Label1.Text = "Thank You";
            Label1.Visible = true;
        }
    }
}