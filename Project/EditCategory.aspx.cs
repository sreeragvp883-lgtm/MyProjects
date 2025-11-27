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
    public partial class EditCategory : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind_Grid();
            }
        }

        public void Bind_Grid()
        {
            string s = "select * from Category";
            DataSet ds = obj.Fn_DataSet(s);
            GridView1.DataSource = ds;
            GridView1.DataBind();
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
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            TextBox txtname = (TextBox)GridView1.Rows[i].Cells[3].Controls[0];
            TextBox txtdiscripton = (TextBox)GridView1.Rows[i].Cells[4].Controls[0];
            TextBox txtstatus = (TextBox)GridView1.Rows[i].Cells[6].Controls[0];
            string upd = "update Category set Category_Name='" + txtname.Text + "',Category_Discription='" + txtdiscripton.Text + "',Category_Status='"+txtstatus.Text+"' where Category_Id=" + getid + "";
            obj.Fun_NonQuery(upd);

            GridView1.EditIndex = -1;
            Bind_Grid();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            string del = "delete from Category where Category_Id=" + getid + "";
            obj.Fun_NonQuery(del);
            Bind_Grid();
        }
    }
}