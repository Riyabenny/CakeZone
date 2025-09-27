using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;

namespace CakeZone
{
    public partial class View_FeedBack : System.Web.UI.Page
    {
        ConnectionClass obj = new ConnectionClass();

        protected void Page_Load(object sender, EventArgs e)
        {
            bind_grid();
        }
        public void bind_grid()
        {
            string sel = "SELECT f.*, u.User_name,u.User_email FROM Feedback_tab f  JOIN User_Reg_tab u ON u.User_Id = f.User_Id where Feedback_status = 'Active'";
            DataTable dt = obj.Fn_Datatable(sel);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            
            //Panel1.Visible = true;
            if (e.CommandName == "ReplyFeedback")
            {
                string feedbackId = e.CommandArgument.ToString();
                Session["fid"] = feedbackId;
                Response.Redirect("Feedback_Reply.aspx");
            }

            //int fid = Convert.ToInt32(Session["fid"]);

            //string query = "SELECT f.Feedback_msg,u.User_name,u.User_email FROM Feedback_tab f JOIN User_Reg_tab u ON f.User_Id = u.User_id WHERE f.Feedback_Id =" + fid + "";
            //SqlDataReader dr = obj.Fn_Reader(query);
            //if (dr.Read())
            //{
            //    Label1.Text = dr["User_name"].ToString();
            //    Label2.Text = dr["User_email"].ToString();
            //}
            //Label3.Text = "ThankYou for your feedback!";
        }

        //protected void Button1_Click(object sender, EventArgs e)
        //{

        //    SendEmail2("Riya", "riyacakezone@gmail.com", "qaac esol lesn untr", Label1.Text,Label2.Text, Label3.Text,TextBox2.Text);
            
        //    string updateQuery = "update Feedback_tab set Feedback_status = 'Reply Done' where Feedback_Id = " + Session["fid"].ToString();
        //    obj.Fn_NonQuery(updateQuery);
        //    LabelMsg.Visible = true;
        //    LabelMsg.Text = "Reply sent successfully!";
        //}
        //public static void SendEmail2(string yourName, string yourGmailUserName, string yourGmailPassword, string toName, string toEmail, string subject, string body)
        //{
        //        string to = toEmail; //To address    
        //        string from = yourGmailUserName; //From address    
        //        MailMessage message = new MailMessage(from, to);

        //        string mailbody = body;
        //        message.Subject = subject;
        //        message.Body = mailbody;
        //        message.BodyEncoding = Encoding.UTF8;
        //        message.IsBodyHtml = true;
        //        SmtpClient client = new SmtpClient("smtp.gmail.com", 587); //Gmail smtp    
        //        System.Net.NetworkCredential basicCredential1 = new
        //        System.Net.NetworkCredential(yourGmailUserName, yourGmailPassword);
        //        client.EnableSsl = true;
        //        client.UseDefaultCredentials = true;
        //        client.Credentials = basicCredential1;
        //        try
        //        {
        //            client.Send(message);
        //        }

        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }

        //}
    }
}