using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace TourAgency
{
    public partial class BookingEditForm: Form
    {
        private int bookingId;
        private bool isEditMode;
        private decimal tourPricePerPerson = 0;
        private int availablePlaces = 0;
        public BookingEditForm()
        {
            InitializeComponent();

            bookingId = 0;
            isEditMode = false;

            if (isEditMode)
            {
                this.Text = "Редактирование бронирования";
                LoadBookingData();
            }
            else
            {
                this.Text = "Новое бронирование";
                SetDefaultValues();
            }

            LoadClients();
            LoadTours();
            SetupEventHandlers();
            LoadDocuments();
        }

        private void InitializeForm()
        {
            LoadClients();
            LoadTours();

            cmbStatus.SelectedIndex = 0;
            cmbPaymentStatus.SelectedIndex = 0;
            cmbVisaStatus.SelectedIndex = 0;
            numPersons.Value = 1;

            lblManager.Text = Session.CurrentUser != null
                ? $"Менеджер: {Session.CurrentUser.FullName}"
                : "Менеджер: Не указан";

            if (bookingId > 0)
                this.Text = "Редактирование бронирования";
            else
                this.Text = "Новое бронирование";
        }

        private void SetDefaultValues()
        {
            cmbStatus.SelectedIndex = 0;
            cmbPaymentStatus.SelectedIndex = 0;
            cmbVisaStatus.SelectedIndex = 0;
            numPersons.Value = 1;
            numCommission.Value = 10;
            dtpPaymentDate.Value = DateTime.Now;
            dtpVisaDate.Value = DateTime.Now;
        }

        private void LoadClients()
        {
            try
            {
                cmbClient.Items.Clear();

                string query = "SELECT ClientId, FullName FROM Clients ORDER BY FullName";
                SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string display = $"{reader["ClientId"]} - {reader["FullName"]}";
                        cmbClient.Items.Add(new ComboBoxItem(
                            display,
                            reader.GetInt32(0)
                        ));
                    }
                }

                if (cmbClient.Items.Count > 0)
                    cmbClient.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTours()
        {
            try
            {
                cmbTour.Items.Clear();

                string query = @"SELECT t.TourId, t.TourName, t.PricePerPerson, 
                                t.AvailablePlaces, t.StartDate,
                                c.CountryName AS Country
                       FROM Tours t
                       LEFT JOIN Countries c ON t.CountryId = c.CountryId
                       WHERE t.IsActive = 1 
                       ORDER BY t.StartDate";

                SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime startDate = Convert.ToDateTime(reader["StartDate"]);
                        decimal price = Convert.ToDecimal(reader["PricePerPerson"]);
                        int places = Convert.ToInt32(reader["AvailablePlaces"]);
                        string country = reader["Country"].ToString();

                        string display = $"{reader["TourName"]} ({country}, " +
                                       $"{startDate:dd.MM.yyyy}) - {price:C}";

                        if (places <= 0)
                            display += " [НЕТ МЕСТ]";

                        cmbTour.Items.Add(new TourComboBoxItem(
                            display,
                            Convert.ToInt32(reader["TourId"]),
                            price,
                            places
                        ));
                    }
                }

                if (cmbTour.Items.Count > 0)
                    cmbTour.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки туров: {ex.Message}", "Ошибка");
            }
        }

        private void SetupEventHandlers()
        {
            cmbTour.SelectedIndexChanged += CmbTour_SelectedIndexChanged;
            btnCalculate.Click += BtnCalculate_Click;
        }

        private void CmbTour_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTour.SelectedItem is TourComboBoxItem tourItem)
            {
                tourPricePerPerson = tourItem.Price;
                availablePlaces = tourItem.AvailablePlaces;

                lblPricePerPerson.Text = $"{tourPricePerPerson:C}";

                if (numPersons.Value > availablePlaces)
                {
                    MessageBox.Show($"Доступно только {availablePlaces} мест!",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numPersons.Value = Math.Max(1, availablePlaces);
                }

                CalculateTotalPrice();
            }
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            CalculateTotalPrice();
        }

        private void CalculateTotalPrice()
        {
            if (tourPricePerPerson > 0 && numPersons.Value > 0)
            {
                decimal total = tourPricePerPerson * (int)numPersons.Value;
                lblTotalPrice.Text = $"{total:C}";

                decimal commissionAmount = total * (numCommission.Value / 100m);
                lblTotalPrice.Text += $"\nКомиссия: {commissionAmount:C}";
            }
            else
            {
                lblTotalPrice.Text = "0 ₽";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (SaveBooking())
            {
                MessageBox.Show("Бронирование сохранено!", "Успех");
            }
        }

        private void UpdateBooking(int clientId, int tourId, int persons, decimal totalPrice, TourComboBoxItem tourItem)
        {
            string query = @"UPDATE Bookings SET 
                   ClientId = @clientId,
                   TourId = @tourId,
                   ManagerId = @managerId,
                   PersonCount = @persons,
                   TotalPrice = @total,
                   Status = @status,
                   PaymentStatus = @paymentStatus,
                   PaymentDate = @paymentDate,
                   VisaStatus = @visaStatus,
                   VisaDocuments = @visaDocs,
                   VisaSubmissionDate = @visaDate,
                   ClientComments = @comments,
                   Commission = @commission
                   WHERE BookingId = @id";

            SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection);
            AddCommonParameters(cmd, clientId, tourId, persons, totalPrice);
            cmd.Parameters.AddWithValue("@id", bookingId);

            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                MessageBox.Show("Бронирование обновлено!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSaveAndClose_Click(object sender, EventArgs e)
        {
            if (SaveBooking())
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void CreateBooking(int clientId, int tourId, int persons, decimal totalPrice, TourComboBoxItem tourItem)
        {
            using (SqlTransaction transaction = DatabaseHelper.Connection.BeginTransaction())
            {
                try
                {
                    string query = @"INSERT INTO Bookings 
                           (ClientId, TourId, ManagerId, PersonCount, TotalPrice,
                            Status, PaymentStatus, VisaStatus, VisaDocuments,
                            ClientComments, Commission, RequestDate)
                           OUTPUT INSERTED.BookingId
                           VALUES (@clientId, @tourId, @managerId, @persons, @total,
                                   @status, @paymentStatus, @visaStatus, @visaDocs,
                                   @comments, @commission, GETDATE())";

                    SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection, transaction);
                    AddCommonParameters(cmd, clientId, tourId, persons, totalPrice);

                    bookingId = Convert.ToInt32(cmd.ExecuteScalar());

                    string updateQuery = "UPDATE Tours SET AvailablePlaces = AvailablePlaces - @persons WHERE TourId = @tourId";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, DatabaseHelper.Connection, transaction);
                    updateCmd.Parameters.AddWithValue("@persons", persons);
                    updateCmd.Parameters.AddWithValue("@tourId", tourId);
                    updateCmd.ExecuteNonQuery();

                    transaction.Commit();

                    MessageBox.Show("Бронирование создано! ID: " + bookingId, "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    isEditMode = true;
                    this.Text = "Редактирование бронирования #" + bookingId;

                    cmbClient.Enabled = false;
                    cmbTour.Enabled = false;
                    numPersons.Enabled = false;

                    TabPage docsTab = null;
                    foreach (TabPage tab in tabControlBooking.TabPages)
                    {
                        if (tab.Name == "tabPageDetails" || tab.Text.Contains("Документ") || tab.Text == "Дополнительно")
                        {
                            docsTab = tab;
                            break;
                        }
                    }

                    if (docsTab != null)
                    {
                        docsTab.Enabled = true;
                        tabControlBooking.SelectedTab = docsTab;
                    }

                    LoadDocuments();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private void AddCommonParameters(SqlCommand cmd, int clientId, int tourId, int persons, decimal totalPrice)
        {
            cmd.Parameters.AddWithValue("@clientId", clientId);
            cmd.Parameters.AddWithValue("@tourId", tourId);
            cmd.Parameters.AddWithValue("@managerId", Session.CurrentUser.UserId);
            cmd.Parameters.AddWithValue("@persons", persons);
            cmd.Parameters.AddWithValue("@total", totalPrice);
            cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
            cmd.Parameters.AddWithValue("@paymentStatus", cmbPaymentStatus.Text);

            if (cmbPaymentStatus.Text == "Paid")
                cmd.Parameters.AddWithValue("@paymentDate", dtpPaymentDate.Value);
            else
                cmd.Parameters.AddWithValue("@paymentDate", DBNull.Value);

            cmd.Parameters.AddWithValue("@visaStatus", cmbVisaStatus.Text);
            cmd.Parameters.AddWithValue("@visaDocs", txtVisaDocs.Text.Trim());

            if (cmbVisaStatus.Text != "NotRequired")
                cmd.Parameters.AddWithValue("@visaDate", dtpVisaDate.Value);
            else
                cmd.Parameters.AddWithValue("@visaDate", DBNull.Value);

            cmd.Parameters.AddWithValue("@comments", txtComments.Text.Trim());
            cmd.Parameters.AddWithValue("@commission", numCommission.Value);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Отменить создание бронирования?\nВсе несохраненные данные будут потеряны.",
                "Подтверждение отмены",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private bool SaveBooking()
        {
            try
            {
                if (cmbClient.SelectedItem == null)
                {
                    MessageBox.Show("Выберите клиента!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cmbClient.Focus();
                    return false;
                }

                if (cmbTour.SelectedItem == null)
                {
                    MessageBox.Show("Выберите тур!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cmbTour.Focus();
                    return false;
                }

                if (numPersons.Value < 1)
                {
                    MessageBox.Show("Укажите количество человек!", "Ошибка");
                    numPersons.Focus();
                    return false;
                }

                if (!isEditMode && numPersons.Value > availablePlaces)
                {
                    MessageBox.Show($"Недостаточно мест! Доступно: {availablePlaces}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                ComboBoxItem clientItem = (ComboBoxItem)cmbClient.SelectedItem;
                TourComboBoxItem tourItem = (TourComboBoxItem)cmbTour.SelectedItem;

                int clientId = clientItem.Value;
                int tourId = tourItem.Value;
                int persons = (int)numPersons.Value;
                decimal totalPrice = tourPricePerPerson * persons;

                if (isEditMode)
                {
                    UpdateBooking(clientId, tourId, persons, totalPrice, tourItem);
                }
                else
                {
                    CreateBooking(clientId, tourId, persons, totalPrice, tourItem);
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
                return false;
            }
        }

        private void LoadBookingData()
        {
            try
            {
                string query = @"SELECT b.*, c.FullName AS ClientName, t.TourName 
                               FROM Bookings b
                               JOIN Clients c ON b.ClientId = c.ClientId
                               JOIN Tours t ON b.TourId = t.TourId
                               WHERE b.BookingId = @id";

                SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection);
                cmd.Parameters.AddWithValue("@id", bookingId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int clientId = reader.GetInt32(reader.GetOrdinal("ClientId"));
                        int tourId = reader.GetInt32(reader.GetOrdinal("TourId"));

                        SelectClientById(clientId);
                        SelectTourById(tourId);

                        numPersons.Value = reader.GetInt32(reader.GetOrdinal("PersonCount"));
                        txtComments.Text = reader["ClientComments"].ToString();
                        txtVisaDocs.Text = reader["VisaDocuments"].ToString();

                        SelectComboBoxItem(cmbStatus, reader["Status"].ToString());
                        SelectComboBoxItem(cmbPaymentStatus, reader["PaymentStatus"].ToString());
                        SelectComboBoxItem(cmbVisaStatus, reader["VisaStatus"].ToString());

                        if (reader["PaymentDate"] != DBNull.Value)
                            dtpPaymentDate.Value = Convert.ToDateTime(reader["PaymentDate"]);

                        if (reader["VisaSubmissionDate"] != DBNull.Value)
                            dtpVisaDate.Value = Convert.ToDateTime(reader["VisaSubmissionDate"]);

                        if (reader["Commission"] != DBNull.Value)
                            numCommission.Value = Convert.ToDecimal(reader["Commission"]);

                        CalculateTotalPrice();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }

        private void SelectClientById(int clientId)
        {
            foreach (ComboBoxItem item in cmbClient.Items)
            {
                if (item.Value == clientId)
                {
                    cmbClient.SelectedItem = item;
                    break;
                }
            }
        }

        private void SelectTourById(int tourId)
        {
            foreach (TourComboBoxItem item in cmbTour.Items)
            {
                if (item.Value == tourId)
                {
                    cmbTour.SelectedItem = item;
                    tourPricePerPerson = item.Price;
                    availablePlaces = item.AvailablePlaces;
                    lblPricePerPerson.Text = $"{tourPricePerPerson:C}";
                    break;
                }
            }
        }

        private void SelectComboBoxItem(ComboBox comboBox, string value)
        {
            for (int i = 0; i < comboBox.Items.Count; i++)
            {
                if (comboBox.Items[i].ToString() == value)
                {
                    comboBox.SelectedIndex = i;
                    break;
                }
            }
        }

        private void BookingEditForm_Load(object sender, EventArgs e)
        {
            InitializeForm();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (cmbClient.SelectedItem == null)
                {
                    MessageBox.Show("Выберите клиента!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cmbClient.Focus();
                    return;
                }

                if (cmbTour.SelectedItem == null)
                {
                    MessageBox.Show("Выберите тур!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cmbTour.Focus();
                    return;
                }

                if (numPersons.Value < 1)
                {
                    MessageBox.Show("Укажите количество человек!", "Ошибка");
                    numPersons.Focus();
                    return;
                }

                if (!isEditMode && numPersons.Value > availablePlaces)
                {
                    MessageBox.Show($"Недостаточно мест! Доступно: {availablePlaces}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ComboBoxItem clientItem = (ComboBoxItem)cmbClient.SelectedItem;
                TourComboBoxItem tourItem = (TourComboBoxItem)cmbTour.SelectedItem;

                int clientId = clientItem.Value;
                int tourId = tourItem.Value;
                int persons = (int)numPersons.Value;
                decimal totalPrice = tourPricePerPerson * persons;

                if (isEditMode)
                {
                    UpdateBooking(clientId, tourId, persons, totalPrice, tourItem);
                }
                else
                {
                    CreateBooking(clientId, tourId, persons, totalPrice, tourItem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}\n\n" +
                               $"Подробности: {ex.StackTrace}",
                               "Критическая ошибка",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите отменить создание бронирования?\n" +
                "Все несохраненные данные будут потеряны.",
                "Подтверждение отмены",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void lblManager_Click(object sender, EventArgs e)
        {
            if (Session.CurrentUser != null)
            {
                MessageBox.Show(
                    $"Менеджер: {Session.CurrentUser.FullName}\n" +
                    $"Роль: {Session.CurrentUser.Role}\n" +
                    $"ID: {Session.CurrentUser.UserId}",
                    "Информация о менеджере",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void LoadDocuments()
        {
            if (bookingId <= 0) return;

            try
            {
                string query = @"SELECT DocumentId, DocumentType, FilePath, 
                FORMAT(GeneratedDate, 'dd.MM.yyyy HH:mm') AS GeneratedDate
               FROM Documents 
               WHERE BookingId = @bookingId
               ORDER BY GeneratedDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                {
                    cmd.Parameters.AddWithValue("@bookingId", bookingId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dgvDocuments.Rows.Clear();
                        while (reader.Read())
                        {
                            dgvDocuments.Rows.Add(
                                reader["DocumentType"].ToString(),
                                reader["FilePath"].ToString(),
                                reader["GeneratedDate"].ToString()
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки документов: {ex.Message}", "Ошибка");
            }
        }

        private void btnAddDocument_Click(object sender, EventArgs e)
        {
            if (bookingId <= 0)
            {
                MessageBox.Show("Сначала сохраните бронирование!", "Ошибка");
                return;
            }

            if (cmbDocumentType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип документа!", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDocumentPath.Text))
            {
                MessageBox.Show("Выберите файл!", "Ошибка");
                return;
            }

            try
            {
                string query = @"INSERT INTO Documents (BookingId, DocumentType, FilePath, GeneratedDate)
                       VALUES (@bookingId, @docType, @filePath, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                {
                    cmd.Parameters.AddWithValue("@bookingId", bookingId);
                    cmd.Parameters.AddWithValue("@docType", cmbDocumentType.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@filePath", txtDocumentPath.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Документ добавлен!", "Успех");

                    txtDocumentPath.Clear();
                    LoadDocuments();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления документа: {ex.Message}", "Ошибка");
            }
        }

        private void btnBrowseDocument_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Все файлы (*.*)|*.*|PDF файлы (*.pdf)|*.pdf|Документы Word (*.doc;*.docx)|*.doc;*.docx|Изображения (*.jpg;*.png)|*.jpg;*.png";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtDocumentPath.Text = openFileDialog.FileName;
                }
            }
        }

        private void btnViewDocument_Click(object sender, EventArgs e)
        {
            if (dgvDocuments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите документ для просмотра!", "Ошибка");
                return;
            }

            string filePath = dgvDocuments.SelectedRows[0].Cells["colFilePath"].Value?.ToString();

            if (string.IsNullOrEmpty(filePath))
            {
                MessageBox.Show("Путь к файлу не указан!", "Ошибка");
                return;
            }

            if (File.Exists(filePath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось открыть файл: {ex.Message}", "Ошибка");
                }
            }
            else
            {
                MessageBox.Show($"Файл не найден по пути:\n{filePath}", "Ошибка");
            }
        }

        private void btnDeleteDocument_Click(object sender, EventArgs e)
        {
            if (dgvDocuments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите документ для удаления!", "Ошибка");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Удалить выбранный документ?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DataGridViewRow row = dgvDocuments.SelectedRows[0];
                    string filePath = row.Cells["colFilePath"].Value?.ToString();
                    string documentType = row.Cells["colDocumentType"].Value?.ToString();

                    if (string.IsNullOrEmpty(filePath))
                    {
                        MessageBox.Show("Не удалось определить путь к файлу", "Ошибка");
                        return;
                    }

                    string query = @"DELETE FROM Documents 
                           WHERE BookingId = @bookingId 
                           AND FilePath = @filePath";

                    using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                    {
                        cmd.Parameters.AddWithValue("@bookingId", bookingId);
                        cmd.Parameters.AddWithValue("@filePath", filePath);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            try
                            {
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                            }
                            catch
                            {
                            }

                            MessageBox.Show("Документ удален!", "Успех");
                            LoadDocuments();
                        }
                        else
                        {
                            MessageBox.Show("Документ не найден в базе данных", "Ошибка");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка");
                }
            }
        }

        public void SetBookingIdForView(int bookingId)
        {
            this.bookingId = bookingId;
            this.isEditMode = true;

            LoadBookingData();
            EnableAllEditing();

            this.Text = $"Редактирование бронирования #{bookingId}";
        }

        public void SetReadOnlyMode(bool readOnly)
        {

            if (readOnly)
            {

            }
            else
            {
                EnableAllEditing();
            }
        }

        public void SelectDocumentsTab()
        {
            foreach (TabPage tab in tabControlBooking.TabPages)
            {
                if (tab.Name == "Дополнительно" ||
                    tab.Text == "Документы" ||
                    tab.Text.Contains("Документ"))
                {
                    tabControlBooking.SelectedTab = tab;
                    break;
                }
            }
        }

        public BookingEditForm(int bookingId) : this()
        {
            this.bookingId = bookingId;
            this.isEditMode = bookingId > 0;

            if (isEditMode)
            {
                LoadBookingData();
            }
        }

        private void EnableAllEditing()
        {
            if (isEditMode && bookingId > 0)
            {
                cmbClient.Enabled = false;
                cmbTour.Enabled = false;
                numPersons.Enabled = false;
            }
            else
            {
                cmbClient.Enabled = true;
                cmbTour.Enabled = true;
                numPersons.Enabled = true;
            }

            cmbStatus.Enabled = true;
            cmbPaymentStatus.Enabled = true;
            cmbVisaStatus.Enabled = true;
            txtComments.ReadOnly = false;
            txtVisaDocs.ReadOnly = false;
            numCommission.Enabled = true;
            dtpPaymentDate.Enabled = true;
            dtpVisaDate.Enabled = true;
            btnSave.Visible = true;
            btnSaveAndClose.Visible = true;

            EnableAllTabs();
        }

        private void EnableAllTabs()
        {
            foreach (TabPage tab in tabControlBooking.TabPages)
            {
                tab.Enabled = true;
            }
        }
    }

    public class ComboBoxItem
    {
        public string Text { get; set; }
        public int Value { get; set; }

        public ComboBoxItem(string text, int value)
        {
            Text = text;
            Value = value;
        }

        public override string ToString()
        {
            return Text;
        }
    }

    public class TourComboBoxItem : ComboBoxItem
    {
        public decimal Price { get; set; }
        public int AvailablePlaces { get; set; }

        public TourComboBoxItem(string text, int value, decimal price, int availablePlaces)
            : base(text, value)
        {
            Price = price;
            AvailablePlaces = availablePlaces;
        }
    }
}
