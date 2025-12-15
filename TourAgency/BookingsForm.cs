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
    public partial class BookingsForm: Form
    {
        public BookingsForm()
        {
            InitializeComponent();
            LoadFilters();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LoadFilters()
        {
            cmbStatus.Items.AddRange(new string[] { "Все", "New", "Confirmed", "Paid", "Cancelled", "Completed" });
            cmbStatus.SelectedIndex = 0;

            cmbPaymentStatus.Items.AddRange(new string[] { "Все", "Pending", "Paid", "Failed", "Refunded" });
            cmbPaymentStatus.SelectedIndex = 0;
        }

        private void BookingsForm_Load(object sender, EventArgs e)
        {
            LoadBookings();
        }

        private void LoadBookings()
        {
            try
            {
                string query = @"
                    SELECT 
                        b.BookingId,
                        c.FullName as Клиент,
                        t.TourName as Тур,
                        co.CountryName as Страна,
                        b.RequestDate as [Дата брони],
                        b.PersonCount as [Кол-во чел.],
                        b.TotalPrice as Стоимость,
                        b.Status as Статус,
                        b.PaymentStatus as [Статус оплаты],
                        u.FullName as Менеджер
                    FROM Bookings b
                    JOIN Clients c ON b.ClientId = c.ClientId
                    JOIN Tours t ON b.TourId = t.TourId
                    LEFT JOIN Countries co ON t.CountryId = co.CountryId
                    JOIN Users u ON b.ManagerId = u.UserId
                    WHERE 1=1";

                if (cmbStatus.SelectedIndex > 0)
                    query += " AND b.Status = @status";

                if (cmbPaymentStatus.SelectedIndex > 0)
                    query += " AND b.PaymentStatus = @paymentStatus";

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    query += " AND (c.FullName LIKE @search OR t.TourName LIKE @search)";

                query += " ORDER BY b.RequestDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                {
                    if (cmbStatus.SelectedIndex > 0)
                        cmd.Parameters.AddWithValue("@status", cmbStatus.Text);

                    if (cmbPaymentStatus.SelectedIndex > 0)
                        cmd.Parameters.AddWithValue("@paymentStatus", cmbPaymentStatus.Text);

                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                        cmd.Parameters.AddWithValue("@search", $"%{txtSearch.Text}%");

                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    dgvBookings.DataSource = dt;

                    decimal totalSum = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["Стоимость"] != DBNull.Value)
                            totalSum += Convert.ToDecimal(row["Стоимость"]);
                    }

                    lblBookingCount.Text = $"Бронирований: {dt.Rows.Count} | Общая сумма: {totalSum:C}";
                    lblBookingCount.ForeColor = dt.Rows.Count > 0 ? Color.DarkGreen : Color.DarkRed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки бронирований: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnApplyFilters_Click(object sender, EventArgs e)
        {
            LoadBookings();
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            cmbStatus.SelectedIndex = 0;
            cmbPaymentStatus.SelectedIndex = 0;
            txtSearch.Clear();
            LoadBookings();
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                LoadBookings();
                e.Handled = true;
            }
        }

        private void dgvBookings_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenBookingDetails();
            }
        }

        private void btnOpenDetails_Click(object sender, EventArgs e)
        {
            OpenBookingDetails();
        }

        private void OpenBookingDetails()
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите бронирование для просмотра",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int bookingId = GetSelectedBookingId();
            OpenBookingForDocuments(bookingId);
        }

        private void OpenBookingForDocuments(int bookingId)
        {
            try
            {
                BookingEditForm form = new BookingEditForm();

                form.SetBookingIdForView(bookingId);
                form.SetReadOnlyMode(true);
                form.SelectDocumentsTab();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadBookings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия бронирования: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetSelectedBookingId()
        {
            if (dgvBookings.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvBookings.SelectedRows[0];
                if (row.Cells["colBookingId"].Value != null)
                {
                    return Convert.ToInt32(row.Cells["colBookingId"].Value);
                }
            }
            return 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBookings();
            MessageBox.Show("Список обновлен", "Обновление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                saveFileDialog.FileName = $"Бронирования_{DateTime.Now:yyyyMMdd}.csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToCSV(saveFileDialog.FileName);
                    MessageBox.Show($"Данные экспортированы в файл:\n{saveFileDialog.FileName}",
                        "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCSV(string filePath)
        {
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                for (int i = 0; i < dgvBookings.Columns.Count; i++)
                {
                    writer.Write(dgvBookings.Columns[i].HeaderText);
                    if (i < dgvBookings.Columns.Count - 1)
                        writer.Write(";");
                }
                writer.WriteLine();

                foreach (DataGridViewRow row in dgvBookings.Rows)
                {
                    for (int i = 0; i < dgvBookings.Columns.Count; i++)
                    {
                        object value = row.Cells[i].Value;
                        string text = value?.ToString() ?? "";

                        if (text.Contains(";") || text.Contains("\"") || text.Contains("\n"))
                        {
                            text = "\"" + text.Replace("\"", "\"\"") + "\"";
                        }

                        writer.Write(text);
                        if (i < dgvBookings.Columns.Count - 1)
                            writer.Write(";");
                    }
                    writer.WriteLine();
                }
            }
        }

        private void dgvBookings_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dgvBookings.SelectedRows.Count > 0;
            btnOpenDetails.Enabled = hasSelection;
        }

        private void BookingsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
        }
    }
}
