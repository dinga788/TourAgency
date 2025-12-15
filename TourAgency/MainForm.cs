using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TourAgency
{
    public partial class MainForm: Form
    {
        public MainForm()
        {
            InitializeComponent();
            ShowUserInfo();
            CheckUserRole();
            LoadStatistics();

        }

        private void ShowUserInfo()
        {
            if (Session.CurrentUser != null)
            {
                this.Text = $"Туристическое агентство - {Session.CurrentUser.FullName}";
                labelWelcome.Text = $"Добро пожаловать, {Session.CurrentUser.FullName}!";
                toolStripStatusLabelUser.Text =
                    $"Пользователь: {Session.CurrentUser.FullName} ({Session.CurrentUser.Role}) | " +
                    $"Логин: {Session.CurrentUser.Username}";
            }
            else
            {
                this.Text = "Туристическое агентство - Не авторизован";
                labelWelcome.Text = "Добро пожаловать!";
                toolStripStatusLabelUser.Text = "Пользователь: Не авторизован";
            }
        }

        private void CheckUserRole()
        {
            if (Session.CurrentUser == null) return;

            string role = Session.CurrentUser.Role;

            if (role == "Administrator")
            {
                администратированиеToolStripMenuItem.Visible = true;
                справочникToolStripMenuItem.Visible = true;
                бронированияToolStripMenuItem.Visible = true;
                отчётыToolStripMenuItem.Visible = true;
            }

            else if (role == "Manager")
            {
                администратированиеToolStripMenuItem.Visible = false;
                справочникToolStripMenuItem.Visible = true;
                бронированияToolStripMenuItem.Visible = true;
            }

            else if (role == "Accountant")
            {
                администратированиеToolStripMenuItem.Visible = false;
                справочникToolStripMenuItem.Visible = false;
                бронированияToolStripMenuItem.Visible = false;
            }
        }

        private void LoadStatistics()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Clients";
                SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection);
                int clientsCount = (int)cmd.ExecuteScalar();
                labelClientsCount.Text = clientsCount.ToString();

                progressBarClients.Maximum = 100;
                progressBarClients.Value = Math.Min(clientsCount, 100);

                query = "SELECT COUNT(*) FROM Tours WHERE IsActive = 1";
                cmd.CommandText = query;
                int toursCount = (int)cmd.ExecuteScalar();
                labelToursCount.Text = toursCount.ToString();
                progressBarTours.Maximum = 50;
                progressBarTours.Value = Math.Min(toursCount, 50);

                query = "SELECT COUNT(*) FROM Bookings WHERE Status = 'New'";
                cmd.CommandText = query;
                int bookingsCount = (int)cmd.ExecuteScalar();
                labelBookingsCount.Text = bookingsCount.ToString();
                progressBarBookings.Maximum = 30;
                progressBarBookings.Value = Math.Min(bookingsCount, 30);

                query = "SELECT COUNT(*) FROM Bookings WHERE PaymentStatus = 'Pending'";
                cmd.CommandText = query;
                int paymentsCount = (int)cmd.ExecuteScalar();
                labelPaymentsCount.Text = paymentsCount.ToString();
                progressBarPayments.Maximum = 20;
                progressBarPayments.Value = Math.Min(paymentsCount, 20);

                progressBarClients.ForeColor = Color.RoyalBlue;
                progressBarTours.ForeColor = Color.LimeGreen;
                progressBarBookings.ForeColor = Color.Orange;
                progressBarPayments.ForeColor = Color.Crimson;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}\n" +
                               "Проверьте подключение к базе данных.",
                               "Ошибка",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);
            }
        }

        private void турыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new ToursForm());
        }

        private void туроператорыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Форма туроператоров в разработке", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void отелиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Форма отелей в разработке", "Информация");
        }

        private void страныToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Форма стран в разработке", "Информация");
        }

        private void новоеБронированиеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BookingEditForm form = new BookingEditForm();
            form.ShowDialog();
        }

        private void всеБронированияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new BookingsForm());
        }

        private void визоваяПоддержкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Визовая поддержка в разработке", "Информация");
        }
        private void оплатыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Оплаты в разработке", "Информация");
        }

        private void комиссииToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Комиссии в разработке", "Информация");
        }

        private void отчетПоМенеджерамToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GenerateReport("managers");
        }

        private void отчетПоТурамToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GenerateReport("tours");
        }

        private void пользователиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Управление пользователями в разработке", "Информация");
        }

        private void настройкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Настройки системы в разработке", "Информация");
        }

        private void OpenForm(Form form)
        {
            try
            {
                panelMain.Controls.Clear();

                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;

                panelMain.Controls.Add(form);
                form.Show();

                toolStripStatusLabelUser.Text =
                    $"{Session.CurrentUser?.FullName} | Открыто: {form.Text}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы: {ex.Message}", "Ошибка");
            }
        }

        private void GenerateReport(string reportType)
        {
            try
            {
                string message = "";

                switch (reportType)
                {
                    case "managers":
                        message = "Отчет по менеджерам:\n";
                        string query = @"SELECT u.FullName AS Менеджер, 
                                        COUNT(b.BookingId) AS Бронирований,
                                        SUM(b.TotalPrice) AS Общая_сумма
                                        FROM Users u
                                        LEFT JOIN Bookings b ON u.UserId = b.ManagerId
                                        WHERE u.Role = 'Manager'
                                        GROUP BY u.FullName";

                        SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                message += $"\n{reader["Менеджер"]}: " +
                                          $"{reader["Бронирований"]} бронирований, " +
                                          $"{reader["Общая_сумма"]:C}";
                            }
                        }
                        break;

                    case "tours":
                        message = "Отчет по турам:\n";
                        query = @"SELECT t.TourName, c.CountryName, 
                                 COUNT(b.BookingId) AS Продано,
                                 SUM(b.TotalPrice) AS Доход
                                 FROM Tours t
                                 LEFT JOIN Bookings b ON t.TourId = b.TourId
                                 LEFT JOIN Countries c ON t.CountryId = c.CountryId
                                 GROUP BY t.TourName, c.CountryName";

                        cmd = new SqlCommand(query, DatabaseHelper.Connection);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                message += $"\n{reader["TourName"]} ({reader["CountryName"]}): " +
                                          $"{reader["Продано"]} продаж, " +
                                          $"{reader["Доход"]:C}";
                            }
                        }
                        break;
                }

                MessageBox.Show(message, "Отчет", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации отчета: {ex.Message}", "Ошибка");
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (Session.CurrentUser == null)
            {
                MessageBox.Show("Ошибка авторизации. Перезапустите приложение.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DatabaseHelper.CloseConnection();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (groupBoxStats != null)
            {
                groupBoxStats.Width = this.ClientSize.Width - 60;
            }

        }

        private void btnRefreshStats_Click(object sender, EventArgs e)
        {
            LoadStatistics();
            MessageBox.Show("Статистика обновлена", "Обновлено",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void timerRefresh_Tick(object sender, EventArgs e)
        {
            LoadStatistics();
            toolStripStatusLabelUser.Text =
                $"{Session.CurrentUser?.FullName} | Обновлено: {DateTime.Now:HH:mm:ss}";
        }

        private void labelClientsCount_Click(object sender, EventArgs e)
        {

        }

        private void выходToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DatabaseHelper.CloseConnection();
                Application.Exit();
            }
        }

        private void клиентыToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            ClientsForm clientsForm = new ClientsForm();
            clientsForm.Show();
        }

        private void турыToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                ToursForm toursForm = new ToursForm();
                toursForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы туров: {ex.Message}", "Ошибка");
            }

        }

        private void всеБронированияToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                BookingsForm bookingsForm = new BookingsForm();
                bookingsForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы: {ex.Message}", "Ошибка");
            }
        }

        private void пользователиToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void MainForm_Load_1(object sender, EventArgs e)
        {

        }

        private void groupBoxStats_Enter(object sender, EventArgs e)
        {

        }

        private void бронированияToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void новоеБронированиеToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            BookingEditForm form = new BookingEditForm();
            form.ShowDialog();
        }

        private void отчётПоМенеджерамToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GenerateReport("managers");
        }

        private void отчётПоТурамToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GenerateReport("tours");
        }

        private void btnRefreshStats_Click_1(object sender, EventArgs e)
        {
            LoadStatistics();
            MessageBox.Show("Статистика обновлена", "Обновлено",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void отчётыToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void panelClientsCard_Click(object sender, EventArgs e)
        {
            OpenForm(new ClientsForm());
        }

        private void panelToursCard_Click(object sender, EventArgs e)
        {
            OpenForm(new ToursForm());
        }

        private void panelBookingsCard_Click(object sender, EventArgs e)
        {
            OpenForm(new BookingsForm());
        }
    }
}
