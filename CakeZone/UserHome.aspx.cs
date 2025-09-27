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
    public partial class UserHome : System.Web.UI.Page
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
            string sele = "Select * from Category_tab";

            DataTable dt = obj.Fn_Datatable(sele);
            DataList1.DataSource = dt;
            DataList1.DataBind();

        }

        protected void ImageButton1_Command(object sender, CommandEventArgs e)
        {
            int catid = Convert.ToInt32(e.CommandArgument);
            Session["Cat_Id"] = catid;
            Response.Redirect("ViewAllProducts.aspx");
        }
    }
}