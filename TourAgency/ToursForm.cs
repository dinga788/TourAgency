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
    public partial class ToursForm: Form
    {
        public ToursForm()
        {
            InitializeComponent();
            LoadFilters();
        }

        private void LoadFilters()
        {

        }

        private void ToursForm_Load(object sender, EventArgs e)
        {
            LoadTours();
        }

        private void LoadTours()
        {
            try
            {
                string query = @"
                    SELECT 
                        t.TourId,
                        t.TourName,
                        c.CountryName as Страна,
                        t.StartDate as [Дата начала],
                        t.EndDate as [Дата окончания],
                        t.PricePerPerson as Цена,
                        t.AvailablePlaces as Места,
                        CASE 
                            WHEN t.IsActive = 1 AND t.AvailablePlaces > 0 THEN 'Активен'
                            WHEN t.AvailablePlaces <= 0 THEN 'Нет мест'
                            ELSE 'Не активен'
                        END as Статус,
                        op.OperatorName as Туроператор
                    FROM Tours t
                    LEFT JOIN Countries c ON t.CountryId = c.CountryId
                    LEFT JOIN TourOperators op ON t.OperatorId = op.OperatorId
                    ORDER BY t.StartDate, t.TourName";

                using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                {
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    dgvTours.DataSource = dt;

                    int activeTours = 0;
                    int availablePlaces = 0;

                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["Статус"].ToString() == "Активен")
                            activeTours++;

                        if (row["Места"] != DBNull.Value)
                            availablePlaces += Convert.ToInt32(row["Места"]);
                    }

                    lblTourCount.Text = $"Туров: {dt.Rows.Count} | Активных: {activeTours} | Свободных мест: {availablePlaces}";
                    lblTourCount.ForeColor = dt.Rows.Count > 0 ? Color.DarkGreen : Color.DarkRed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки туров: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ShowTourEditForm(0);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите тур для редактирования",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int tourId = GetSelectedTourId();
            ShowTourEditForm(tourId);
        }

        private void ShowTourEditForm(int tourId = 0)
        {
            bool isEditMode = tourId > 0;

            Form editForm = new Form();
            editForm.Text = isEditMode ? "Редактирование тура" : "Новый тур";
            editForm.Size = new Size(500, 550);
            editForm.StartPosition = FormStartPosition.CenterParent;
            editForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            editForm.MaximizeBox = false;
            editForm.MinimizeBox = false;

            int yPos = 20;
            int labelWidth = 130;
            int controlX = 150;

            Label lblName = new Label()
            {
                Text = "Название тура:",
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 20)
            };

            TextBox txtTourName = new TextBox()
            {
                Location = new Point(controlX, yPos),
                Size = new Size(300, 25)
            };

            yPos += 40;

            Label lblCountry = new Label()
            {
                Text = "Страна:",
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 20)
            };

            ComboBox cmbCountry = new ComboBox()
            {
                Location = new Point(controlX, yPos),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            yPos += 40;

            Label lblOperator = new Label()
            {
                Text = "Туроператор:",
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 20)
            };

            ComboBox cmbOperator = new ComboBox()
            {
                Location = new Point(controlX, yPos),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            yPos += 40;

            Label lblHotel = new Label()
            {
                Text = "Отель:",
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 20)
            };

            ComboBox cmbHotel = new ComboBox()
            {
                Location = new Point(controlX, yPos),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            yPos += 40;

            Label lblStartDate = new Label()
            {
                Text = "Дата начала:",
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 20)
            };

            DateTimePicker dtpStartDate = new DateTimePicker()
            {
                Location = new Point(controlX, yPos),
                Size = new Size(150, 25),
                Format = DateTimePickerFormat.Short
            };

            yPos += 40;

            Label lblEndDate = new Label()
            {
                Text = "Дата окончания:",
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 20)
            };

            DateTimePicker dtpEndDate = new DateTimePicker()
            {
                Location = new Point(controlX, yPos),
                Size = new Size(150, 25),
                Format = DateTimePickerFormat.Short
            };

            yPos += 40;

            Label lblPrice = new Label()
            {
                Text = "Цена (руб.):",
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 20)
            };

            TextBox txtPrice = new TextBox()
            {
                Location = new Point(controlX, yPos),
                Size = new Size(150, 25)
            };

            yPos += 40;

            Label lblPlaces = new Label()
            {
                Text = "Количество мест:",
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 20)
            };

            NumericUpDown nudPlaces = new NumericUpDown()
            {
                Location = new Point(controlX, yPos),
                Size = new Size(100, 25),
                Minimum = 1,
                Maximum = 1000,
                Value = 10
            };

            yPos += 40;

            CheckBox chkActive = new CheckBox()
            {
                Text = "Тур активен",
                Location = new Point(20, yPos),
                Size = new Size(150, 25),
                Checked = true
            };

            yPos += 40;

            Button btnSave = new Button()
            {
                Text = "Сохранить",
                Location = new Point(150, yPos),
                Size = new Size(100, 30),
                DialogResult = DialogResult.OK
            };

            Button btnCancel = new Button()
            {
                Text = "Отмена",
                Location = new Point(260, yPos),
                Size = new Size(100, 30),
                DialogResult = DialogResult.Cancel
            };

            try
            {
                string countriesQuery = "SELECT CountryId, CountryName FROM Countries ORDER BY CountryName";
                using (SqlCommand cmd = new SqlCommand(countriesQuery, DatabaseHelper.Connection))
                {
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    cmbCountry.DisplayMember = "CountryName";
                    cmbCountry.ValueMember = "CountryId";
                    cmbCountry.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки стран: {ex.Message}", "Ошибка");
            }

            try
            {
                string operatorsQuery = "SELECT OperatorId, OperatorName FROM TourOperators ORDER BY OperatorName";
                using (SqlCommand cmd = new SqlCommand(operatorsQuery, DatabaseHelper.Connection))
                {
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    cmbOperator.DisplayMember = "OperatorName";
                    cmbOperator.ValueMember = "OperatorId";
                    cmbOperator.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки туроператоров: {ex.Message}", "Ошибка");
            }

            try
            {
                string hotelsQuery = "SELECT HotelId, HotelName FROM Hotels ORDER BY HotelName";
                using (SqlCommand cmd = new SqlCommand(hotelsQuery, DatabaseHelper.Connection))
                {
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    cmbHotel.DisplayMember = "HotelName";
                    cmbHotel.ValueMember = "HotelId";
                    cmbHotel.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отелей: {ex.Message}", "Ошибка");
            }

            if (isEditMode)
            {
                try
                {
                    string query = "SELECT * FROM Tours WHERE TourId = @tourId";
                    using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                    {
                        cmd.Parameters.AddWithValue("@tourId", tourId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtTourName.Text = reader["TourName"].ToString();

                                if (reader["CountryId"] != DBNull.Value)
                                    cmbCountry.SelectedValue = reader["CountryId"];

                                if (reader["OperatorId"] != DBNull.Value)
                                    cmbOperator.SelectedValue = reader["OperatorId"];

                                if (reader["HotelId"] != DBNull.Value)
                                    cmbHotel.SelectedValue = reader["HotelId"];

                                if (reader["StartDate"] != DBNull.Value)
                                    dtpStartDate.Value = Convert.ToDateTime(reader["StartDate"]);

                                if (reader["EndDate"] != DBNull.Value)
                                    dtpEndDate.Value = Convert.ToDateTime(reader["EndDate"]);

                                txtPrice.Text = reader["PricePerPerson"].ToString();
                                nudPlaces.Value = Convert.ToDecimal(reader["AvailablePlaces"]);
                                chkActive.Checked = Convert.ToBoolean(reader["IsActive"]);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
                }
            }

            btnSave.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtTourName.Text))
                {
                    MessageBox.Show("Введите название тура", "Ошибка");
                    return;
                }

                if (cmbOperator.SelectedValue == null)
                {
                    MessageBox.Show("Выберите туроператора", "Ошибка");
                    return;
                }

                if (cmbCountry.SelectedValue == null)
                {
                    MessageBox.Show("Выберите страну", "Ошибка");
                    return;
                }

                if (cmbHotel.SelectedValue == null)
                {
                    MessageBox.Show("Выберите отель", "Ошибка");
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Введите корректную цену", "Ошибка");
                    return;
                }

                if (dtpEndDate.Value < dtpStartDate.Value)
                {
                    MessageBox.Show("Дата окончания не может быть раньше даты начала", "Ошибка");
                    return;
                }

                try
                {
                    if (isEditMode)
                    {
                        string query = @"
                    UPDATE Tours SET 
                        TourName = @name,
                        CountryId = @countryId,
                        OperatorId = @operatorId,
                        HotelId = @hotelId,
                        StartDate = @startDate,
                        EndDate = @endDate,
                        PricePerPerson = @price,
                        AvailablePlaces = @places,
                        IsActive = @active
                    WHERE TourId = @tourId";

                        using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                        {
                            cmd.Parameters.AddWithValue("@tourId", tourId);
                            cmd.Parameters.AddWithValue("@name", txtTourName.Text);
                            cmd.Parameters.AddWithValue("@countryId", cmbCountry.SelectedValue);
                            cmd.Parameters.AddWithValue("@operatorId", cmbOperator.SelectedValue);
                            cmd.Parameters.AddWithValue("@hotelId", cmbHotel.SelectedValue);
                            cmd.Parameters.AddWithValue("@startDate", dtpStartDate.Value);
                            cmd.Parameters.AddWithValue("@endDate", dtpEndDate.Value);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@places", (int)nudPlaces.Value);
                            cmd.Parameters.AddWithValue("@active", chkActive.Checked);

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Тур обновлен!", "Успех");
                        }
                    }
                    else
                    {
                        string query = @"
                    INSERT INTO Tours (
                        TourName, CountryId, OperatorId, HotelId, StartDate, EndDate,
                        PricePerPerson, AvailablePlaces, IsActive
                    ) VALUES (
                        @name, @countryId, @operatorId, @hotelId, @startDate, @endDate,
                        @price, @places, @active
                    )";

                        using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                        {
                            cmd.Parameters.AddWithValue("@name", txtTourName.Text);
                            cmd.Parameters.AddWithValue("@countryId", cmbCountry.SelectedValue);
                            cmd.Parameters.AddWithValue("@operatorId", cmbOperator.SelectedValue);
                            cmd.Parameters.AddWithValue("@hotelId", cmbHotel.SelectedValue);
                            cmd.Parameters.AddWithValue("@startDate", dtpStartDate.Value);
                            cmd.Parameters.AddWithValue("@endDate", dtpEndDate.Value);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@places", (int)nudPlaces.Value);
                            cmd.Parameters.AddWithValue("@active", chkActive.Checked);

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Тур добавлен!", "Успех");
                        }
                    }

                    editForm.DialogResult = DialogResult.OK;
                    editForm.Close();
                    LoadTours();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
                }
            };

            btnCancel.Click += (s, ev) =>
            {
                editForm.DialogResult = DialogResult.Cancel;
                editForm.Close();
            };

            editForm.Controls.Add(lblName);
            editForm.Controls.Add(txtTourName);
            editForm.Controls.Add(lblCountry);
            editForm.Controls.Add(cmbCountry);
            editForm.Controls.Add(lblOperator);
            editForm.Controls.Add(cmbOperator);
            editForm.Controls.Add(lblHotel);
            editForm.Controls.Add(cmbHotel);
            editForm.Controls.Add(lblStartDate);
            editForm.Controls.Add(dtpStartDate);
            editForm.Controls.Add(lblEndDate);
            editForm.Controls.Add(dtpEndDate);
            editForm.Controls.Add(lblPrice);
            editForm.Controls.Add(txtPrice);
            editForm.Controls.Add(lblPlaces);
            editForm.Controls.Add(nudPlaces);
            editForm.Controls.Add(chkActive);
            editForm.Controls.Add(btnSave);
            editForm.Controls.Add(btnCancel);
            editForm.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите тур для удаления",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int tourId = GetSelectedTourId();
            string tourName = GetSelectedTourName();

            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить тур:\n\n" +
                $"{tourName}\n\n" +
                "Внимание: если на тур есть бронирования, удаление будет невозможно.",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                DeleteTour(tourId, tourName);
            }
        }

        private void DeleteTour(int tourId, string tourName)
        {
            try
            {
                string checkQuery = "SELECT COUNT(*) FROM Bookings WHERE TourId = @tourId";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, DatabaseHelper.Connection))
                {
                    checkCmd.Parameters.AddWithValue("@tourId", tourId);
                    int bookingsCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (bookingsCount > 0)
                    {
                        MessageBox.Show(
                            $"Нельзя удалить тур!\n\n" +
                            $"На тур '{tourName}' есть {bookingsCount} бронирований.\n" +
                            "Сначала удалите или перепривяжите бронирования.",
                            "Ошибка удаления",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }
                }

                string deleteQuery = "DELETE FROM Tours WHERE TourId = @tourId";
                using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, DatabaseHelper.Connection))
                {
                    deleteCmd.Parameters.AddWithValue("@tourId", tourId);
                    int rowsAffected = deleteCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Тур '{tourName}' успешно удален",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTours();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadTours();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchTours();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadTours();
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SearchTours();
                e.Handled = true;
            }
        }

        private void SearchTours()
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadTours();
                return;
            }

            try
            {
                string query = @"
                    SELECT 
                        t.TourId,
                        t.TourName,
                        c.CountryName as Страна,
                        t.StartDate as [Дата начала],
                        t.EndDate as [Дата окончания],
                        t.PricePerPerson as Цена,
                        t.AvailablePlaces as Места,
                        CASE 
                            WHEN t.IsActive = 1 AND t.AvailablePlaces > 0 THEN 'Активен'
                            WHEN t.AvailablePlaces <= 0 THEN 'Нет мест'
                            ELSE 'Не активен'
                        END as Статус,
                        op.OperatorName as Туроператор
                    FROM Tours t
                    LEFT JOIN Countries c ON t.CountryId = c.CountryId
                    LEFT JOIN TourOperators op ON t.OperatorId = op.OperatorId
                    WHERE t.TourName LIKE @search 
                       OR c.CountryName LIKE @search
                       OR op.OperatorName LIKE @search
                    ORDER BY t.StartDate, t.TourName";

                using (SqlCommand cmd = new SqlCommand(query, DatabaseHelper.Connection))
                {
                    cmd.Parameters.AddWithValue("@search", $"%{searchText}%");

                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    dgvTours.DataSource = dt;

                    int foundCount = dt.Rows.Count;
                    lblTourCount.Text = $"Найдено туров: {foundCount}";
                    lblTourCount.ForeColor = foundCount > 0 ? Color.DarkBlue : Color.DarkRed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewBookings_Click(object sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите тур для просмотра бронирований",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int tourId = GetSelectedTourId();
            string tourName = GetSelectedTourName();

            MessageBox.Show($"Бронирования на тур:\n\n" +
                           $"{tourName}\n" +
                           $"ID тура: {tourId}\n\n" +
                           "Можно добавить фильтр в BookingsForm по ID тура",
                           "Информация о бронированиях",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Information);
        }


        private int GetSelectedTourId()
        {
            if (dgvTours.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvTours.SelectedRows[0];
                if (row.Cells["colTourId"].Value != null)
                {
                    return Convert.ToInt32(row.Cells["colTourId"].Value);
                }
            }
            return 0;
        }

        private string GetSelectedTourName()
        {
            if (dgvTours.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvTours.SelectedRows[0];
                if (row.Cells["colTourName"].Value != null)
                {
                    return row.Cells["colTourName"].Value.ToString();
                }
            }
            return "Неизвестно";
        }


        private void dgvTours_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdit_Click(sender, e);
            }
        }

        private void dgvTours_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dgvTours.SelectedRows.Count > 0;
            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
            btnViewBookings.Enabled = hasSelection;
        }
    }
}
