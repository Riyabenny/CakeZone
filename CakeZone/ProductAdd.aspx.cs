using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace CakeZone
{
    public partial class ProductAdd : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string sel = "select Cat_Id,Cat_name from Category_tab";
                DropDownList1.DataSource = obj.Fn_DataSet(sel);
                DropDownList1.DataTextField = "Cat_name";
                DropDownList1.DataValueField = "Cat_Id";
                DropDownList1.DataBind();
                DropDownList1.Items.Insert(0, "-Select-");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string p = "~/Photos/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(p));

            string ins = "insert into Product_tab values('" + DropDownList1.SelectedItem.Value + "','" + TextBox1.Text + "'," + TextBox3.Text + ",'" + p + "','" + TextBox2.Text + "','" + DropDownList2.SelectedItem.Value + "'," + TextBox4.Text + ")";
            int i = obj.Fn_NonQuery(ins);

            if (i == 1)
            {
                Label1.Visible = true;
                Label1.Text = "A new Product Item Added";
            }
            else
            {
                Label1.Visible = true;
                Label1.Text = "Product Item not added.";
            }
        }
    }
}