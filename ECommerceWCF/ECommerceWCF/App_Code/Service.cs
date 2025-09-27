using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Data;
using System.Data.SqlClient;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service" in code, svc and config file together.
public class Service : IService
{
    SqlConnection con = new SqlConnection(@"server=LAPTOP-3UVDDA7G\SQLEXPRESS;database=DBEcommerce;Integrated security=true");

    public string Payment(string Accnumber, decimal GrandTotal, int userid)
	{

		//decimal CurrentBalance = GetBalance(Accnumber);
		decimal CurrentBalance = 0;
		con.Open();
		string select = "select Acc_balance from Account_tab where Acc_number = '" + Accnumber + "'";
        SqlCommand cmd = new SqlCommand(select, con);
        
        SqlDataReader dr = cmd.ExecuteReader();

        while (dr.Read())
        {
            CurrentBalance = Convert.ToDecimal(dr["Acc_balance"]);
        }
        dr.Close();


        if (CurrentBalance >= GrandTotal)
        {
            decimal newBalance = CurrentBalance - GrandTotal;
            string Balanceupdate = "update Account_tab set Acc_balance=" + newBalance + " where Acc_number='" + Accnumber + "'";
            SqlCommand cmd1 = new SqlCommand(Balanceupdate, con);
            cmd1.ExecuteNonQuery();
			string upd_payment = "update Payment_tab set Payment_Status = 'Paid' where User_Id = " + userid+ " and Payment_Status='Payment Pending'";
            SqlCommand cmd3 = new SqlCommand(upd_payment, con);
            cmd3.ExecuteNonQuery();
			string upd_order = "update Order_tab set Order_status='Paid' where User_Id=" + userid + " and Order_status='Ordered'";
			SqlCommand cmd2 = new SqlCommand(upd_order, con);
			cmd2.ExecuteNonQuery();
			con.Close();
			
            return "Payment done Successfully";
        }
        else
        {
            con.Close();
            return "Payment Failed..Insufficient Balance";
        }
		



    }
	public decimal GetBalance(string Accnumber)
	{
		decimal newBalance = 0;
		con.Open();
		string selAccBal = "select Acc_balance from Account_tab where Acc_number =  '"+Accnumber+"'";
		SqlCommand cmd = new SqlCommand(selAccBal, con);
		SqlDataReader dr = cmd.ExecuteReader();
		
		while (dr.Read())
		{
			newBalance = Convert.ToDecimal(dr["Acc_balance"]);
		}
		dr.Close();
		con.Close();
		return newBalance;
	}
	public string GetData(int value)
	{
		return string.Format("You entered: {0}", value);
	}

	public CompositeType GetDataUsingDataContract(CompositeType composite)
	{
		if (composite == null)
		{
			throw new ArgumentNullException("composite");
		}
		if (composite.BoolValue)
		{
			composite.StringValue += "Suffix";
		}
		return composite;
	}
}
