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
    public partial class Cart : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {
           if(!IsPostBack)
            {
                Bind_Grid();
                TextBox1.Text = DateTime.Now.ToString("yyyy-MM-dd").ToString();
            }
        }

        public void Bind_Grid()
        {
            string s = "SELECT Product.Product_Name,Product_Price,CartTable.* FROM Product INNER JOIN CartTable ON Product.Product_id=CartTable.Product_Id where CartTable.User_Id=" + Session["user"] + " and CartTable.Status=1 ";
            DataSet ds = obj.Fn_DataSet(s);
            GridView1.DataSource = ds;
            GridView1.DataBind();

        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            string t = TextBox1.Text;
            DateTime sd = Convert.ToDateTime(t);
            string date = sd.ToShortDateString();

            string p = "select Product_Id from CartTable where User_Id=" + Session["user"] + " and Status=1";
            SqlDataReader dr = obj.Fn_Reader(p);
            List<int> lstpdid = new List<int>();
            while(dr.Read())
            {
                lstpdid.Add(Convert.ToInt32( dr["Product_Id"]));
            }
            foreach(int i in lstpdid)
            {
                int qua = 0, subtotal = 0;
                string c = "select * from CartTable where Product_Id="+i+" and User_Id=" + Session["user"] + " and Status=1";
                SqlDataReader dr1 = obj.Fn_Reader(c);               
                while (dr1.Read())
                {
                    qua = Convert.ToInt32(dr1["Quantity"]);
                    subtotal = Convert.ToInt32(dr1["Subtotal"]);
                }
                string insert = "insert into OrderTable values(" + Session["user"] + "," + i + "," + qua + "," + subtotal + ",'Order','"+date+"')";
                obj.Fun_NonQuery(insert);
                string insert1 = "update CartTable set Status=0 where Product_Id="+i+" and User_Id=" + Session["user"] + "";
                obj.Fun_NonQuery(insert1);
            }
            string b = "select SUM(Subtotal) from OrderTable where User_Id=" + Session["user"] + " and Order_Status='Order'";
            int gt = Convert.ToInt32(obj.Fun_Scalar(b));
            string ins = "insert into BillTab values(" + Session["user"] + "," + gt + ",'Not paid')";
            obj.Fun_NonQuery(ins);

            Response.Redirect("Payment.aspx");
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            Bind_Grid();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            Bind_Grid();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {

            string p = "select Product_Id from CartTable where User_Id=" + Session["user"] + " and Status=1";
            int pid = Convert.ToInt32(obj.Fun_Scalar(p));
            string pr = "select Product_Price from Product where Product_Id=" + pid + " ";
            int subtotal = Convert.ToInt32(obj.Fun_Scalar(pr));
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            TextBox txtquantity = (TextBox)GridView1.Rows[i].Cells[7].Controls[0];
            string tl = txtquantity.Text;
            int t = Convert.ToInt32(tl);
            int txttotal = t * subtotal; ;
            string upd = "update CartTable set Quantity='" + txtquantity.Text + "',Subtotal=" + txttotal + " where Cart_Id=" + getid + "";
            obj.Fun_NonQuery(upd);
            
           

            GridView1.EditIndex = -1;
            Bind_Grid();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            string del = "delete from CartTable where Cart_Id=" + getid + "";
            obj.Fun_NonQuery(del);
            Bind_Grid();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserHome.aspx");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect("Payment.aspx");
        }
    }
}