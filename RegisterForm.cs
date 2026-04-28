using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace bulochnaya
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

        // 👇 ОБРАБОТЧИК КНОПКИ РЕГИСТРАЦИИ
        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(Database.connectionString))
            {
                conn.Open();

                var cmd = new SqlCommand(
                    "INSERT INTO Users (Login, Email, Password, Role) VALUES (@l,@e,@p,'user')", conn);

                cmd.Parameters.AddWithValue("@l", txtLogin.Text);
                cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Регистрация успешна!");
                this.Close();
            }
        }

        // 👇 ТВОИ ОБРАБОТЧИКИ (ВОССТАНОВЛЕНЫ)

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}