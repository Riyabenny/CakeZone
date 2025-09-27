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
    public partial class Payment : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();
        PaymentServicee.ServiceClient obj1 = new PaymentServicee.ServiceClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PanelDetails.Visible = false;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            PanelDetails.Visible = true;
        }

        protected void Button4_Click(object sender, EventArgs e)
        {

            int userid = Convert.ToInt32(Session["userid"]);
            decimal GrandTotal = Convert.ToDecimal(Session["GrandTotal"]);
            string Accnumber = Convert.ToString(Session["Accnumber"]);

                     
            string Check = "select count(Acc_number) from Account_tab where Acc_number=" + Session["Accnumber"] + " and User_Id=" + Session["userid"] + "";
            string c = obj.Fn_Scalar(Check);
            
            if (c == "1")
            {
                string result = obj1.Payment( Accnumber, GrandTotal, userid);

                decimal Acc_balance = obj1.GetBalance(Accnumber);
                TextBox6.Text = Acc_balance.ToString();

                Label8.Visible = true;
                Label8.Text = result;
                //To Update product Stock
                if (result== "Payment done Successfully")
                {
                    string s = "select Pro_Id,Quatity from Order_tab where Order_status='Paid' and User_Id=" + Session["userid"] + "";
                    List<int> PID = new List<int>();

                    SqlDataReader dr = obj.Fn_Reader(s);
                    while (dr.Read())
                    {
                        PID.Add(Convert.ToInt32(dr["Pro_Id"]));
                    }
                    for (int i = 0; i < PID.Count; i++)
                    {
                        string Stock = "select Pro_stock from Product_tab where Pro_Id=" + PID[i];
                        string Quantity = "select Quatity from Order_tab where Pro_Id=" + PID[i];
                        int currentStock = Convert.ToInt32(obj.Fn_Scalar(Stock));
                        int orderedQuantity = Convert.ToInt32(obj.Fn_Scalar(Quantity));
                        int updatedstock = currentStock - orderedQuantity;

                        string update = "update Product_tab set Pro_stock=" + updatedstock + " where Pro_Id=" + PID[i];
                        obj.Fn_NonQuery(update);
                    }
                }
            }
            else
            {
                Label7.Text = "Enter your Account details!";
            }
        }


        protected void insertbankdetails_Click(object sender, EventArgs e)
        {

            int userid = Convert.ToInt32(Session["userid"]);
            string str = "select count(Acc_Id) from Account_tab where User_Id=" + userid ;

            string s = obj.Fn_Scalar(str);
            if (s == "1")
            {
                Label7.Visible = true;
                Label7.Text = "Account details already exist!";
                Session["Accnumber"] = Convert.ToString(TextBox5.Text);

            }
            else
            {
                string ins = "insert into Account_tab values(" + Session["userid"] + ",'" + TextBox4.Text + "'," + TextBox5.Text + "," + TextBox6.Text + ",'" + DropDownList1.SelectedItem.Text + "','Open' )";
                int i = obj.Fn_NonQuery(ins);
                if (i == 1)
                {
                    Label7.Visible = true;
                    Label7.Text = "Account details Inserted";
                    Session["Accnumber"] = Convert.ToString(TextBox5.Text);
                }
                else
                {
                    Label7.Visible = true;
                    Label7.Text = "Account details Failed to Insert";
                }
            }
        }
    }
}