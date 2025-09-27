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
    public partial class ViewSelectedProduct : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string sele = "Select Pro_image,Pro_name,Pro_price,Pro_description,Pro_status,Pro_stock from Product_tab where Pro_Id='"+Session["Pro_Id"]+"'";

                SqlDataReader dr = obj.Fn_Reader(sele);
                while (dr.Read())
                {
                    Image1.ImageUrl = dr["Pro_image"].ToString();
                    Label1.Text = dr["Pro_name"].ToString();
                    Label2.Text = dr["Pro_price"].ToString();
                    Label3.Text = dr["Pro_description"].ToString();
                    Label4.Text = dr["Pro_status"].ToString();

                    int stock = Convert.ToInt32(dr["Pro_stock"]);
                    DropDownList1.Items.Clear();

                    if (stock > 0)
                    {
                        for (int i = 1; i <= stock; i++)
                        {
                            DropDownList1.Items.Add(i.ToString());
                        }
                    }
                    else
                    {
                        DropDownList1.Items.Add("Out of Stock");
                        DropDownList1.Enabled = false;
                        Button1.Enabled = false;
                    }
                }
            }

        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            string sel = "select max(Cart_Id) from Cart_tab";
            string maxid = obj.Fn_Scalar(sel);

            int cartid;
            if (string.IsNullOrEmpty(maxid))
            {
                cartid = 1;
            }
            else
            {
                int max = Convert.ToInt32(maxid);
                cartid = max + 1;
            }
            Session["Cart_Id"] = cartid;

            decimal price = Convert.ToDecimal(Label2.Text);
            int quantity = Convert.ToInt32(DropDownList1.SelectedItem.Text);
            decimal subtotal = price * quantity;

            string s = "insert into Cart_tab values('" + Session["Cart_Id"] + "','" + Session["userid"] + "','" + Session["Pro_Id"] + "'," + quantity + ","+subtotal+",'0')";
            obj.Fn_NonQuery(s);
            Label6.Visible = true;
            Label6.Text = "Item Added to Cart";
        
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserHome.aspx");
        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewCart.aspx");
        }
    }
}
