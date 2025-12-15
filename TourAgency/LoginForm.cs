using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace TourAgency
{
    public partial class LoginForm: Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DatabaseHelper.OpenConnection())
            {
                MessageBox.Show("Не удалось подключиться к базе данных!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                UserSession user = DatabaseHelper.CheckLogin(username, password);

                if (user != null)
                {
                    Session.CurrentUser = user;
                    MessageBox.Show($"Добро пожаловать, {user.FullName}!", "Успешный вход",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();

                    MainForm mainForm = new MainForm();
                    mainForm.Show();
                    mainForm.FormClosed += (s, args) =>
                    {
                        DatabaseHelper.CloseConnection();
                        this.Close();
                    };
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка входа",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DatabaseHelper.CloseConnection();
            Application.Exit();
        }
    }
}
