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
    public partial class ViewAllProducts : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDataList();
            }
        }
        private void BindDataList()
        {
            string sele = "Select * from Product_tab where Cat_Id='"+ Session["Cat_Id"] + "'";
            DataTable dt = obj.Fn_Datatable(sele);

            if (dt.Rows.Count == 0)
            {
                Label5.Text = "No products found for the selected category.";
                DataList1.Visible = true;
            }
            else
            {
                DataList1.Visible = true;
                DataList1.DataSource = dt;
                DataList1.DataBind();
            }
        }
        protected void ImageButton1_Command(object sender, CommandEventArgs e)
        {
            int proid = Convert.ToInt32(e.CommandArgument);
            Session["Pro_Id"] = proid;
            Response.Redirect("ViewSelectedProduct.aspx");
        }
    }
}