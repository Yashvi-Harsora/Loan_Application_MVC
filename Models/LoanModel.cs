using Humanizer;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace CoreApp2_sir.Models
{

    public class LoanModel
    {
        [Required(ErrorMessage = "Loan No is required")]
        public int LoanNo { get; set; }

        [Required(ErrorMessage = "Account No is required")]
        public int AccountNo { get; set; }

        [Required(ErrorMessage = "Loan Category is required")]
        public string LoanCategory { get; set; }

        [Required(ErrorMessage = "Loan Type is required")]
        public string LoanType { get; set; }

        [Required(ErrorMessage = "Issue Date is required")]
        public string IssueDate { get; set; }

        [Range(50000, 2000000, ErrorMessage = "Amount must be between 50,000 and 2,000,000")]
        [Required(ErrorMessage = "Amount is required")]
        public int Amount { get; set; }

        [Required(ErrorMessage = "Tenure is required")]
        public string CurrentAddress { get; set; }

        [Required(ErrorMessage = "Loan Remarks is required")]
        public string LoanRemarks { get; set; }

        //Retrieve all records from a table
        public List<LoanModel> getData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\.NET\CoreApp2_sir\App_Data\LoanDB.mdf;Integrated Security=True");
            List<LoanModel> lst = new List<LoanModel>();
            SqlDataAdapter apt = new SqlDataAdapter("select * from Loan", con);
            DataSet ds = new DataSet();
            apt.Fill(ds);
            foreach (DataRow dr in ds.Tables[0].Rows)
            {

                LoanModel obj = new LoanModel();
                obj.LoanNo = Convert.ToInt32(dr["LoanNo"].ToString());
                obj.AccountNo = Convert.ToInt32(dr["AccountNo"].ToString());
                obj.LoanCategory = dr["LoanCategory"].ToString();
                obj.LoanType = dr["LoanType"].ToString();
                obj.IssueDate = dr["IssueDate"].ToString();
                obj.Amount = Convert.ToInt32(dr["Amount"].ToString());
                obj.CurrentAddress = dr["CurrentAddress"].ToString();
                obj.LoanRemarks = dr["LoanRemarks"].ToString();
                lst.Add(obj);

            }
            return lst;
        }


        // insert a record into a table
        //Insert a record into a database table
        public bool insert(LoanModel obj)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\.NET\CoreApp2_sir\App_Data\LoanDB.mdf;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("INSERT INTO Loan(AccountNo, LoanCategory, LoanType, IssueDate, Amount, CurrentAddress, LoanRemarks) VALUES (@AccountNo, @LoanCategory, @LoanType, @IssueDate, @Amount, @CurrentAddress, @LoanRemarks)", con);


            
            cmd.Parameters.AddWithValue("@AccountNo", obj.AccountNo);
            cmd.Parameters.AddWithValue("@LoanCategory", obj.LoanCategory);
            cmd.Parameters.AddWithValue("@LoanType", obj.LoanType);
            cmd.Parameters.AddWithValue("@IssueDate", obj.IssueDate);
            cmd.Parameters.AddWithValue("@Amount", obj.Amount);
            cmd.Parameters.AddWithValue("@CurrentAddress", obj.CurrentAddress);
            cmd.Parameters.AddWithValue("@LoanRemarks", obj.LoanRemarks);


            con.Open();
            int i = cmd.ExecuteNonQuery();
            if (i >= 1)

            {
                return true;
            }
            return false;
        }

        //Update a record into a database table
        public bool update(LoanModel obj)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\.NET\CoreApp2_sir\App_Data\LoanDB.mdf;Integrated Security=True");

            SqlCommand cmd = new SqlCommand(
            "UPDATE Loan SET " +
            "LoanCategory = @LoanCategory, " +
            "LoanType = @LoanType, " +
            "IssueDate = @IssueDate, " +
            "Amount = @Amount, " +
            "CurrentAddress = @CurrentAddress, " +
            "LoanRemarks = @LoanRemarks " +
            "WHERE AccountNo = @AccountNo", con);

            cmd.Parameters.AddWithValue("@AccountNo", obj.AccountNo);
            cmd.Parameters.AddWithValue("@LoanCategory", obj.LoanCategory);
            cmd.Parameters.AddWithValue("@LoanType", obj.LoanType);
            cmd.Parameters.AddWithValue("@IssueDate", obj.IssueDate);
            cmd.Parameters.AddWithValue("@Amount", obj.Amount);
            cmd.Parameters.AddWithValue("@CurrentAddress", obj.CurrentAddress);
            cmd.Parameters.AddWithValue("@LoanRemarks", obj.LoanRemarks);


            con.Open();
            return cmd.ExecuteNonQuery() > 0;

        }



        public LoanModel GetById(int id)
        {
            LoanModel obj = new LoanModel();

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\.NET\CoreApp2_sir\App_Data\LoanDB.mdf;Integrated Security=True"))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Loan WHERE LoanNo = @LoanNo", con);
                cmd.Parameters.AddWithValue("@LoanNo", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj.LoanNo = Convert.ToInt32(dr["LoanNo"]);
                    obj.AccountNo = Convert.ToInt32(dr["AccountNo"]);
                    obj.LoanCategory = dr["LoanCategory"].ToString();
                    obj.LoanType = dr["LoanType"].ToString();
                    obj.IssueDate = dr["IssueDate"].ToString();
                    obj.Amount = Convert.ToInt32(dr["Amount"]);
                    obj.CurrentAddress = dr["CurrentAddress"].ToString();
                    obj.LoanRemarks = dr["LoanRemarks"].ToString();
                }
            }

            return obj;
        }
        // account number for deleting
        public LoanModel GetByAccountNo(int accNo)
        {
            LoanModel obj = new LoanModel();

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\.NET\CoreApp2_sir\App_Data\LoanDB.mdf;Integrated Security=True");

            SqlCommand cmd = new SqlCommand("SELECT * FROM Loan WHERE AccountNo=@AccountNo", con);

            cmd.Parameters.AddWithValue("@AccountNo", accNo);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                obj.LoanNo = Convert.ToInt32(dr["LoanNo"]);
                obj.AccountNo = Convert.ToInt32(dr["AccountNo"]);
                obj.LoanCategory = dr["LoanCategory"].ToString();
                obj.LoanType = dr["LoanType"].ToString();
                obj.IssueDate = dr["IssueDate"].ToString();
                obj.Amount = Convert.ToInt32(dr["Amount"]);
                obj.CurrentAddress = dr["CurrentAddress"].ToString();
                obj.LoanRemarks = dr["LoanRemarks"].ToString();
            }

            return obj;
        }
        public bool delete(int loanNo)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\.NET\CoreApp2_sir\App_Data\LoanDB.mdf;Integrated Security=True");

            SqlCommand cmd = new SqlCommand("DELETE FROM Loan WHERE LoanNo=@LoanNo", con);

            cmd.Parameters.AddWithValue("@LoanNo", loanNo);

            con.Open();

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
