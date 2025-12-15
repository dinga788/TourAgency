namespace TourAgency
{
    partial class BookingEditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControlBooking = new System.Windows.Forms.TabControl();
            this.tabPageMain = new System.Windows.Forms.TabPage();
            this.groupBoxStatuses = new System.Windows.Forms.GroupBox();
            this.dtpVisaDate = new System.Windows.Forms.DateTimePicker();
            this.label10 = new System.Windows.Forms.Label();
            this.dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbVisaStatus = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbPaymentStatus = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBoxClientTour = new System.Windows.Forms.GroupBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblPricePerPerson = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.numPersons = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.btnSelectTour = new System.Windows.Forms.Button();
            this.cmbTour = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSelectClient = new System.Windows.Forms.Button();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPageDetails = new System.Windows.Forms.TabPage();
            this.label11 = new System.Windows.Forms.Label();
            this.numCommission = new System.Windows.Forms.NumericUpDown();
            this.txtVisaDocs = new System.Windows.Forms.TextBox();
            this.txtComments = new System.Windows.Forms.TextBox();
            this.Дополнительно = new System.Windows.Forms.TabPage();
            this.groupBoxDocumentInfo = new System.Windows.Forms.GroupBox();
            this.btnBrowseDocument = new System.Windows.Forms.Button();
            this.txtDocumentPath = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbDocumentType = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBoxDocuments = new System.Windows.Forms.GroupBox();
            this.btnViewDocument = new System.Windows.Forms.Button();
            this.btnDeleteDocument = new System.Windows.Forms.Button();
            this.btnAddDocument = new System.Windows.Forms.Button();
            this.dgvDocuments = new System.Windows.Forms.DataGridView();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnSaveAndClose = new System.Windows.Forms.Button();
            this.btnSaveAndContinue = new System.Windows.Forms.Button();
            this.lblManager = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.colDocumentType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFilePath = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGeneratedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControlBooking.SuspendLayout();
            this.tabPageMain.SuspendLayout();
            this.groupBoxStatuses.SuspendLayout();
            this.groupBoxClientTour.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPersons)).BeginInit();
            this.tabPageDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCommission)).BeginInit();
            this.Дополнительно.SuspendLayout();
            this.groupBoxDocumentInfo.SuspendLayout();
            this.groupBoxDocuments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControlBooking
            // 
            this.tabControlBooking.Controls.Add(this.tabPageMain);
            this.tabControlBooking.Controls.Add(this.tabPageDetails);
            this.tabControlBooking.Controls.Add(this.Дополнительно);
            this.tabControlBooking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlBooking.Location = new System.Drawing.Point(0, 0);
            this.tabControlBooking.Name = "tabControlBooking";
            this.tabControlBooking.SelectedIndex = 0;
            this.tabControlBooking.Size = new System.Drawing.Size(684, 561);
            this.tabControlBooking.TabIndex = 0;
            // 
            // tabPageMain
            // 
            this.tabPageMain.Controls.Add(this.groupBoxStatuses);
            this.tabPageMain.Controls.Add(this.groupBoxClientTour);
            this.tabPageMain.Location = new System.Drawing.Point(4, 22);
            this.tabPageMain.Name = "tabPageMain";
            this.tabPageMain.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageMain.Size = new System.Drawing.Size(676, 535);
            this.tabPageMain.TabIndex = 0;
            this.tabPageMain.Text = "Основное";
            this.tabPageMain.UseVisualStyleBackColor = true;
            // 
            // groupBoxStatuses
            // 
            this.groupBoxStatuses.Controls.Add(this.dtpVisaDate);
            this.groupBoxStatuses.Controls.Add(this.label10);
            this.groupBoxStatuses.Controls.Add(this.dtpPaymentDate);
            this.groupBoxStatuses.Controls.Add(this.label9);
            this.groupBoxStatuses.Controls.Add(this.cmbVisaStatus);
            this.groupBoxStatuses.Controls.Add(this.label8);
            this.groupBoxStatuses.Controls.Add(this.cmbPaymentStatus);
            this.groupBoxStatuses.Controls.Add(this.label7);
            this.groupBoxStatuses.Controls.Add(this.cmbStatus);
            this.groupBoxStatuses.Controls.Add(this.label6);
            this.groupBoxStatuses.Location = new System.Drawing.Point(20, 230);
            this.groupBoxStatuses.Name = "groupBoxStatuses";
            this.groupBoxStatuses.Size = new System.Drawing.Size(650, 150);
            this.groupBoxStatuses.TabIndex = 1;
            this.groupBoxStatuses.TabStop = false;
            this.groupBoxStatuses.Text = "Статусы";
            // 
            // dtpVisaDate
            // 
            this.dtpVisaDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpVisaDate.Location = new System.Drawing.Point(150, 110);
            this.dtpVisaDate.Name = "dtpVisaDate";
            this.dtpVisaDate.Size = new System.Drawing.Size(150, 20);
            this.dtpVisaDate.TabIndex = 9;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(20, 110);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(115, 13);
            this.label10.TabIndex = 8;
            this.label10.Text = "Дата подачи на визу:";
            // 
            // dtpPaymentDate
            // 
            this.dtpPaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPaymentDate.Location = new System.Drawing.Point(400, 70);
            this.dtpPaymentDate.Name = "dtpPaymentDate";
            this.dtpPaymentDate.Size = new System.Drawing.Size(150, 20);
            this.dtpPaymentDate.TabIndex = 7;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(300, 70);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 13);
            this.label9.TabIndex = 6;
            this.label9.Text = "Дата оплаты:";
            // 
            // cmbVisaStatus
            // 
            this.cmbVisaStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVisaStatus.FormattingEnabled = true;
            this.cmbVisaStatus.Items.AddRange(new object[] {
            "NotRequired",
            "NotStarted",
            "InProgress",
            "Completed",
            "Denied"});
            this.cmbVisaStatus.Location = new System.Drawing.Point(120, 70);
            this.cmbVisaStatus.Name = "cmbVisaStatus";
            this.cmbVisaStatus.Size = new System.Drawing.Size(150, 21);
            this.cmbVisaStatus.TabIndex = 5;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 70);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(73, 13);
            this.label8.TabIndex = 4;
            this.label8.Text = "Статус визы:";
            // 
            // cmbPaymentStatus
            // 
            this.cmbPaymentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentStatus.FormattingEnabled = true;
            this.cmbPaymentStatus.Items.AddRange(new object[] {
            "Pending",
            "Paid",
            "Failed",
            "Refunded"});
            this.cmbPaymentStatus.Location = new System.Drawing.Point(400, 30);
            this.cmbPaymentStatus.Name = "cmbPaymentStatus";
            this.cmbPaymentStatus.Size = new System.Drawing.Size(150, 21);
            this.cmbPaymentStatus.TabIndex = 3;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(300, 30);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(84, 13);
            this.label7.TabIndex = 2;
            this.label7.Text = "Статус оплаты:";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "New",
            "Confirmed",
            "Paid  ",
            "Cancelled",
            "Completed"});
            this.cmbStatus.Location = new System.Drawing.Point(120, 30);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(120, 21);
            this.cmbStatus.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 30);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Статус брони:";
            // 
            // groupBoxClientTour
            // 
            this.groupBoxClientTour.Controls.Add(this.btnCalculate);
            this.groupBoxClientTour.Controls.Add(this.lblTotalPrice);
            this.groupBoxClientTour.Controls.Add(this.label5);
            this.groupBoxClientTour.Controls.Add(this.lblPricePerPerson);
            this.groupBoxClientTour.Controls.Add(this.label4);
            this.groupBoxClientTour.Controls.Add(this.numPersons);
            this.groupBoxClientTour.Controls.Add(this.label3);
            this.groupBoxClientTour.Controls.Add(this.btnSelectTour);
            this.groupBoxClientTour.Controls.Add(this.cmbTour);
            this.groupBoxClientTour.Controls.Add(this.label2);
            this.groupBoxClientTour.Controls.Add(this.btnSelectClient);
            this.groupBoxClientTour.Controls.Add(this.cmbClient);
            this.groupBoxClientTour.Controls.Add(this.label1);
            this.groupBoxClientTour.Location = new System.Drawing.Point(20, 20);
            this.groupBoxClientTour.Name = "groupBoxClientTour";
            this.groupBoxClientTour.Size = new System.Drawing.Size(650, 200);
            this.groupBoxClientTour.TabIndex = 0;
            this.groupBoxClientTour.TabStop = false;
            this.groupBoxClientTour.Text = "Клиент и тур";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.PeachPuff;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Location = new System.Drawing.Point(20, 150);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(150, 30);
            this.btnCalculate.TabIndex = 12;
            this.btnCalculate.Text = "Рассчитать стоимость";
            this.btnCalculate.UseVisualStyleBackColor = false;
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalPrice.Location = new System.Drawing.Point(430, 140);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(30, 20);
            this.lblTotalPrice.TabIndex = 11;
            this.lblTotalPrice.Text = "0 ₽";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(300, 140);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Общая стоимость:";
            // 
            // lblPricePerPerson
            // 
            this.lblPricePerPerson.AutoSize = true;
            this.lblPricePerPerson.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPricePerPerson.Location = new System.Drawing.Point(430, 110);
            this.lblPricePerPerson.Name = "lblPricePerPerson";
            this.lblPricePerPerson.Size = new System.Drawing.Size(24, 16);
            this.lblPricePerPerson.TabIndex = 9;
            this.lblPricePerPerson.Text = "0 ₽";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(300, 110);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Цена за человека:";
            // 
            // numPersons
            // 
            this.numPersons.Location = new System.Drawing.Point(180, 110);
            this.numPersons.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numPersons.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPersons.Name = "numPersons";
            this.numPersons.Size = new System.Drawing.Size(80, 20);
            this.numPersons.TabIndex = 7;
            this.numPersons.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Количество человек: *";
            // 
            // btnSelectTour
            // 
            this.btnSelectTour.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSelectTour.Location = new System.Drawing.Point(410, 70);
            this.btnSelectTour.Name = "btnSelectTour";
            this.btnSelectTour.Size = new System.Drawing.Size(80, 25);
            this.btnSelectTour.TabIndex = 5;
            this.btnSelectTour.Text = "Выбрать...";
            this.btnSelectTour.UseVisualStyleBackColor = true;
            // 
            // cmbTour
            // 
            this.cmbTour.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTour.FormattingEnabled = true;
            this.cmbTour.Location = new System.Drawing.Point(100, 70);
            this.cmbTour.Name = "cmbTour";
            this.cmbTour.Size = new System.Drawing.Size(300, 21);
            this.cmbTour.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Тур: *";
            // 
            // btnSelectClient
            // 
            this.btnSelectClient.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSelectClient.Location = new System.Drawing.Point(410, 30);
            this.btnSelectClient.Name = "btnSelectClient";
            this.btnSelectClient.Size = new System.Drawing.Size(80, 25);
            this.btnSelectClient.TabIndex = 2;
            this.btnSelectClient.Text = "Выбрать...";
            this.btnSelectClient.UseVisualStyleBackColor = true;
            // 
            // cmbClient
            // 
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Location = new System.Drawing.Point(100, 30);
            this.cmbClient.Name = "cmbClient";
            this.cmbClient.Size = new System.Drawing.Size(300, 21);
            this.cmbClient.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Клиент: *";
            // 
            // tabPageDetails
            // 
            this.tabPageDetails.Controls.Add(this.label11);
            this.tabPageDetails.Controls.Add(this.numCommission);
            this.tabPageDetails.Controls.Add(this.txtVisaDocs);
            this.tabPageDetails.Controls.Add(this.txtComments);
            this.tabPageDetails.Location = new System.Drawing.Point(4, 22);
            this.tabPageDetails.Name = "tabPageDetails";
            this.tabPageDetails.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageDetails.Size = new System.Drawing.Size(676, 535);
            this.tabPageDetails.TabIndex = 1;
            this.tabPageDetails.Text = "Дополнительно";
            this.tabPageDetails.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(130, 263);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(78, 13);
            this.label11.TabIndex = 3;
            this.label11.Text = "Комиссия (%):";
            // 
            // numCommission
            // 
            this.numCommission.Location = new System.Drawing.Point(20, 260);
            this.numCommission.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numCommission.Name = "numCommission";
            this.numCommission.Size = new System.Drawing.Size(100, 20);
            this.numCommission.TabIndex = 2;
            this.numCommission.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // txtVisaDocs
            // 
            this.txtVisaDocs.Location = new System.Drawing.Point(20, 140);
            this.txtVisaDocs.Multiline = true;
            this.txtVisaDocs.Name = "txtVisaDocs";
            this.txtVisaDocs.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtVisaDocs.Size = new System.Drawing.Size(640, 100);
            this.txtVisaDocs.TabIndex = 1;
            // 
            // txtComments
            // 
            this.txtComments.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtComments.Location = new System.Drawing.Point(20, 20);
            this.txtComments.Multiline = true;
            this.txtComments.Name = "txtComments";
            this.txtComments.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtComments.Size = new System.Drawing.Size(640, 100);
            this.txtComments.TabIndex = 0;
            // 
            // Дополнительно
            // 
            this.Дополнительно.Controls.Add(this.groupBoxDocumentInfo);
            this.Дополнительно.Controls.Add(this.groupBoxDocuments);
            this.Дополнительно.Location = new System.Drawing.Point(4, 22);
            this.Дополнительно.Name = "Дополнительно";
            this.Дополнительно.Size = new System.Drawing.Size(676, 535);
            this.Дополнительно.TabIndex = 2;
            this.Дополнительно.Text = "Документы";
            this.Дополнительно.UseVisualStyleBackColor = true;
            // 
            // groupBoxDocumentInfo
            // 
            this.groupBoxDocumentInfo.Controls.Add(this.btnBrowseDocument);
            this.groupBoxDocumentInfo.Controls.Add(this.txtDocumentPath);
            this.groupBoxDocumentInfo.Controls.Add(this.label13);
            this.groupBoxDocumentInfo.Controls.Add(this.cmbDocumentType);
            this.groupBoxDocumentInfo.Controls.Add(this.label12);
            this.groupBoxDocumentInfo.Location = new System.Drawing.Point(20, 240);
            this.groupBoxDocumentInfo.Name = "groupBoxDocumentInfo";
            this.groupBoxDocumentInfo.Size = new System.Drawing.Size(640, 150);
            this.groupBoxDocumentInfo.TabIndex = 1;
            this.groupBoxDocumentInfo.TabStop = false;
            this.groupBoxDocumentInfo.Text = "Информация о документе";
            // 
            // btnBrowseDocument
            // 
            this.btnBrowseDocument.BackColor = System.Drawing.Color.PeachPuff;
            this.btnBrowseDocument.FlatAppearance.BorderSize = 0;
            this.btnBrowseDocument.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseDocument.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnBrowseDocument.Location = new System.Drawing.Point(440, 60);
            this.btnBrowseDocument.Name = "btnBrowseDocument";
            this.btnBrowseDocument.Size = new System.Drawing.Size(80, 25);
            this.btnBrowseDocument.TabIndex = 4;
            this.btnBrowseDocument.Text = "Обзор...";
            this.btnBrowseDocument.UseVisualStyleBackColor = false;
            this.btnBrowseDocument.Click += new System.EventHandler(this.btnBrowseDocument_Click);
            // 
            // txtDocumentPath
            // 
            this.txtDocumentPath.Location = new System.Drawing.Point(130, 60);
            this.txtDocumentPath.Name = "txtDocumentPath";
            this.txtDocumentPath.ReadOnly = true;
            this.txtDocumentPath.Size = new System.Drawing.Size(300, 20);
            this.txtDocumentPath.TabIndex = 3;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(20, 60);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(39, 13);
            this.label13.TabIndex = 2;
            this.label13.Text = "Файл:";
            // 
            // cmbDocumentType
            // 
            this.cmbDocumentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDocumentType.Items.AddRange(new object[] {
            "Договор",
            "Счет на оплату",
            "Ваучер отеля",
            "Авиабилет",
            "Страховка",
            "Программа тура",
            "Виза",
            "Доверенность",
            "Другое"});
            this.cmbDocumentType.Location = new System.Drawing.Point(130, 25);
            this.cmbDocumentType.Name = "cmbDocumentType";
            this.cmbDocumentType.Size = new System.Drawing.Size(200, 21);
            this.cmbDocumentType.TabIndex = 1;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(20, 25);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(86, 13);
            this.label12.TabIndex = 0;
            this.label12.Text = "Тип документа:";
            // 
            // groupBoxDocuments
            // 
            this.groupBoxDocuments.Controls.Add(this.btnViewDocument);
            this.groupBoxDocuments.Controls.Add(this.btnDeleteDocument);
            this.groupBoxDocuments.Controls.Add(this.btnAddDocument);
            this.groupBoxDocuments.Controls.Add(this.dgvDocuments);
            this.groupBoxDocuments.Location = new System.Drawing.Point(20, 20);
            this.groupBoxDocuments.Name = "groupBoxDocuments";
            this.groupBoxDocuments.Size = new System.Drawing.Size(640, 200);
            this.groupBoxDocuments.TabIndex = 0;
            this.groupBoxDocuments.TabStop = false;
            this.groupBoxDocuments.Text = "Документы по бронированию";
            // 
            // btnViewDocument
            // 
            this.btnViewDocument.BackColor = System.Drawing.Color.RosyBrown;
            this.btnViewDocument.FlatAppearance.BorderSize = 0;
            this.btnViewDocument.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDocument.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnViewDocument.Location = new System.Drawing.Point(340, 160);
            this.btnViewDocument.Name = "btnViewDocument";
            this.btnViewDocument.Size = new System.Drawing.Size(120, 30);
            this.btnViewDocument.TabIndex = 3;
            this.btnViewDocument.Text = "Просмотреть";
            this.btnViewDocument.UseVisualStyleBackColor = false;
            this.btnViewDocument.Click += new System.EventHandler(this.btnViewDocument_Click);
            // 
            // btnDeleteDocument
            // 
            this.btnDeleteDocument.BackColor = System.Drawing.Color.Brown;
            this.btnDeleteDocument.FlatAppearance.BorderSize = 0;
            this.btnDeleteDocument.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteDocument.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnDeleteDocument.Location = new System.Drawing.Point(180, 160);
            this.btnDeleteDocument.Name = "btnDeleteDocument";
            this.btnDeleteDocument.Size = new System.Drawing.Size(150, 30);
            this.btnDeleteDocument.TabIndex = 2;
            this.btnDeleteDocument.Text = "Удалить документ";
            this.btnDeleteDocument.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnDeleteDocument.UseVisualStyleBackColor = false;
            this.btnDeleteDocument.Click += new System.EventHandler(this.btnDeleteDocument_Click);
            // 
            // btnAddDocument
            // 
            this.btnAddDocument.BackColor = System.Drawing.Color.DarkSalmon;
            this.btnAddDocument.FlatAppearance.BorderSize = 0;
            this.btnAddDocument.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDocument.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAddDocument.Location = new System.Drawing.Point(20, 160);
            this.btnAddDocument.Name = "btnAddDocument";
            this.btnAddDocument.Size = new System.Drawing.Size(150, 30);
            this.btnAddDocument.TabIndex = 1;
            this.btnAddDocument.Text = "Добавить документ";
            this.btnAddDocument.UseVisualStyleBackColor = false;
            this.btnAddDocument.Click += new System.EventHandler(this.btnAddDocument_Click);
            // 
            // dgvDocuments
            // 
            this.dgvDocuments.AllowUserToAddRows = false;
            this.dgvDocuments.AllowUserToDeleteRows = false;
            this.dgvDocuments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDocuments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDocumentType,
            this.colFilePath,
            this.colGeneratedDate});
            this.dgvDocuments.Location = new System.Drawing.Point(20, 30);
            this.dgvDocuments.Name = "dgvDocuments";
            this.dgvDocuments.ReadOnly = true;
            this.dgvDocuments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDocuments.Size = new System.Drawing.Size(600, 120);
            this.dgvDocuments.TabIndex = 0;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnSaveAndClose);
            this.panelButtons.Controls.Add(this.btnSaveAndContinue);
            this.panelButtons.Controls.Add(this.lblManager);
            this.panelButtons.Controls.Add(this.btnCancel);
            this.panelButtons.Controls.Add(this.btnSave);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 501);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(684, 60);
            this.panelButtons.TabIndex = 1;
            // 
            // btnSaveAndClose
            // 
            this.btnSaveAndClose.Location = new System.Drawing.Point(229, 15);
            this.btnSaveAndClose.Name = "btnSaveAndClose";
            this.btnSaveAndClose.Size = new System.Drawing.Size(156, 30);
            this.btnSaveAndClose.TabIndex = 4;
            this.btnSaveAndClose.Text = "СОХРАНИТЬ И ЗАКРЫТЬ";
            this.btnSaveAndClose.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnSaveAndClose.UseVisualStyleBackColor = true;
            this.btnSaveAndClose.Click += new System.EventHandler(this.btnSaveAndClose_Click);
            // 
            // btnSaveAndContinue
            // 
            this.btnSaveAndContinue.Location = new System.Drawing.Point(172, 15);
            this.btnSaveAndContinue.Name = "btnSaveAndContinue";
            this.btnSaveAndContinue.Size = new System.Drawing.Size(0, 0);
            this.btnSaveAndContinue.TabIndex = 3;
            this.btnSaveAndContinue.Text = "СОХРАНИТЬ И ПРОДОЛЖИТЬ";
            this.btnSaveAndContinue.UseVisualStyleBackColor = true;
            // 
            // lblManager
            // 
            this.lblManager.AutoSize = true;
            this.lblManager.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblManager.Location = new System.Drawing.Point(20, 20);
            this.lblManager.Name = "lblManager";
            this.lblManager.Size = new System.Drawing.Size(87, 16);
            this.lblManager.TabIndex = 2;
            this.lblManager.Text = "Менеджер: [Имя]";
            this.lblManager.Click += new System.EventHandler(this.lblManager_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCancel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCancel.Location = new System.Drawing.Point(530, 15);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 30);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.DarkOrange;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSave.ForeColor = System.Drawing.Color.Transparent;
            this.btnSave.Location = new System.Drawing.Point(400, 15);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 30);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // colDocumentType
            // 
            this.colDocumentType.HeaderText = "colDocumentType";
            this.colDocumentType.Name = "colDocumentType";
            this.colDocumentType.ReadOnly = true;
            // 
            // colFilePath
            // 
            this.colFilePath.HeaderText = "Путь к файлу";
            this.colFilePath.Name = "colFilePath";
            this.colFilePath.ReadOnly = true;
            // 
            // colGeneratedDate
            // 
            this.colGeneratedDate.HeaderText = "Дата создания";
            this.colGeneratedDate.Name = "colGeneratedDate";
            this.colGeneratedDate.ReadOnly = true;
            // 
            // BookingEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 561);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.tabControlBooking);
            this.Name = "BookingEditForm";
            this.Text = "Бронирование";
            this.Load += new System.EventHandler(this.BookingEditForm_Load);
            this.tabControlBooking.ResumeLayout(false);
            this.tabPageMain.ResumeLayout(false);
            this.groupBoxStatuses.ResumeLayout(false);
            this.groupBoxStatuses.PerformLayout();
            this.groupBoxClientTour.ResumeLayout(false);
            this.groupBoxClientTour.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPersons)).EndInit();
            this.tabPageDetails.ResumeLayout(false);
            this.tabPageDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCommission)).EndInit();
            this.Дополнительно.ResumeLayout(false);
            this.groupBoxDocumentInfo.ResumeLayout(false);
            this.groupBoxDocumentInfo.PerformLayout();
            this.groupBoxDocuments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.panelButtons.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlBooking;
        private System.Windows.Forms.TabPage tabPageMain;
        private System.Windows.Forms.TabPage tabPageDetails;
        private System.Windows.Forms.TabPage Дополнительно;
        private System.Windows.Forms.GroupBox groupBoxClientTour;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSelectTour;
        private System.Windows.Forms.ComboBox cmbTour;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSelectClient;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblPricePerPerson;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numPersons;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBoxStatuses;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.ComboBox cmbPaymentStatus;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbVisaStatus;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dtpVisaDate;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker dtpPaymentDate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtComments;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown numCommission;
        private System.Windows.Forms.TextBox txtVisaDocs;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblManager;
        private System.Windows.Forms.GroupBox groupBoxDocuments;
        private System.Windows.Forms.Button btnAddDocument;
        private System.Windows.Forms.DataGridView dgvDocuments;
        private System.Windows.Forms.GroupBox groupBoxDocumentInfo;
        private System.Windows.Forms.Button btnViewDocument;
        private System.Windows.Forms.Button btnDeleteDocument;
        private System.Windows.Forms.Button btnBrowseDocument;
        private System.Windows.Forms.TextBox txtDocumentPath;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbDocumentType;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnSaveAndContinue;
        private System.Windows.Forms.Button btnSaveAndClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocumentType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFilePath;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGeneratedDate;
    }
}