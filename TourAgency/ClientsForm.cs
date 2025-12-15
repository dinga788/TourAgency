using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TourAgency
{
    public partial class ClientsForm: Form
    {
        public ClientsForm()
        {
            InitializeComponent();
        }

        private void ClientsForm_Load(object sender, EventArgs e)
        {
            LoadClients();
            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            dgvClients.AutoGenerateColumns = false;
            dgvClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClients.MultiSelect = false;
            dgvClients.ReadOnly = true;
            dgvClients.RowHeadersVisible = false;
        }

        private void LoadClients()
        {
            try
            {
                string query = @"
                    SELECT 
                        c.ClientId,
                        c.FullName,
                        c.PhoneNumber,
                        c.Email,
                        ISNULL(b.BookingCount, 0) as BookingCount
                    FROM Clients c
                    LEFT JOIN (
                        SELECT ClientId, COUNT(*) as BookingCount
                        FROM Bookings
                        GROUP BY ClientId
                    ) b ON c.ClientId = b.ClientId
                    ORDER BY c.FullName";

                using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                {
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    dgvClients.DataSource = dt;
                    lblClientCount.Text = $"Клиентов: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ShowSimpleEditForm(0);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите клиента");
                return;
            }

            int clientId = GetSelectedClientId();
            ShowSimpleEditForm(clientId);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите клиента");
                return;
            }

            int clientId = GetSelectedClientId();
            string clientName = GetSelectedClientName();

            DialogResult result = MessageBox.Show(
                $"Удалить клиента: {clientName}?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM Clients WHERE ClientId = @id";
                    using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                    {
                        cmd.Parameters.AddWithValue("@id", clientId);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Клиент удален");
                    LoadClients();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadClients();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadClients();
                return;
            }

            try
            {
                string query = @"
                    SELECT 
                        c.ClientId,
                        c.FullName,
                        c.PhoneNumber,
                        c.Email,
                        ISNULL(b.BookingCount, 0) as BookingCount
                    FROM Clients c
                    LEFT JOIN (
                        SELECT ClientId, COUNT(*) as BookingCount
                        FROM Bookings
                        GROUP BY ClientId
                    ) b ON c.ClientId = b.ClientId
                    WHERE c.FullName LIKE @search 
                       OR c.PhoneNumber LIKE @search 
                       OR c.Email LIKE @search
                    ORDER BY c.FullName";

                using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                {
                    cmd.Parameters.AddWithValue("@search", $"%{searchText}%");

                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    dgvClients.DataSource = dt;
                    lblClientCount.Text = $"Найдено: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private int GetSelectedClientId()
        {
            if (dgvClients.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvClients.SelectedRows[0];
                return Convert.ToInt32(row.Cells[0].Value);
            }
            return 0;
        }

        private string GetSelectedClientName()
        {
            if (dgvClients.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvClients.SelectedRows[0];
                return row.Cells[1].Value?.ToString() ?? "";
            }
            return "";
        }

        private void ShowSimpleEditForm(int clientId = 0)
        {
            Form editForm = new Form();
            editForm.Text = clientId > 0 ? "Редактирование клиента" : "Новый клиент";
            editForm.Size = new Size(400, 350);
            editForm.StartPosition = FormStartPosition.CenterParent;
            editForm.FormBorderStyle = FormBorderStyle.FixedDialog;

            TextBox txtName = new TextBox()
            {
                Location = new Point(120, 20),
                Size = new Size(250, 25)
            };

            TextBox txtPhone = new TextBox()
            {
                Location = new Point(120, 60),
                Size = new Size(150, 25)
            };

            TextBox txtEmail = new TextBox()
            {
                Location = new Point(120, 100),
                Size = new Size(200, 25)
            };

            TextBox txtPassport = new TextBox()
            {
                Location = new Point(120, 140),
                Size = new Size(250, 80),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            editForm.Controls.Add(new Label()
            {
                Text = "ФИО:",
                Location = new Point(20, 23),
                AutoSize = true
            });

            editForm.Controls.Add(new Label()
            {
                Text = "Телефон:",
                Location = new Point(20, 63),
                AutoSize = true
            });

            editForm.Controls.Add(new Label()
            {
                Text = "Email:",
                Location = new Point(20, 103),
                AutoSize = true
            });

            editForm.Controls.Add(new Label()
            {
                Text = "Паспорт:",
                Location = new Point(20, 143),
                AutoSize = true
            });

            Button btnSave = new Button()
            {
                Text = "Сохранить",
                Location = new Point(150, 240),
                Size = new Size(100, 30),
                BackColor = Color.DodgerBlue,
                ForeColor = Color.White
            };

            Button btnCancel = new Button()
            {
                Text = "Отмена",
                Location = new Point(260, 240),
                Size = new Size(100, 30),
                BackColor = Color.Gray,
                ForeColor = Color.White
            };

            editForm.Controls.Add(txtName);
            editForm.Controls.Add(txtPhone);
            editForm.Controls.Add(txtEmail);
            editForm.Controls.Add(txtPassport);
            editForm.Controls.Add(btnSave);
            editForm.Controls.Add(btnCancel);

            if (clientId > 0)
            {
                string query = "SELECT * FROM Clients WHERE ClientId = @id";
                using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", clientId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtName.Text = reader["FullName"].ToString();
                            txtPhone.Text = reader["PhoneNumber"].ToString();
                            txtEmail.Text = reader["Email"].ToString();
                            txtPassport.Text = reader["PassportData"].ToString();
                        }
                    }
                }
            }

            btnSave.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите ФИО!");
                    return;
                }

                try
                {
                    if (clientId > 0)
                    {
                        string updateQuery = @"UPDATE Clients SET 
                            FullName = @name, 
                            PhoneNumber = @phone, 
                            Email = @email,
                            PassportData = @passport
                            WHERE ClientId = @id";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, DatabaseHelper.Connection))
                        {
                            cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                            cmd.Parameters.AddWithValue("@phone",
                                string.IsNullOrWhiteSpace(txtPhone.Text) ? DBNull.Value : (object)txtPhone.Text.Trim());
                            cmd.Parameters.AddWithValue("@email",
                                string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : (object)txtEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@passport",
                                string.IsNullOrWhiteSpace(txtPassport.Text) ? DBNull.Value : (object)txtPassport.Text.Trim());
                            cmd.Parameters.AddWithValue("@id", clientId);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Данные обновлены");
                    }
                    else
                    {
                        string insertQuery = @"INSERT INTO Clients (FullName, PhoneNumber, Email, PassportData) 
                            VALUES (@name, @phone, @email, @passport)";

                        using (SqlCommand cmd = new SqlCommand(insertQuery, DatabaseHelper.Connection))
                        {
                            cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                            cmd.Parameters.AddWithValue("@phone",
                                string.IsNullOrWhiteSpace(txtPhone.Text) ? DBNull.Value : (object)txtPhone.Text.Trim());
                            cmd.Parameters.AddWithValue("@email",
                                string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : (object)txtEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@passport",
                                string.IsNullOrWhiteSpace(txtPassport.Text) ? DBNull.Value : (object)txtPassport.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Клиент добавлен");
                    }

                    editForm.DialogResult = DialogResult.OK;
                    editForm.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            };

            btnCancel.Click += (s, e) => {
                editForm.DialogResult = DialogResult.Cancel;
                editForm.Close();
            };

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadClients();
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearch_Click(sender, e);
            }
        }

        private void dgvClients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdit_Click(sender, e);
            }
        }

        private void ShowClientBookingsForm(int clientId, string clientName)
        {
            Form bookingsForm = new Form();
            bookingsForm.Text = $"Бронирования клиента: {clientName}";
            bookingsForm.Size = new Size(700, 500);
            bookingsForm.StartPosition = FormStartPosition.CenterParent;
            bookingsForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            bookingsForm.MaximizeBox = false;
            bookingsForm.MinimizeBox = false;

            Label lblClientInfo = new Label()
            {
                Text = $"Клиент: {clientName} (ID: {clientId})",
                Location = new Point(20, 20),
                Size = new Size(400, 25),
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            DataGridView dgvBookings = new DataGridView()
            {
                Location = new Point(20, 60),
                Size = new Size(640, 350),
                ReadOnly = true,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            dgvBookings.Columns.Add("BookingId", "ID");
            dgvBookings.Columns.Add("TourName", "Тур");
            dgvBookings.Columns.Add("Country", "Страна");
            dgvBookings.Columns.Add("RequestDate", "Дата брони");
            dgvBookings.Columns.Add("PersonCount", "Людей");
            dgvBookings.Columns.Add("TotalPrice", "Стоимость");
            dgvBookings.Columns.Add("Status", "Статус");
            dgvBookings.Columns.Add("PaymentStatus", "Оплата");
            dgvBookings.Columns["BookingId"].Width = 40;
            dgvBookings.Columns["TourName"].Width = 150;
            dgvBookings.Columns["Country"].Width = 100;
            dgvBookings.Columns["RequestDate"].Width = 90;
            dgvBookings.Columns["PersonCount"].Width = 50;
            dgvBookings.Columns["TotalPrice"].Width = 80;
            dgvBookings.Columns["Status"].Width = 80;
            dgvBookings.Columns["PaymentStatus"].Width = 70;

            Button btnClose = new Button()
            {
                Text = "Закрыть",
                Location = new Point(300, 420),
                Size = new Size(100, 30),
                BackColor = Color.Gray,
                ForeColor = Color.White
            };

            Label lblBookingCount = new Label()
            {
                Text = "Загрузка...",
                Location = new Point(20, 425),
                Size = new Size(200, 20),
                ForeColor = Color.DarkGreen
            };

            bookingsForm.Controls.Add(lblClientInfo);
            bookingsForm.Controls.Add(dgvBookings);
            bookingsForm.Controls.Add(btnClose);
            bookingsForm.Controls.Add(lblBookingCount);

            try
            {
                string query = @"
            SELECT 
                b.BookingId,
                t.TourName,
                c.CountryName,
                b.RequestDate,
                b.PersonCount,
                b.TotalPrice,
                b.Status,
                b.PaymentStatus
            FROM Bookings b
            JOIN Tours t ON b.TourId = t.TourId
            LEFT JOIN Countries c ON t.CountryId = c.CountryId
            WHERE b.ClientId = @clientId
            ORDER BY b.RequestDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                {
                    cmd.Parameters.AddWithValue("@clientId", clientId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        int count = 0;
                        decimal totalAmount = 0;

                        while (reader.Read())
                        {
                            count++;
                            totalAmount += Convert.ToDecimal(reader["TotalPrice"]);

                            dgvBookings.Rows.Add(
                                reader["BookingId"],
                                reader["TourName"],
                                reader["CountryName"],
                                Convert.ToDateTime(reader["RequestDate"]).ToString("dd.MM.yyyy"),
                                reader["PersonCount"],
                                string.Format("{0:C}", reader["TotalPrice"]),
                                reader["Status"],
                                reader["PaymentStatus"]
                            );
                        }

                        lblBookingCount.Text = $"Бронирований: {count} | Общая сумма: {totalAmount:C}";

                        if (count == 0)
                        {
                            dgvBookings.Rows.Add("У клиента нет бронирований");
                            dgvBookings.Rows[0].DefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Italic);
                            dgvBookings.Rows[0].DefaultCellStyle.ForeColor = Color.Gray;
                            dgvBookings.Rows[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            dgvBookings.Columns[0].Width = 600;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки бронирований: {ex.Message}", "Ошибка");
                bookingsForm.Close();
                return;
            }

            dgvBookings.CellFormatting += (s, ev) =>
            {
                if (ev.RowIndex >= 0 && ev.ColumnIndex >= 0)
                {
                    DataGridViewRow row = dgvBookings.Rows[ev.RowIndex];
                    string status = row.Cells["Status"].Value?.ToString() ?? "";

                    if (status == "Paid" || status == "Completed")
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                    else if (status == "Cancelled")
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                    else if (status == "New")
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                }
            };

            dgvBookings.CellDoubleClick += (s, ev) =>
            {
                if (ev.RowIndex >= 0 && dgvBookings.Rows[ev.RowIndex].Cells[0].Value != null)
                {
                    int bookingId = Convert.ToInt32(dgvBookings.Rows[ev.RowIndex].Cells[0].Value);
                    MessageBox.Show($"Детали бронирования #{bookingId}\n" +
                                   "Можно добавить форму деталей позже",
                                   "Информация");
                }
            };

            btnClose.Click += (s, e) =>
            {
                bookingsForm.Close();
            };
            bookingsForm.ShowDialog();
        }

        private void btnViewBookings_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите клиента");
                return;
            }

            int clientId = GetSelectedClientId();
            string clientName = GetSelectedClientName();

            ShowClientBookingsForm(clientId, clientName);
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadClients();
        }
    }
}
