using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace CakeZone
{
    public partial class CategoryAdd : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string p = "~/Photos/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(p));

            string ins = "insert into Category_tab values('" + TextBox1.Text + "','" + p + "','" + TextBox2.Text + "','" + DropDownList1.SelectedItem.Value + "')";
            int i = obj.Fn_NonQuery(ins);
            if (i == 1)
            {
                Label1.Visible = true;
                Label1.Text = "A new Category Item Added successfully";
            }
            else
            {
                Label1.Visible = true;
                Label1.Text = "Category Item not added.";
            }
        }
    }
}