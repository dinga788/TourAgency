namespace TourAgency
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStripMain = new System.Windows.Forms.MenuStrip();
            this.файлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.справочникToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.клиентыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.турыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.бронированияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.всеБронированияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.новоеБронированиеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.администратированиеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.пользователиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStripMain = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabelUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelMain = new System.Windows.Forms.Panel();
            this.groupBoxStats = new System.Windows.Forms.GroupBox();
            this.panelPaymentsCard = new System.Windows.Forms.Panel();
            this.progressBarPayments = new System.Windows.Forms.ProgressBar();
            this.labelPaymentsCount = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panelBookingsCard = new System.Windows.Forms.Panel();
            this.progressBarBookings = new System.Windows.Forms.ProgressBar();
            this.labelBookingsCount = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelToursCard = new System.Windows.Forms.Panel();
            this.progressBarTours = new System.Windows.Forms.ProgressBar();
            this.labelToursCount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panelClientsCard = new System.Windows.Forms.Panel();
            this.progressBarClients = new System.Windows.Forms.ProgressBar();
            this.labelClientsCount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.отчётыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.отчётПоМенеджерамToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.отчётПоТурамToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRefreshStats = new System.Windows.Forms.Button();
            this.menuStripMain.SuspendLayout();
            this.statusStripMain.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.groupBoxStats.SuspendLayout();
            this.panelPaymentsCard.SuspendLayout();
            this.panelBookingsCard.SuspendLayout();
            this.panelToursCard.SuspendLayout();
            this.panelClientsCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStripMain
            // 
            this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.файлToolStripMenuItem,
            this.справочникToolStripMenuItem,
            this.бронированияToolStripMenuItem,
            this.администратированиеToolStripMenuItem,
            this.отчётыToolStripMenuItem});
            this.menuStripMain.Location = new System.Drawing.Point(0, 0);
            this.menuStripMain.Name = "menuStripMain";
            this.menuStripMain.Size = new System.Drawing.Size(1184, 24);
            this.menuStripMain.TabIndex = 0;
            this.menuStripMain.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            this.файлToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.выходToolStripMenuItem});
            this.файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            this.файлToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.файлToolStripMenuItem.Text = "Файл";
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(109, 22);
            this.выходToolStripMenuItem.Text = "Выход";
            this.выходToolStripMenuItem.Click += new System.EventHandler(this.выходToolStripMenuItem_Click_1);
            // 
            // справочникToolStripMenuItem
            // 
            this.справочникToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.клиентыToolStripMenuItem,
            this.турыToolStripMenuItem});
            this.справочникToolStripMenuItem.Name = "справочникToolStripMenuItem";
            this.справочникToolStripMenuItem.Size = new System.Drawing.Size(87, 20);
            this.справочникToolStripMenuItem.Text = "Справочник";
            // 
            // клиентыToolStripMenuItem
            // 
            this.клиентыToolStripMenuItem.Name = "клиентыToolStripMenuItem";
            this.клиентыToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.клиентыToolStripMenuItem.Text = "Клиенты";
            this.клиентыToolStripMenuItem.Click += new System.EventHandler(this.клиентыToolStripMenuItem_Click_1);
            // 
            // турыToolStripMenuItem
            // 
            this.турыToolStripMenuItem.Name = "турыToolStripMenuItem";
            this.турыToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.турыToolStripMenuItem.Text = "Туры";
            this.турыToolStripMenuItem.Click += new System.EventHandler(this.турыToolStripMenuItem_Click_1);
            // 
            // бронированияToolStripMenuItem
            // 
            this.бронированияToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.всеБронированияToolStripMenuItem,
            this.новоеБронированиеToolStripMenuItem});
            this.бронированияToolStripMenuItem.Name = "бронированияToolStripMenuItem";
            this.бронированияToolStripMenuItem.Size = new System.Drawing.Size(100, 20);
            this.бронированияToolStripMenuItem.Text = "Бронирования";
            this.бронированияToolStripMenuItem.Click += new System.EventHandler(this.бронированияToolStripMenuItem_Click);
            // 
            // всеБронированияToolStripMenuItem
            // 
            this.всеБронированияToolStripMenuItem.Name = "всеБронированияToolStripMenuItem";
            this.всеБронированияToolStripMenuItem.Size = new System.Drawing.Size(193, 22);
            this.всеБронированияToolStripMenuItem.Text = "Все бронирования";
            this.всеБронированияToolStripMenuItem.Click += new System.EventHandler(this.всеБронированияToolStripMenuItem_Click_1);
            // 
            // новоеБронированиеToolStripMenuItem
            // 
            this.новоеБронированиеToolStripMenuItem.Name = "новоеБронированиеToolStripMenuItem";
            this.новоеБронированиеToolStripMenuItem.Size = new System.Drawing.Size(193, 22);
            this.новоеБронированиеToolStripMenuItem.Text = "Новое бронирование";
            this.новоеБронированиеToolStripMenuItem.Click += new System.EventHandler(this.новоеБронированиеToolStripMenuItem_Click_1);
            // 
            // администратированиеToolStripMenuItem
            // 
            this.администратированиеToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.пользователиToolStripMenuItem});
            this.администратированиеToolStripMenuItem.Name = "администратированиеToolStripMenuItem";
            this.администратированиеToolStripMenuItem.Size = new System.Drawing.Size(145, 20);
            this.администратированиеToolStripMenuItem.Text = "Администратирование";
            // 
            // пользователиToolStripMenuItem
            // 
            this.пользователиToolStripMenuItem.Name = "пользователиToolStripMenuItem";
            this.пользователиToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.пользователиToolStripMenuItem.Text = "Пользователи";
            this.пользователиToolStripMenuItem.Click += new System.EventHandler(this.пользователиToolStripMenuItem_Click_1);
            // 
            // statusStripMain
            // 
            this.statusStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabelUser});
            this.statusStripMain.Location = new System.Drawing.Point(0, 428);
            this.statusStripMain.Name = "statusStripMain";
            this.statusStripMain.Size = new System.Drawing.Size(1184, 22);
            this.statusStripMain.TabIndex = 1;
            this.statusStripMain.Text = "statusStrip1";
            // 
            // toolStripStatusLabelUser
            // 
            this.toolStripStatusLabelUser.Name = "toolStripStatusLabelUser";
            this.toolStripStatusLabelUser.Size = new System.Drawing.Size(177, 17);
            this.toolStripStatusLabelUser.Text = "Пользователь: Не авторизован";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.SeaShell;
            this.panelMain.Controls.Add(this.groupBoxStats);
            this.panelMain.Controls.Add(this.labelWelcome);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 24);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1184, 404);
            this.panelMain.TabIndex = 2;
            // 
            // groupBoxStats
            // 
            this.groupBoxStats.Controls.Add(this.btnRefreshStats);
            this.groupBoxStats.Controls.Add(this.panelPaymentsCard);
            this.groupBoxStats.Controls.Add(this.panelBookingsCard);
            this.groupBoxStats.Controls.Add(this.panelToursCard);
            this.groupBoxStats.Controls.Add(this.panelClientsCard);
            this.groupBoxStats.Location = new System.Drawing.Point(30, 90);
            this.groupBoxStats.Name = "groupBoxStats";
            this.groupBoxStats.Size = new System.Drawing.Size(1100, 154);
            this.groupBoxStats.TabIndex = 1;
            this.groupBoxStats.TabStop = false;
            this.groupBoxStats.Text = "Статистика";
            this.groupBoxStats.Enter += new System.EventHandler(this.groupBoxStats_Enter);
            // 
            // panelPaymentsCard
            // 
            this.panelPaymentsCard.BackColor = System.Drawing.Color.White;
            this.panelPaymentsCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelPaymentsCard.Controls.Add(this.progressBarPayments);
            this.panelPaymentsCard.Controls.Add(this.labelPaymentsCount);
            this.panelPaymentsCard.Controls.Add(this.label4);
            this.panelPaymentsCard.Location = new System.Drawing.Point(830, 30);
            this.panelPaymentsCard.Name = "panelPaymentsCard";
            this.panelPaymentsCard.Size = new System.Drawing.Size(250, 80);
            this.panelPaymentsCard.TabIndex = 3;
            // 
            // progressBarPayments
            // 
            this.progressBarPayments.Location = new System.Drawing.Point(120, 45);
            this.progressBarPayments.Name = "progressBarPayments";
            this.progressBarPayments.Size = new System.Drawing.Size(100, 20);
            this.progressBarPayments.TabIndex = 2;
            // 
            // labelPaymentsCount
            // 
            this.labelPaymentsCount.AutoSize = true;
            this.labelPaymentsCount.Font = new System.Drawing.Font("Arial Narrow", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPaymentsCount.Location = new System.Drawing.Point(10, 40);
            this.labelPaymentsCount.Name = "labelPaymentsCount";
            this.labelPaymentsCount.Size = new System.Drawing.Size(26, 31);
            this.labelPaymentsCount.TabIndex = 1;
            this.labelPaymentsCount.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Ожидают оплаты";
            // 
            // panelBookingsCard
            // 
            this.panelBookingsCard.BackColor = System.Drawing.Color.White;
            this.panelBookingsCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBookingsCard.Controls.Add(this.progressBarBookings);
            this.panelBookingsCard.Controls.Add(this.labelBookingsCount);
            this.panelBookingsCard.Controls.Add(this.label3);
            this.panelBookingsCard.Location = new System.Drawing.Point(560, 30);
            this.panelBookingsCard.Name = "panelBookingsCard";
            this.panelBookingsCard.Size = new System.Drawing.Size(250, 80);
            this.panelBookingsCard.TabIndex = 2;
            this.panelBookingsCard.Click += new System.EventHandler(this.panelBookingsCard_Click);
            // 
            // progressBarBookings
            // 
            this.progressBarBookings.Location = new System.Drawing.Point(120, 45);
            this.progressBarBookings.Name = "progressBarBookings";
            this.progressBarBookings.Size = new System.Drawing.Size(100, 20);
            this.progressBarBookings.TabIndex = 2;
            // 
            // labelBookingsCount
            // 
            this.labelBookingsCount.AutoSize = true;
            this.labelBookingsCount.Font = new System.Drawing.Font("Arial Narrow", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelBookingsCount.Location = new System.Drawing.Point(10, 40);
            this.labelBookingsCount.Name = "labelBookingsCount";
            this.labelBookingsCount.Size = new System.Drawing.Size(26, 31);
            this.labelBookingsCount.TabIndex = 1;
            this.labelBookingsCount.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Новые брони";
            // 
            // panelToursCard
            // 
            this.panelToursCard.BackColor = System.Drawing.Color.White;
            this.panelToursCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelToursCard.Controls.Add(this.progressBarTours);
            this.panelToursCard.Controls.Add(this.labelToursCount);
            this.panelToursCard.Controls.Add(this.label2);
            this.panelToursCard.Location = new System.Drawing.Point(290, 30);
            this.panelToursCard.Name = "panelToursCard";
            this.panelToursCard.Size = new System.Drawing.Size(250, 80);
            this.panelToursCard.TabIndex = 1;
            this.panelToursCard.Click += new System.EventHandler(this.panelToursCard_Click);
            // 
            // progressBarTours
            // 
            this.progressBarTours.Location = new System.Drawing.Point(120, 45);
            this.progressBarTours.Name = "progressBarTours";
            this.progressBarTours.Size = new System.Drawing.Size(100, 20);
            this.progressBarTours.TabIndex = 2;
            // 
            // labelToursCount
            // 
            this.labelToursCount.AutoSize = true;
            this.labelToursCount.Font = new System.Drawing.Font("Arial", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelToursCount.Location = new System.Drawing.Point(10, 40);
            this.labelToursCount.Name = "labelToursCount";
            this.labelToursCount.Size = new System.Drawing.Size(29, 32);
            this.labelToursCount.TabIndex = 1;
            this.labelToursCount.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Активные туры";
            // 
            // panelClientsCard
            // 
            this.panelClientsCard.BackColor = System.Drawing.Color.White;
            this.panelClientsCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelClientsCard.Controls.Add(this.progressBarClients);
            this.panelClientsCard.Controls.Add(this.labelClientsCount);
            this.panelClientsCard.Controls.Add(this.label1);
            this.panelClientsCard.Location = new System.Drawing.Point(20, 30);
            this.panelClientsCard.Name = "panelClientsCard";
            this.panelClientsCard.Size = new System.Drawing.Size(250, 80);
            this.panelClientsCard.TabIndex = 0;
            this.panelClientsCard.Click += new System.EventHandler(this.panelClientsCard_Click);
            // 
            // progressBarClients
            // 
            this.progressBarClients.Location = new System.Drawing.Point(120, 45);
            this.progressBarClients.Name = "progressBarClients";
            this.progressBarClients.Size = new System.Drawing.Size(100, 20);
            this.progressBarClients.TabIndex = 2;
            // 
            // labelClientsCount
            // 
            this.labelClientsCount.AutoSize = true;
            this.labelClientsCount.Font = new System.Drawing.Font("Arial", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelClientsCount.Location = new System.Drawing.Point(10, 40);
            this.labelClientsCount.Name = "labelClientsCount";
            this.labelClientsCount.Size = new System.Drawing.Size(29, 32);
            this.labelClientsCount.TabIndex = 1;
            this.labelClientsCount.Text = "0";
            this.labelClientsCount.Click += new System.EventHandler(this.labelClientsCount_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(10, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Всего клиентов";
            // 
            // labelWelcome
            // 
            this.labelWelcome.AutoSize = true;
            this.labelWelcome.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(49)))), ((int)(((byte)(4)))));
            this.labelWelcome.Location = new System.Drawing.Point(30, 30);
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.Size = new System.Drawing.Size(216, 24);
            this.labelWelcome.TabIndex = 0;
            this.labelWelcome.Text = "Добро пожаловать!";
            // 
            // отчётыToolStripMenuItem
            // 
            this.отчётыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.отчётПоМенеджерамToolStripMenuItem,
            this.отчётПоТурамToolStripMenuItem});
            this.отчётыToolStripMenuItem.Name = "отчётыToolStripMenuItem";
            this.отчётыToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.отчётыToolStripMenuItem.Text = "Отчёты";
            this.отчётыToolStripMenuItem.Click += new System.EventHandler(this.отчётыToolStripMenuItem_Click);
            // 
            // отчётПоМенеджерамToolStripMenuItem
            // 
            this.отчётПоМенеджерамToolStripMenuItem.Name = "отчётПоМенеджерамToolStripMenuItem";
            this.отчётПоМенеджерамToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.отчётПоМенеджерамToolStripMenuItem.Text = "Отчёт по менеджерам";
            this.отчётПоМенеджерамToolStripMenuItem.Click += new System.EventHandler(this.отчётПоМенеджерамToolStripMenuItem_Click);
            // 
            // отчётПоТурамToolStripMenuItem
            // 
            this.отчётПоТурамToolStripMenuItem.Name = "отчётПоТурамToolStripMenuItem";
            this.отчётПоТурамToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.отчётПоТурамToolStripMenuItem.Text = "отчёт по турам";
            this.отчётПоТурамToolStripMenuItem.Click += new System.EventHandler(this.отчётПоТурамToolStripMenuItem_Click);
            // 
            // btnRefreshStats
            // 
            this.btnRefreshStats.BackColor = System.Drawing.Color.Salmon;
            this.btnRefreshStats.FlatAppearance.BorderSize = 0;
            this.btnRefreshStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshStats.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnRefreshStats.Location = new System.Drawing.Point(20, 116);
            this.btnRefreshStats.Name = "btnRefreshStats";
            this.btnRefreshStats.Size = new System.Drawing.Size(100, 30);
            this.btnRefreshStats.TabIndex = 4;
            this.btnRefreshStats.Text = "Обновить";
            this.btnRefreshStats.UseVisualStyleBackColor = false;
            this.btnRefreshStats.Click += new System.EventHandler(this.btnRefreshStats_Click_1);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 450);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.statusStripMain);
            this.Controls.Add(this.menuStripMain);
            this.MainMenuStrip = this.menuStripMain;
            this.Name = "MainForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.MainForm_Load_1);
            this.menuStripMain.ResumeLayout(false);
            this.menuStripMain.PerformLayout();
            this.statusStripMain.ResumeLayout(false);
            this.statusStripMain.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.groupBoxStats.ResumeLayout(false);
            this.panelPaymentsCard.ResumeLayout(false);
            this.panelPaymentsCard.PerformLayout();
            this.panelBookingsCard.ResumeLayout(false);
            this.panelBookingsCard.PerformLayout();
            this.panelToursCard.ResumeLayout(false);
            this.panelToursCard.PerformLayout();
            this.panelClientsCard.ResumeLayout(false);
            this.panelClientsCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.ToolStripMenuItem файлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem справочникToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem клиентыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem турыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem бронированияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem всеБронированияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem администратированиеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem пользователиToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStripMain;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelUser;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label labelWelcome;
        private System.Windows.Forms.GroupBox groupBoxStats;
        private System.Windows.Forms.Panel panelClientsCard;
        private System.Windows.Forms.Panel panelToursCard;
        private System.Windows.Forms.ProgressBar progressBarClients;
        private System.Windows.Forms.Label labelClientsCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ProgressBar progressBarTours;
        private System.Windows.Forms.Label labelToursCount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelBookingsCard;
        private System.Windows.Forms.Label labelBookingsCount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panelPaymentsCard;
        private System.Windows.Forms.ProgressBar progressBarPayments;
        private System.Windows.Forms.Label labelPaymentsCount;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ProgressBar progressBarBookings;
        private System.Windows.Forms.ToolStripMenuItem новоеБронированиеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem отчётыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem отчётПоМенеджерамToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem отчётПоТурамToolStripMenuItem;
        private System.Windows.Forms.Button btnRefreshStats;
    }
}

