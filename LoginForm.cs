using System;
using System.Windows.Forms;

namespace bulochnaya
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        // 👇 КНОПКА ВХОДА
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;

            string role = AuthService.Login(login, password);

            if (role != null)
            {
                MessageBox.Show("Успешный вход!");
            }
            else
            {
                MessageBox.Show("Ошибка входа");
            }
        }

        // 👇 ТВОИ ОБРАБОТЧИКИ (как ты хотел)

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}