using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

namespace CakeZone
{
    public partial class ProductEdit : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }
        public void BindGrid()
        {
            string s = "Select * from Product_tab";
            GridView1.DataSource = obj.Fn_DataSet(s);
            GridView1.DataBind();
        }
        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            BindGrid();
        }
        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            BindGrid();
        }
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int get_id = Convert.ToInt32(GridView1.DataKeys[i].Value);
            //TextBox txtdesc = (TextBox)GridView1.Rows[i].Cells[5].Controls[0];
            TextBox txtdesc = (TextBox)GridView1.Rows[i].FindControl("TextBox1");
            DropDownList ddlstatus = (DropDownList)GridView1.Rows[i].FindControl("DropDownList1");
            FileUpload newimg = (FileUpload)GridView1.Rows[i].FindControl("FileUpload1");
            string p = "";
            if (newimg.HasFile)
            {
                p = "~/Photo/" + newimg.FileName;
                newimg.SaveAs(MapPath(p));
            }
            else
            {
                string oldimg = "select Pro_image from Product_tab where Pro_Id=" + get_id + "";
                DataSet ds = obj.Fn_DataSet(oldimg);
                p = ds.Tables[0].Rows[0]["Pro_image"].ToString();
            }

            string str = "update Product_tab set Pro_image='" + p + "',Pro_description='" + txtdesc.Text + "',Pro_status='" + ddlstatus.SelectedItem.Text + "'where Pro_Id=" + get_id + "";
            obj.Fn_NonQuery(str);
            GridView1.EditIndex = -1;
            BindGrid();
        }
    }
}