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
    public partial class ViewBill : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int userId = Convert.ToInt32(Session["userid"]);
                string s = "SELECT u.User_name,u.User_email,u.User_address,u.User_phone,p.Payment_Date,p.GrandTotal FROM Payment_tab p JOIN User_Reg_tab u ON p.User_Id=u.User_Id WHERE p.User_Id=" + Session["userid"] + " ";
                SqlDataReader dr = obj.Fn_Reader(s);
                while (dr.Read())
                {
                    Label7.Text = dr["User_name"].ToString();
                    Label8.Text = dr["User_email"].ToString();
                    Label9.Text = dr["User_address"].ToString();
                    Label10.Text = dr["User_phone"].ToString();
                    Label14.Text = Convert.ToDateTime(dr["Payment_Date"]).ToString("dd-MM-yyyy");
                    Label13.Text = "5287001";

                    //Label17.Text = dr["GrandTotal"].ToString();

                }
                bind_grid();
            }
        }
        public void bind_grid()
        {
            decimal totalamount = 0;
            int userId = Convert.ToInt32(Session["userid"]);
            string Sel = "SELECT p.Pro_name,o.Quatity,o.Sub_total FROM Order_tab o JOIN Product_tab p ON o.Pro_Id=p.Pro_Id WHERE o.User_Id="+ userId + " and o.Order_status='Ordered'";
            DataSet ds = obj.Fn_DataSet(Sel);
            GridView1.DataSource = ds;
            GridView1.DataBind();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                if (row["Sub_total"] != DBNull.Value)
                {
                    totalamount += Convert.ToDecimal(row["Sub_total"]);
                }
            }

            // Display grand total
            Label17.Text = "₹" + totalamount.ToString("0.00");
            Session["GrandTotal"] = totalamount;
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("Payment.aspx");
        }
    }
}