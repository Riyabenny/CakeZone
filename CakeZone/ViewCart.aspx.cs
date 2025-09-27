using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace CakeZone
{
    public partial class Cart : System.Web.UI.Page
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
            string str = "SELECT dbo.Product_tab.Pro_Id, dbo.Product_tab.Pro_image, dbo.Product_tab.Pro_name, dbo.Product_tab.Pro_price, dbo.Cart_tab.Cart_Id, dbo.Cart_tab.Quatity, dbo.Cart_tab.Sub_total FROM dbo.Product_tab INNER JOIN dbo.Cart_tab ON dbo.Product_tab.Pro_Id = dbo.Cart_tab.Pro_Id WHERE dbo.Cart_tab.User_Id='" + Session["userid"] + "' AND dbo.Cart_tab.Cart_status='0' ";
            DataSet ds = obj.Fn_DataSet(str);
            GridView1.DataSource = ds;
            GridView1.DataBind();

            int total = 0;
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    total = total + Convert.ToInt32(r["Sub_total"]);
                }
            }
            Label13.Text = "₹" + total.ToString();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(Session["userid"]);
            string sel = "select Cart_Id from Cart_tab where User_Id = " + Session["userid"] + " and Cart_status = 0";
            List<int> PID = new List<int>();
            SqlDataReader dr = obj.Fn_Reader(sel);
            while (dr.Read())
            {
                PID.Add(Convert.ToInt32(dr["Cart_Id"]));
            }

            decimal totalamount = 0;
            for (int i = 0; i < PID.Count; i++)
            {
                string s = "select * from Cart_tab where Cart_Id=" + PID[i];
                SqlDataReader dr1 = obj.Fn_Reader(s);

                int product_id = 0, userid = 0, quantity = 0, Subtotal = 0;
                while (dr1.Read())
                {
                    product_id = Convert.ToInt32(dr1["Pro_Id"]);
                    userid = Convert.ToInt32(dr1["User_Id"]);
                    quantity = Convert.ToInt32(dr1["Quatity"]);
                    Subtotal = Convert.ToInt32(dr1["Sub_total"]);
                    totalamount = totalamount + Subtotal;
                }
                    string ins = "insert into Order_tab values(" + userid + "," + product_id + "," + quantity + "," + Subtotal + ",GETDATE(),'Ordered')";
                    obj.Fn_NonQuery(ins);
                    string update = "update Cart_tab set Cart_status=1 where Cart_Id=" + PID[i];
                    obj.Fn_NonQuery(update);
                
            }
            string insert = "insert into Payment_tab values(" + userId + ",Getdate()," + totalamount + ",'Payment Pending' )";
            obj.Fn_NonQuery(insert);
            //LabelMessage.Visible = true;
            //LabelMessage.Text = "Order Successfully Completed; Payment Pending..";
            Response.Redirect("ViewBill.aspx");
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

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int cartId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
            string delete = "DELETE FROM Cart_tab WHERE Cart_Id = " + cartId;
            obj.Fn_Reader(delete);
            Bind_Grid();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int cartId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
            GridViewRow row = GridView1.Rows[e.RowIndex];

            TextBox Quantity = (TextBox)row.FindControl("TextBox3");
            int newQuantity = Convert.ToInt32(Quantity.Text);
            HiddenField hdnProductId = (HiddenField)row.FindControl("hdnProductID");
            int productId = Convert.ToInt32(hdnProductId.Value);

            if (newQuantity <= 0)
            {
                LabelMessage.Visible = true;
                LabelMessage.Text = "Please Enter the Item Quantity";
                return;
            }
            string stocksel = "SELECT Pro_stock, Pro_price FROM Product_tab WHERE Pro_Id=" + productId;
            SqlDataReader dr = obj.Fn_Reader(stocksel);
            int stock = 0, price = 0;
            while (dr.Read())
            {
                stock = Convert.ToInt32(dr["Pro_stock"]);
                price = Convert.ToInt32(dr["Pro_price"]);
            }
            
            while (newQuantity > stock)
            {
                LabelMessage.Visible = true;
                LabelMessage.Text = "Item Out of Stock";
                return;
            }
            int subtotal = newQuantity * price;

            string updateQuery = "UPDATE Cart_tab SET Quatity = " + newQuantity + ", Sub_total = " + subtotal + " WHERE Cart_Id = " + cartId;
            obj.Fn_Reader(updateQuery);

            GridView1.EditIndex = -1;
            LabelMessage.Visible = false;
            Bind_Grid();
        }
    }
}

