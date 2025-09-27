using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace CakeZone
{
    public partial class UserReg : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string sel = "select max(Reg_Id) from Login_tab";
            string maxregid = obj.Fn_Scalar(sel);
            int reg_id = 0;
            if (maxregid == "")
            {
                reg_id = 1;
            }
            else
            {
                int newregid = Convert.ToInt32(maxregid);
                reg_id = newregid + 1;
            }

            string ins = "insert into User_Reg_tab values(" + reg_id + ",'" + TextBox6.Text + "'," + TextBox5.Text + ",'" + RadioButtonList1.SelectedItem.Text + "','" + TextBox3.Text + "'," + TextBox2.Text + ",'" + TextBox7.Text + "','" + DropDownList1.SelectedItem.Text + "','" + DropDownList2.SelectedItem.Text + "'," + TextBox5.Text + ",'active')";
            int i = obj.Fn_NonQuery(ins);
            if (i == 1)
            {
                string inslog = "insert into Login_tab values(" + reg_id + ",'" + TextBox9.Text + "','" + TextBox10.Text + "','user')";
                int j = obj.Fn_NonQuery(inslog);
                if (i == 1 && j == 1)
                {
                    Label1.Visible = true;
                    Label1.Text = "Successfully Registered";
                }
                else
                {
                    Label1.Visible = true;
                    Label1.Text = "Invalid Entry";
                }
            }
        }
    }
}