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
    public partial class Feedback : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            string ins = "insert into Feedback_tab values(" + userid + ",'" + TextBox1.Text + "','nill','Active')";
            int i = obj.Fn_NonQuery(ins);
            if(i==1)
            {
                Label1.Visible = true;
                Label1.Text = "We will get back you soon..";
                
            }
            else
            {
                Label1.Visible = true;
                Label1.Text = "Upadation Failed";
            }
        }
    }
}