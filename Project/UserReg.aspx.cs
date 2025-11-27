using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project
{
    public partial class UserReg : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string sel = "select max(Reg_Id) from Login";
            string maxregid = obj.Fun_Scalar(sel);
            int reg_id = 0;
            if (maxregid == "")
            {
                reg_id = 1;
            }
            else
            {
                int newregid = Convert.ToInt32(maxregid);
                reg_id = newregid + 1;
            }

            string insert = "insert into UserReg values(" + reg_id + ",'" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "'," + TextBox4.Text + "," + TextBox5.Text + ",'Active')";
            int i = obj.Fun_NonQuery(insert);
            if (i == 1) 
            {
                string inslog = "insert into Login values(" + reg_id + ",'" + TextBox6.Text + "','" + TextBox7.Text + "','User')";
                int j = obj.Fun_NonQuery(inslog);
                if (i == 1 && j==1)
                {
                    Label1.Text = "Succesfully Registered";
                    Label1.Visible = true;
                }
                else
                {
                    Label1.Text = "Invalid Entry";
                    Label1.Visible = true;
                }
            }
        }
    }
}