using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaBookingSystem
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
         
        }

        private void btnRegisterSave_Click(object sender, EventArgs e)
        {
            string username = txtRegUsername.Text.Trim();
            string password = txtRegPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Нэвтрэх нэр болон нууц үгээ оруулна уу!", "Анхаар");
                return;
            }

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                    SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@Username", username);
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Энэ нэвтрэх нэр аль хэдийн бүртгэгдсэн байна!", "Анхаар");
                        return;
                    }

                    string insertSql = @"INSERT INTO Users (Username, Password, Role)
                   VALUES (@Username, @Password, 'Customer')";
                    SqlCommand insertCmd = new SqlCommand(insertSql, conn);
                    insertCmd.Parameters.AddWithValue("@Username", username);
                    insertCmd.Parameters.AddWithValue("@Password", password);
                    insertCmd.ExecuteNonQuery();
                }

                MessageBox.Show("Амжилттай бүртгэгдлээ! Одоо нэвтэрч болно.", "Амжилттай");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Бүртгэхэд алдаа гарлаа:\n" + ex.Message, "Алдаа");
            }
        }

        private void btnRegisterCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
