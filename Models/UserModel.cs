using Microsoft.Data.SqlClient;

namespace CoreApp2_sir.Models
{
    public class UserModel
    {
        public string UserEmail { get; set; }
        public string Password { get; set; }

        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\.NET\CoreApp2_sir\App_Data\LoanDB.mdf;Integrated Security=True");
        public bool getData(UserModel obj)
        {
            con.Open();
            string query = "Select * from Users where UserEmail = @UserEmail AND Password=@password";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@UserEmail", obj.UserEmail);
            cmd.Parameters.AddWithValue("@Password", obj.Password);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return true;
            }

            return false;
        }

    }
}
