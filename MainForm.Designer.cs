namespace CinemaBookingSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblHeaderUser = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabBooking = new System.Windows.Forms.TabPage();
            this.grpBookConfirm = new System.Windows.Forms.GroupBox();
            this.btnClearSelection = new System.Windows.Forms.Button();
            this.btnConfirmBooking = new System.Windows.Forms.Button();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblSelectedSeats = new System.Windows.Forms.Label();
            this.txtCustPhone = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCustName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.grpSeats = new System.Windows.Forms.GroupBox();
            this.lblLegendBooked = new System.Windows.Forms.Label();
            this.lblLegendSelected = new System.Windows.Forms.Label();
            this.lblLegendFree = new System.Windows.Forms.Label();
            this.lblScreen = new System.Windows.Forms.Label();
            this.grpSelectMovie = new System.Windows.Forms.GroupBox();
            this.lblMovieInfo = new System.Windows.Forms.Label();
            this.cmbShowtimes = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbMovies = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabMovies = new System.Windows.Forms.TabPage();
            this.dgvMovies = new System.Windows.Forms.DataGridView();
            this.grpMovieForm = new System.Windows.Forms.GroupBox();
            this.btnMovieClear = new System.Windows.Forms.Button();
            this.btnMovieDelete = new System.Windows.Forms.Button();
            this.btnMovieUpdate = new System.Windows.Forms.Button();
            this.btnMovieAdd = new System.Windows.Forms.Button();
            this.txtMovieDesc = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtMoviePrice = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtMovieDuration = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtMovieGenre = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtMovieTitle = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tabShowtimes = new System.Windows.Forms.TabPage();
            this.dgvShowtimes = new System.Windows.Forms.DataGridView();
            this.grpShowtimeForm = new System.Windows.Forms.GroupBox();
            this.btnShowDelete = new System.Windows.Forms.Button();
            this.btnShowAdd = new System.Windows.Forms.Button();
            this.dtpShowTime = new System.Windows.Forms.DateTimePicker();
            this.label12 = new System.Windows.Forms.Label();
            this.cmbHallName = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbShowMovie = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tabReports = new System.Windows.Forms.TabPage();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.btnCancelBooking = new System.Windows.Forms.Button();
            this.btnSearchBooking = new System.Windows.Forms.Button();
            this.txtSearchBooking = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.btnSeat_A1 = new System.Windows.Forms.Button();
            this.btnSeat_A2 = new System.Windows.Forms.Button();
            this.btnSeat_A3 = new System.Windows.Forms.Button();
            this.btnSeat_A4 = new System.Windows.Forms.Button();
            this.btnSeat_A5 = new System.Windows.Forms.Button();
            this.btnSeat_A6 = new System.Windows.Forms.Button();
            this.btnSeat_B1 = new System.Windows.Forms.Button();
            this.btnSeat_B2 = new System.Windows.Forms.Button();
            this.btnSeat_B3 = new System.Windows.Forms.Button();
            this.btnSeat_B4 = new System.Windows.Forms.Button();
            this.btnSeat_B5 = new System.Windows.Forms.Button();
            this.btnSeat_B6 = new System.Windows.Forms.Button();
            this.btnSeat_C1 = new System.Windows.Forms.Button();
            this.btnSeat_C2 = new System.Windows.Forms.Button();
            this.btnSeat_C3 = new System.Windows.Forms.Button();
            this.btnSeat_C4 = new System.Windows.Forms.Button();
            this.btnSeat_C5 = new System.Windows.Forms.Button();
            this.btnSeat_C6 = new System.Windows.Forms.Button();
            this.btnSeat_D1 = new System.Windows.Forms.Button();
            this.btnSeat_D2 = new System.Windows.Forms.Button();
            this.btnSeat_D3 = new System.Windows.Forms.Button();
            this.btnSeat_D4 = new System.Windows.Forms.Button();
            this.btnSeat_D5 = new System.Windows.Forms.Button();
            this.btnSeat_D6 = new System.Windows.Forms.Button();
            this.btnSeat_E1 = new System.Windows.Forms.Button();
            this.btnSeat_E2 = new System.Windows.Forms.Button();
            this.btnSeat_E3 = new System.Windows.Forms.Button();
            this.btnSeat_E4 = new System.Windows.Forms.Button();
            this.btnSeat_E5 = new System.Windows.Forms.Button();
            this.btnSeat_E6 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabBooking.SuspendLayout();
            this.grpBookConfirm.SuspendLayout();
            this.grpSeats.SuspendLayout();
            this.grpSelectMovie.SuspendLayout();
            this.tabMovies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovies)).BeginInit();
            this.grpMovieForm.SuspendLayout();
            this.tabShowtimes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowtimes)).BeginInit();
            this.grpShowtimeForm.SuspendLayout();
            this.tabReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeaderUser
            // 
            this.lblHeaderUser.AutoSize = true;
            this.lblHeaderUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHeaderUser.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblHeaderUser.Location = new System.Drawing.Point(15, 12);
            this.lblHeaderUser.Name = "lblHeaderUser";
            this.lblHeaderUser.Size = new System.Drawing.Size(200, 19);
            this.lblHeaderUser.Text = "Хэрэглэгч: Админ";
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(790, 8);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(95, 28);
            this.btnLogout.Text = "Гарах";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabBooking);
            this.tabControl1.Controls.Add(this.tabMovies);
            this.tabControl1.Controls.Add(this.tabShowtimes);
            this.tabControl1.Controls.Add(this.tabReports);
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabControl1.Location = new System.Drawing.Point(12, 42);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(875, 515);
            this.tabControl1.TabIndex = 0;
            // 
            // tabBooking
            // 
            this.tabBooking.Controls.Add(this.grpBookConfirm);
            this.tabBooking.Controls.Add(this.grpSeats);
            this.tabBooking.Controls.Add(this.grpSelectMovie);
            this.tabBooking.Location = new System.Drawing.Point(4, 25);
            this.tabBooking.Name = "tabBooking";
            this.tabBooking.Padding = new System.Windows.Forms.Padding(3);
            this.tabBooking.Size = new System.Drawing.Size(867, 486);
            this.tabBooking.Text = "1. Тасалбар захиалга";
            this.tabBooking.UseVisualStyleBackColor = true;
            // 
            // grpSelectMovie
            // 
            this.grpSelectMovie.Controls.Add(this.lblMovieInfo);
            this.grpSelectMovie.Controls.Add(this.cmbShowtimes);
            this.grpSelectMovie.Controls.Add(this.label2);
            this.grpSelectMovie.Controls.Add(this.cmbMovies);
            this.grpSelectMovie.Controls.Add(this.label1);
            this.grpSelectMovie.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpSelectMovie.Location = new System.Drawing.Point(12, 10);
            this.grpSelectMovie.Name = "grpSelectMovie";
            this.grpSelectMovie.Size = new System.Drawing.Size(840, 88);
            this.grpSelectMovie.TabStop = false;
            this.grpSelectMovie.Text = "Кино ба Цагийн хуваарь";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.Location = new System.Drawing.Point(15, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 15);
            this.label1.Text = "Кино сонгох:";
            // 
            // cmbMovies
            // 
            this.cmbMovies.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMovies.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbMovies.Location = new System.Drawing.Point(15, 45);
            this.cmbMovies.Name = "cmbMovies";
            this.cmbMovies.Size = new System.Drawing.Size(230, 24);
            this.cmbMovies.SelectedIndexChanged += new System.EventHandler(this.cmbMovies_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.Location = new System.Drawing.Point(265, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 15);
            this.label2.Text = "Цагийн хуваарь:";
            // 
            // cmbShowtimes
            // 
            this.cmbShowtimes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShowtimes.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbShowtimes.Location = new System.Drawing.Point(265, 45);
            this.cmbShowtimes.Name = "cmbShowtimes";
            this.cmbShowtimes.Size = new System.Drawing.Size(270, 24);
            this.cmbShowtimes.SelectedIndexChanged += new System.EventHandler(this.cmbShowtimes_SelectedIndexChanged);
            // 
            // lblMovieInfo
            // 
            this.lblMovieInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMovieInfo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblMovieInfo.Location = new System.Drawing.Point(550, 28);
            this.lblMovieInfo.Name = "lblMovieInfo";
            this.lblMovieInfo.Size = new System.Drawing.Size(275, 45);
            this.lblMovieInfo.Text = "Үнэ: 0₮ | Үргэлжлэх хугацаа: 0 мин";
            // 
            // grpSeats
            // 
            this.grpSeats.Controls.Add(this.lblLegendBooked);
            this.grpSeats.Controls.Add(this.lblLegendSelected);
            this.grpSeats.Controls.Add(this.lblLegendFree);
            this.grpSeats.Controls.Add(this.lblScreen);
            this.grpSeats.Controls.Add(this.btnSeat_A1);
            this.grpSeats.Controls.Add(this.btnSeat_A2);
            this.grpSeats.Controls.Add(this.btnSeat_A3);
            this.grpSeats.Controls.Add(this.btnSeat_A4);
            this.grpSeats.Controls.Add(this.btnSeat_A5);
            this.grpSeats.Controls.Add(this.btnSeat_A6);
            this.grpSeats.Controls.Add(this.btnSeat_B1);
            this.grpSeats.Controls.Add(this.btnSeat_B2);
            this.grpSeats.Controls.Add(this.btnSeat_B3);
            this.grpSeats.Controls.Add(this.btnSeat_B4);
            this.grpSeats.Controls.Add(this.btnSeat_B5);
            this.grpSeats.Controls.Add(this.btnSeat_B6);
            this.grpSeats.Controls.Add(this.btnSeat_C1);
            this.grpSeats.Controls.Add(this.btnSeat_C2);
            this.grpSeats.Controls.Add(this.btnSeat_C3);
            this.grpSeats.Controls.Add(this.btnSeat_C4);
            this.grpSeats.Controls.Add(this.btnSeat_C5);
            this.grpSeats.Controls.Add(this.btnSeat_C6);
            this.grpSeats.Controls.Add(this.btnSeat_D1);
            this.grpSeats.Controls.Add(this.btnSeat_D2);
            this.grpSeats.Controls.Add(this.btnSeat_D3);
            this.grpSeats.Controls.Add(this.btnSeat_D4);
            this.grpSeats.Controls.Add(this.btnSeat_D5);
            this.grpSeats.Controls.Add(this.btnSeat_D6);
            this.grpSeats.Controls.Add(this.btnSeat_E1);
            this.grpSeats.Controls.Add(this.btnSeat_E2);
            this.grpSeats.Controls.Add(this.btnSeat_E3);
            this.grpSeats.Controls.Add(this.btnSeat_E4);
            this.grpSeats.Controls.Add(this.btnSeat_E5);
            this.grpSeats.Controls.Add(this.btnSeat_E6);
            this.grpSeats.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpSeats.Location = new System.Drawing.Point(12, 105);
            this.grpSeats.Name = "grpSeats";
            this.grpSeats.Size = new System.Drawing.Size(455, 368);
            this.grpSeats.TabStop = false;
            this.grpSeats.Text = "Танхимын суудлын зохион байгуулалт (30 суудал)";
            // 
            // lblScreen
            // 
            this.lblScreen.BackColor = System.Drawing.Color.DimGray;
            this.lblScreen.ForeColor = System.Drawing.Color.White;
            this.lblScreen.Location = new System.Drawing.Point(25, 25);
            this.lblScreen.Name = "lblScreen";
            this.lblScreen.Size = new System.Drawing.Size(400, 26);
            this.lblScreen.Text = "ДЭЛГЭЦ (SCREEN)";
            this.lblScreen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Legend Labels
            // 
            this.lblLegendFree.BackColor = System.Drawing.Color.LightGray;
            this.lblLegendFree.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLegendFree.Location = new System.Drawing.Point(25, 325);
            this.lblLegendFree.Name = "lblLegendFree";
            this.lblLegendFree.Size = new System.Drawing.Size(120, 26);
            this.lblLegendFree.Text = "Сул суудал";
            this.lblLegendFree.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblLegendSelected.BackColor = System.Drawing.Color.LightGreen;
            this.lblLegendSelected.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLegendSelected.Location = new System.Drawing.Point(165, 325);
            this.lblLegendSelected.Name = "lblLegendSelected";
            this.lblLegendSelected.Size = new System.Drawing.Size(120, 26);
            this.lblLegendSelected.Text = "Сонгосон";
            this.lblLegendSelected.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblLegendBooked.BackColor = System.Drawing.Color.IndianRed;
            this.lblLegendBooked.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLegendBooked.ForeColor = System.Drawing.Color.White;
            this.lblLegendBooked.Location = new System.Drawing.Point(305, 325);
            this.lblLegendBooked.Name = "lblLegendBooked";
            this.lblLegendBooked.Size = new System.Drawing.Size(120, 26);
            this.lblLegendBooked.Text = "Захиалагдсан";
            this.lblLegendBooked.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // btnSeat_A1
            this.btnSeat_A1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_A1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_A1.Location = new System.Drawing.Point(25, 65);
            this.btnSeat_A1.Name = "btnSeat_A1";
            this.btnSeat_A1.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_A1.Text = "A1";
            this.btnSeat_A1.UseVisualStyleBackColor = false;
            this.btnSeat_A1.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_A2
            this.btnSeat_A2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_A2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_A2.Location = new System.Drawing.Point(93, 65);
            this.btnSeat_A2.Name = "btnSeat_A2";
            this.btnSeat_A2.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_A2.Text = "A2";
            this.btnSeat_A2.UseVisualStyleBackColor = false;
            this.btnSeat_A2.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_A3
            this.btnSeat_A3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_A3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_A3.Location = new System.Drawing.Point(161, 65);
            this.btnSeat_A3.Name = "btnSeat_A3";
            this.btnSeat_A3.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_A3.Text = "A3";
            this.btnSeat_A3.UseVisualStyleBackColor = false;
            this.btnSeat_A3.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_A4
            this.btnSeat_A4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_A4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_A4.Location = new System.Drawing.Point(229, 65);
            this.btnSeat_A4.Name = "btnSeat_A4";
            this.btnSeat_A4.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_A4.Text = "A4";
            this.btnSeat_A4.UseVisualStyleBackColor = false;
            this.btnSeat_A4.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_A5
            this.btnSeat_A5.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_A5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_A5.Location = new System.Drawing.Point(297, 65);
            this.btnSeat_A5.Name = "btnSeat_A5";
            this.btnSeat_A5.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_A5.Text = "A5";
            this.btnSeat_A5.UseVisualStyleBackColor = false;
            this.btnSeat_A5.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_A6
            this.btnSeat_A6.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_A6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_A6.Location = new System.Drawing.Point(365, 65);
            this.btnSeat_A6.Name = "btnSeat_A6";
            this.btnSeat_A6.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_A6.Text = "A6";
            this.btnSeat_A6.UseVisualStyleBackColor = false;
            this.btnSeat_A6.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_B1
            this.btnSeat_B1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_B1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_B1.Location = new System.Drawing.Point(25, 109);
            this.btnSeat_B1.Name = "btnSeat_B1";
            this.btnSeat_B1.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_B1.Text = "B1";
            this.btnSeat_B1.UseVisualStyleBackColor = false;
            this.btnSeat_B1.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_B2
            this.btnSeat_B2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_B2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_B2.Location = new System.Drawing.Point(93, 109);
            this.btnSeat_B2.Name = "btnSeat_B2";
            this.btnSeat_B2.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_B2.Text = "B2";
            this.btnSeat_B2.UseVisualStyleBackColor = false;
            this.btnSeat_B2.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_B3
            this.btnSeat_B3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_B3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_B3.Location = new System.Drawing.Point(161, 109);
            this.btnSeat_B3.Name = "btnSeat_B3";
            this.btnSeat_B3.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_B3.Text = "B3";
            this.btnSeat_B3.UseVisualStyleBackColor = false;
            this.btnSeat_B3.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_B4
            this.btnSeat_B4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_B4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_B4.Location = new System.Drawing.Point(229, 109);
            this.btnSeat_B4.Name = "btnSeat_B4";
            this.btnSeat_B4.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_B4.Text = "B4";
            this.btnSeat_B4.UseVisualStyleBackColor = false;
            this.btnSeat_B4.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_B5
            this.btnSeat_B5.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_B5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_B5.Location = new System.Drawing.Point(297, 109);
            this.btnSeat_B5.Name = "btnSeat_B5";
            this.btnSeat_B5.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_B5.Text = "B5";
            this.btnSeat_B5.UseVisualStyleBackColor = false;
            this.btnSeat_B5.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_B6
            this.btnSeat_B6.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_B6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_B6.Location = new System.Drawing.Point(365, 109);
            this.btnSeat_B6.Name = "btnSeat_B6";
            this.btnSeat_B6.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_B6.Text = "B6";
            this.btnSeat_B6.UseVisualStyleBackColor = false;
            this.btnSeat_B6.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_C1
            this.btnSeat_C1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_C1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_C1.Location = new System.Drawing.Point(25, 153);
            this.btnSeat_C1.Name = "btnSeat_C1";
            this.btnSeat_C1.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_C1.Text = "C1";
            this.btnSeat_C1.UseVisualStyleBackColor = false;
            this.btnSeat_C1.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_C2
            this.btnSeat_C2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_C2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_C2.Location = new System.Drawing.Point(93, 153);
            this.btnSeat_C2.Name = "btnSeat_C2";
            this.btnSeat_C2.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_C2.Text = "C2";
            this.btnSeat_C2.UseVisualStyleBackColor = false;
            this.btnSeat_C2.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_C3
            this.btnSeat_C3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_C3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_C3.Location = new System.Drawing.Point(161, 153);
            this.btnSeat_C3.Name = "btnSeat_C3";
            this.btnSeat_C3.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_C3.Text = "C3";
            this.btnSeat_C3.UseVisualStyleBackColor = false;
            this.btnSeat_C3.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_C4
            this.btnSeat_C4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_C4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_C4.Location = new System.Drawing.Point(229, 153);
            this.btnSeat_C4.Name = "btnSeat_C4";
            this.btnSeat_C4.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_C4.Text = "C4";
            this.btnSeat_C4.UseVisualStyleBackColor = false;
            this.btnSeat_C4.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_C5
            this.btnSeat_C5.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_C5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_C5.Location = new System.Drawing.Point(297, 153);
            this.btnSeat_C5.Name = "btnSeat_C5";
            this.btnSeat_C5.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_C5.Text = "C5";
            this.btnSeat_C5.UseVisualStyleBackColor = false;
            this.btnSeat_C5.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_C6
            this.btnSeat_C6.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_C6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_C6.Location = new System.Drawing.Point(365, 153);
            this.btnSeat_C6.Name = "btnSeat_C6";
            this.btnSeat_C6.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_C6.Text = "C6";
            this.btnSeat_C6.UseVisualStyleBackColor = false;
            this.btnSeat_C6.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_D1
            this.btnSeat_D1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_D1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_D1.Location = new System.Drawing.Point(25, 197);
            this.btnSeat_D1.Name = "btnSeat_D1";
            this.btnSeat_D1.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_D1.Text = "D1";
            this.btnSeat_D1.UseVisualStyleBackColor = false;
            this.btnSeat_D1.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_D2
            this.btnSeat_D2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_D2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_D2.Location = new System.Drawing.Point(93, 197);
            this.btnSeat_D2.Name = "btnSeat_D2";
            this.btnSeat_D2.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_D2.Text = "D2";
            this.btnSeat_D2.UseVisualStyleBackColor = false;
            this.btnSeat_D2.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_D3
            this.btnSeat_D3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_D3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_D3.Location = new System.Drawing.Point(161, 197);
            this.btnSeat_D3.Name = "btnSeat_D3";
            this.btnSeat_D3.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_D3.Text = "D3";
            this.btnSeat_D3.UseVisualStyleBackColor = false;
            this.btnSeat_D3.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_D4
            this.btnSeat_D4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_D4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_D4.Location = new System.Drawing.Point(229, 197);
            this.btnSeat_D4.Name = "btnSeat_D4";
            this.btnSeat_D4.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_D4.Text = "D4";
            this.btnSeat_D4.UseVisualStyleBackColor = false;
            this.btnSeat_D4.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_D5
            this.btnSeat_D5.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_D5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_D5.Location = new System.Drawing.Point(297, 197);
            this.btnSeat_D5.Name = "btnSeat_D5";
            this.btnSeat_D5.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_D5.Text = "D5";
            this.btnSeat_D5.UseVisualStyleBackColor = false;
            this.btnSeat_D5.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_D6
            this.btnSeat_D6.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_D6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_D6.Location = new System.Drawing.Point(365, 197);
            this.btnSeat_D6.Name = "btnSeat_D6";
            this.btnSeat_D6.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_D6.Text = "D6";
            this.btnSeat_D6.UseVisualStyleBackColor = false;
            this.btnSeat_D6.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_E1
            this.btnSeat_E1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_E1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_E1.Location = new System.Drawing.Point(25, 241);
            this.btnSeat_E1.Name = "btnSeat_E1";
            this.btnSeat_E1.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_E1.Text = "E1";
            this.btnSeat_E1.UseVisualStyleBackColor = false;
            this.btnSeat_E1.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_E2
            this.btnSeat_E2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_E2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_E2.Location = new System.Drawing.Point(93, 241);
            this.btnSeat_E2.Name = "btnSeat_E2";
            this.btnSeat_E2.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_E2.Text = "E2";
            this.btnSeat_E2.UseVisualStyleBackColor = false;
            this.btnSeat_E2.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_E3
            this.btnSeat_E3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_E3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_E3.Location = new System.Drawing.Point(161, 241);
            this.btnSeat_E3.Name = "btnSeat_E3";
            this.btnSeat_E3.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_E3.Text = "E3";
            this.btnSeat_E3.UseVisualStyleBackColor = false;
            this.btnSeat_E3.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_E4
            this.btnSeat_E4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_E4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_E4.Location = new System.Drawing.Point(229, 241);
            this.btnSeat_E4.Name = "btnSeat_E4";
            this.btnSeat_E4.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_E4.Text = "E4";
            this.btnSeat_E4.UseVisualStyleBackColor = false;
            this.btnSeat_E4.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_E5
            this.btnSeat_E5.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_E5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_E5.Location = new System.Drawing.Point(297, 241);
            this.btnSeat_E5.Name = "btnSeat_E5";
            this.btnSeat_E5.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_E5.Text = "E5";
            this.btnSeat_E5.UseVisualStyleBackColor = false;
            this.btnSeat_E5.Click += new System.EventHandler(this.SeatButton_Click);
            // btnSeat_E6
            this.btnSeat_E6.BackColor = System.Drawing.Color.LightGray;
            this.btnSeat_E6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeat_E6.Location = new System.Drawing.Point(365, 241);
            this.btnSeat_E6.Name = "btnSeat_E6";
            this.btnSeat_E6.Size = new System.Drawing.Size(58, 36);
            this.btnSeat_E6.Text = "E6";
            this.btnSeat_E6.UseVisualStyleBackColor = false;
            this.btnSeat_E6.Click += new System.EventHandler(this.SeatButton_Click);
            // 
            // grpBookConfirm
            // 
            this.grpBookConfirm.Controls.Add(this.btnClearSelection);
            this.grpBookConfirm.Controls.Add(this.btnConfirmBooking);
            this.grpBookConfirm.Controls.Add(this.lblTotalAmount);
            this.grpBookConfirm.Controls.Add(this.lblSelectedSeats);
            this.grpBookConfirm.Controls.Add(this.txtCustPhone);
            this.grpBookConfirm.Controls.Add(this.label5);
            this.grpBookConfirm.Controls.Add(this.txtCustName);
            this.grpBookConfirm.Controls.Add(this.label4);
            this.grpBookConfirm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpBookConfirm.Location = new System.Drawing.Point(480, 105);
            this.grpBookConfirm.Name = "grpBookConfirm";
            this.grpBookConfirm.Size = new System.Drawing.Size(372, 368);
            this.grpBookConfirm.TabStop = false;
            this.grpBookConfirm.Text = "Захиалга бүртгэх ба Тасалбар хэвлэх";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.Location = new System.Drawing.Point(18, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 15);
            this.label4.Text = "Үйлчлүүлэгчийн нэр:";
            // 
            // txtCustName
            // 
            this.txtCustName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCustName.Location = new System.Drawing.Point(18, 50);
            this.txtCustName.Name = "txtCustName";
            this.txtCustName.Size = new System.Drawing.Size(330, 24);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.Location = new System.Drawing.Point(18, 85);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 15);
            this.label5.Text = "Утасны дугаар:";
            // 
            // txtCustPhone
            // 
            this.txtCustPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCustPhone.Location = new System.Drawing.Point(18, 105);
            this.txtCustPhone.Name = "txtCustPhone";
            this.txtCustPhone.Size = new System.Drawing.Size(330, 24);
            // 
            // lblSelectedSeats
            // 
            this.lblSelectedSeats.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSelectedSeats.Location = new System.Drawing.Point(18, 145);
            this.lblSelectedSeats.Name = "lblSelectedSeats";
            this.lblSelectedSeats.Size = new System.Drawing.Size(330, 50);
            this.lblSelectedSeats.Text = "Сонгосон суудал: Байхгүй";
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotalAmount.Location = new System.Drawing.Point(18, 205);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(130, 21);
            this.lblTotalAmount.Text = "Нийт дүн: 0₮";
            // 
            // btnConfirmBooking
            // 
            this.btnConfirmBooking.BackColor = System.Drawing.Color.SeaGreen;
            this.btnConfirmBooking.ForeColor = System.Drawing.Color.White;
            this.btnConfirmBooking.Location = new System.Drawing.Point(18, 250);
            this.btnConfirmBooking.Name = "btnConfirmBooking";
            this.btnConfirmBooking.Size = new System.Drawing.Size(330, 44);
            this.btnConfirmBooking.Text = "Баталгаажуулах ба Тасалбар харах";
            this.btnConfirmBooking.UseVisualStyleBackColor = false;
            this.btnConfirmBooking.Click += new System.EventHandler(this.btnConfirmBooking_Click);
            // 
            // btnClearSelection
            // 
            this.btnClearSelection.Location = new System.Drawing.Point(18, 305);
            this.btnClearSelection.Name = "btnClearSelection";
            this.btnClearSelection.Size = new System.Drawing.Size(330, 36);
            this.btnClearSelection.Text = "Сонгосон суудлыг цуцлах";
            this.btnClearSelection.Click += new System.EventHandler(this.btnClearSelection_Click);
            // 
            // tabMovies (2. Кино удирдах CRUD)
            // 
            this.tabMovies.Controls.Add(this.dgvMovies);
            this.tabMovies.Controls.Add(this.grpMovieForm);
            this.tabMovies.Location = new System.Drawing.Point(4, 25);
            this.tabMovies.Name = "tabMovies";
            this.tabMovies.Size = new System.Drawing.Size(867, 486);
            this.tabMovies.Text = "2. Кино бүртгэл (CRUD)";
            this.tabMovies.UseVisualStyleBackColor = true;
            // 
            // grpMovieForm
            // 
            this.grpMovieForm.Controls.Add(this.btnMovieClear);
            this.grpMovieForm.Controls.Add(this.btnMovieDelete);
            this.grpMovieForm.Controls.Add(this.btnMovieUpdate);
            this.grpMovieForm.Controls.Add(this.btnMovieAdd);
            this.grpMovieForm.Controls.Add(this.txtMovieDesc);
            this.grpMovieForm.Controls.Add(this.label9);
            this.grpMovieForm.Controls.Add(this.txtMoviePrice);
            this.grpMovieForm.Controls.Add(this.label8);
            this.grpMovieForm.Controls.Add(this.txtMovieDuration);
            this.grpMovieForm.Controls.Add(this.label7);
            this.grpMovieForm.Controls.Add(this.txtMovieGenre);
            this.grpMovieForm.Controls.Add(this.label6);
            this.grpMovieForm.Controls.Add(this.txtMovieTitle);
            this.grpMovieForm.Controls.Add(this.label3);
            this.grpMovieForm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpMovieForm.Location = new System.Drawing.Point(15, 15);
            this.grpMovieForm.Name = "grpMovieForm";
            this.grpMovieForm.Size = new System.Drawing.Size(310, 455);
            this.grpMovieForm.TabStop = false;
            this.grpMovieForm.Text = "Киноны мэдээлэл";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.Location = new System.Drawing.Point(15, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 15);
            this.label3.Text = "Киноны нэр:";
            // 
            // txtMovieTitle
            // 
            this.txtMovieTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMovieTitle.Location = new System.Drawing.Point(15, 50);
            this.txtMovieTitle.Name = "txtMovieTitle";
            this.txtMovieTitle.Size = new System.Drawing.Size(275, 24);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label6.Location = new System.Drawing.Point(15, 85);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 15);
            this.label6.Text = "Төрөл:";
            // 
            // txtMovieGenre
            // 
            this.txtMovieGenre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMovieGenre.Location = new System.Drawing.Point(15, 105);
            this.txtMovieGenre.Name = "txtMovieGenre";
            this.txtMovieGenre.Size = new System.Drawing.Size(275, 24);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label7.Location = new System.Drawing.Point(15, 140);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(145, 15);
            this.label7.Text = "Үргэлжлэх хугацаа (мин):";
            // 
            // txtMovieDuration
            // 
            this.txtMovieDuration.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMovieDuration.Location = new System.Drawing.Point(15, 160);
            this.txtMovieDuration.Name = "txtMovieDuration";
            this.txtMovieDuration.Size = new System.Drawing.Size(275, 24);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label8.Location = new System.Drawing.Point(15, 195);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(115, 15);
            this.label8.Text = "Тасалбарын үнэ (₮):";
            // 
            // txtMoviePrice
            // 
            this.txtMoviePrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMoviePrice.Location = new System.Drawing.Point(15, 215);
            this.txtMoviePrice.Name = "txtMoviePrice";
            this.txtMoviePrice.Size = new System.Drawing.Size(275, 24);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label9.Location = new System.Drawing.Point(15, 250);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(75, 15);
            this.label9.Text = "Тайлбар:";
            // 
            // txtMovieDesc
            // 
            this.txtMovieDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMovieDesc.Location = new System.Drawing.Point(15, 270);
            this.txtMovieDesc.Multiline = true;
            this.txtMovieDesc.Name = "txtMovieDesc";
            this.txtMovieDesc.Size = new System.Drawing.Size(275, 55);
            // 
            // btnMovieAdd
            // 
            this.btnMovieAdd.BackColor = System.Drawing.Color.SeaGreen;
            this.btnMovieAdd.ForeColor = System.Drawing.Color.White;
            this.btnMovieAdd.Location = new System.Drawing.Point(15, 340);
            this.btnMovieAdd.Name = "btnMovieAdd";
            this.btnMovieAdd.Size = new System.Drawing.Size(132, 36);
            this.btnMovieAdd.Text = "Нэмэх";
            this.btnMovieAdd.UseVisualStyleBackColor = false;
            this.btnMovieAdd.Click += new System.EventHandler(this.btnMovieAdd_Click);
            // 
            // btnMovieUpdate
            // 
            this.btnMovieUpdate.BackColor = System.Drawing.Color.SteelBlue;
            this.btnMovieUpdate.ForeColor = System.Drawing.Color.White;
            this.btnMovieUpdate.Location = new System.Drawing.Point(158, 340);
            this.btnMovieUpdate.Name = "btnMovieUpdate";
            this.btnMovieUpdate.Size = new System.Drawing.Size(132, 36);
            this.btnMovieUpdate.Text = "Засах";
            this.btnMovieUpdate.UseVisualStyleBackColor = false;
            this.btnMovieUpdate.Click += new System.EventHandler(this.btnMovieUpdate_Click);
            // 
            // btnMovieDelete
            // 
            this.btnMovieDelete.BackColor = System.Drawing.Color.IndianRed;
            this.btnMovieDelete.ForeColor = System.Drawing.Color.White;
            this.btnMovieDelete.Location = new System.Drawing.Point(15, 386);
            this.btnMovieDelete.Name = "btnMovieDelete";
            this.btnMovieDelete.Size = new System.Drawing.Size(132, 36);
            this.btnMovieDelete.Text = "Устгах";
            this.btnMovieDelete.UseVisualStyleBackColor = false;
            this.btnMovieDelete.Click += new System.EventHandler(this.btnMovieDelete_Click);
            // 
            // btnMovieClear
            // 
            this.btnMovieClear.Location = new System.Drawing.Point(158, 386);
            this.btnMovieClear.Name = "btnMovieClear";
            this.btnMovieClear.Size = new System.Drawing.Size(132, 36);
            this.btnMovieClear.Text = "Цэвэрлэх";
            this.btnMovieClear.Click += new System.EventHandler(this.btnMovieClear_Click);
            // 
            // dgvMovies
            // 
            this.dgvMovies.AllowUserToAddRows = false;
            this.dgvMovies.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovies.Location = new System.Drawing.Point(340, 22);
            this.dgvMovies.MultiSelect = false;
            this.dgvMovies.Name = "dgvMovies";
            this.dgvMovies.ReadOnly = true;
            this.dgvMovies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovies.Size = new System.Drawing.Size(512, 448);
            this.dgvMovies.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMovies_CellClick);
            // 
            // tabShowtimes (3. Цагийн хуваарь удирдах)
            // 
            this.tabShowtimes.Controls.Add(this.dgvShowtimes);
            this.tabShowtimes.Controls.Add(this.grpShowtimeForm);
            this.tabShowtimes.Location = new System.Drawing.Point(4, 25);
            this.tabShowtimes.Name = "tabShowtimes";
            this.tabShowtimes.Size = new System.Drawing.Size(867, 486);
            this.tabShowtimes.Text = "3. Цагийн хуваарь";
            this.tabShowtimes.UseVisualStyleBackColor = true;
            // 
            // grpShowtimeForm
            // 
            this.grpShowtimeForm.Controls.Add(this.btnShowDelete);
            this.grpShowtimeForm.Controls.Add(this.btnShowAdd);
            this.grpShowtimeForm.Controls.Add(this.dtpShowTime);
            this.grpShowtimeForm.Controls.Add(this.label12);
            this.grpShowtimeForm.Controls.Add(this.cmbHallName);
            this.grpShowtimeForm.Controls.Add(this.label11);
            this.grpShowtimeForm.Controls.Add(this.cmbShowMovie);
            this.grpShowtimeForm.Controls.Add(this.label10);
            this.grpShowtimeForm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpShowtimeForm.Location = new System.Drawing.Point(15, 15);
            this.grpShowtimeForm.Name = "grpShowtimeForm";
            this.grpShowtimeForm.Size = new System.Drawing.Size(310, 455);
            this.grpShowtimeForm.TabStop = false;
            this.grpShowtimeForm.Text = "Шинэ цагийн хуваарь нэмэх";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label10.Location = new System.Drawing.Point(15, 35);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(65, 15);
            this.label10.Text = "Кино сонгох:";
            // 
            // cmbShowMovie
            // 
            this.cmbShowMovie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShowMovie.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbShowMovie.Location = new System.Drawing.Point(15, 58);
            this.cmbShowMovie.Name = "cmbShowMovie";
            this.cmbShowMovie.Size = new System.Drawing.Size(275, 24);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label11.Location = new System.Drawing.Point(15, 100);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(55, 15);
            this.label11.Text = "Танхим:";
            // 
            // cmbHallName
            // 
            this.cmbHallName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHallName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbHallName.Items.AddRange(new object[] {
            "Танхим 1 (VIP)",
            "Танхим 2 (IMAX)",
            "Танхим 3 (Энгийн)"});
            this.cmbHallName.Location = new System.Drawing.Point(15, 123);
            this.cmbHallName.Name = "cmbHallName";
            this.cmbHallName.Size = new System.Drawing.Size(275, 24);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label12.Location = new System.Drawing.Point(15, 165);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(95, 15);
            this.label12.Text = "Эхлэх огноо, цаг:";
            // 
            // dtpShowTime
            // 
            this.dtpShowTime.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpShowTime.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpShowTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpShowTime.Location = new System.Drawing.Point(15, 188);
            this.dtpShowTime.Name = "dtpShowTime";
            this.dtpShowTime.Size = new System.Drawing.Size(275, 24);
            // 
            // btnShowAdd
            // 
            this.btnShowAdd.BackColor = System.Drawing.Color.SeaGreen;
            this.btnShowAdd.ForeColor = System.Drawing.Color.White;
            this.btnShowAdd.Location = new System.Drawing.Point(15, 245);
            this.btnShowAdd.Name = "btnShowAdd";
            this.btnShowAdd.Size = new System.Drawing.Size(275, 40);
            this.btnShowAdd.Text = "Цагийн хуваарь нэмэх";
            this.btnShowAdd.UseVisualStyleBackColor = false;
            this.btnShowAdd.Click += new System.EventHandler(this.btnShowAdd_Click);
            // 
            // btnShowDelete
            // 
            this.btnShowDelete.BackColor = System.Drawing.Color.IndianRed;
            this.btnShowDelete.ForeColor = System.Drawing.Color.White;
            this.btnShowDelete.Location = new System.Drawing.Point(15, 298);
            this.btnShowDelete.Name = "btnShowDelete";
            this.btnShowDelete.Size = new System.Drawing.Size(275, 40);
            this.btnShowDelete.Text = "Сонгосон хуваарийг устгах";
            this.btnShowDelete.UseVisualStyleBackColor = false;
            this.btnShowDelete.Click += new System.EventHandler(this.btnShowDelete_Click);
            // 
            // dgvShowtimes
            // 
            this.dgvShowtimes.AllowUserToAddRows = false;
            this.dgvShowtimes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvShowtimes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShowtimes.Location = new System.Drawing.Point(340, 22);
            this.dgvShowtimes.MultiSelect = false;
            this.dgvShowtimes.Name = "dgvShowtimes";
            this.dgvShowtimes.ReadOnly = true;
            this.dgvShowtimes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvShowtimes.Size = new System.Drawing.Size(512, 448);
            // 
            // tabReports (4. Захиалгын түүх ба Тайлан)
            // 
            this.tabReports.Controls.Add(this.lblTotalRevenue);
            this.tabReports.Controls.Add(this.btnCancelBooking);
            this.tabReports.Controls.Add(this.btnSearchBooking);
            this.tabReports.Controls.Add(this.txtSearchBooking);
            this.tabReports.Controls.Add(this.label13);
            this.tabReports.Controls.Add(this.dgvBookings);
            this.tabReports.Location = new System.Drawing.Point(4, 25);
            this.tabReports.Name = "tabReports";
            this.tabReports.Size = new System.Drawing.Size(867, 486);
            this.tabReports.Text = "4. Захиалгын түүх ба Тайлан";
            this.tabReports.UseVisualStyleBackColor = true;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(15, 20);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(175, 17);
            this.label13.Text = "Хайлт (Нэр эсвэл Киногоор):";
            // 
            // txtSearchBooking
            // 
            this.txtSearchBooking.Location = new System.Drawing.Point(195, 16);
            this.txtSearchBooking.Name = "txtSearchBooking";
            this.txtSearchBooking.Size = new System.Drawing.Size(230, 24);
            // 
            // btnSearchBooking
            // 
            this.btnSearchBooking.Location = new System.Drawing.Point(435, 15);
            this.btnSearchBooking.Name = "btnSearchBooking";
            this.btnSearchBooking.Size = new System.Drawing.Size(100, 27);
            this.btnSearchBooking.Text = "Хайх / Шинэчлэх";
            this.btnSearchBooking.Click += new System.EventHandler(this.btnSearchBooking_Click);
            // 
            // btnCancelBooking
            // 
            this.btnCancelBooking.BackColor = System.Drawing.Color.IndianRed;
            this.btnCancelBooking.ForeColor = System.Drawing.Color.White;
            this.btnCancelBooking.Location = new System.Drawing.Point(690, 15);
            this.btnCancelBooking.Name = "btnCancelBooking";
            this.btnCancelBooking.Size = new System.Drawing.Size(160, 28);
            this.btnCancelBooking.Text = "Захиалга цуцлах (Устгах)";
            this.btnCancelBooking.UseVisualStyleBackColor = false;
            this.btnCancelBooking.Click += new System.EventHandler(this.btnCancelBooking_Click);
            // 
            // dgvBookings
            // 
            this.dgvBookings.AllowUserToAddRows = false;
            this.dgvBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookings.Location = new System.Drawing.Point(15, 52);
            this.dgvBookings.MultiSelect = false;
            this.dgvBookings.Name = "dgvBookings";
            this.dgvBookings.ReadOnly = true;
            this.dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBookings.Size = new System.Drawing.Size(835, 380);
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotalRevenue.Location = new System.Drawing.Point(15, 445);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(260, 20);
            this.lblTotalRevenue.Text = "Нийт борлуулалт: 0 тасалбар | 0₮";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 570);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblHeaderUser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Кино Театрын Тасалбар Захиалга ба Удирдлагын Систем";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabBooking.ResumeLayout(false);
            this.grpBookConfirm.ResumeLayout(false);
            this.grpBookConfirm.PerformLayout();
            this.grpSeats.ResumeLayout(false);
            this.grpSelectMovie.ResumeLayout(false);
            this.grpSelectMovie.PerformLayout();
            this.tabMovies.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovies)).EndInit();
            this.grpMovieForm.ResumeLayout(false);
            this.grpMovieForm.PerformLayout();
            this.tabShowtimes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowtimes)).EndInit();
            this.grpShowtimeForm.ResumeLayout(false);
            this.grpShowtimeForm.PerformLayout();
            this.tabReports.ResumeLayout(false);
            this.tabReports.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHeaderUser;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabBooking;
        private System.Windows.Forms.GroupBox grpSelectMovie;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbMovies;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbShowtimes;
        private System.Windows.Forms.Label lblMovieInfo;
        private System.Windows.Forms.GroupBox grpSeats;
        private System.Windows.Forms.Label lblScreen;
        private System.Windows.Forms.Label lblLegendFree;
        private System.Windows.Forms.Label lblLegendSelected;
        private System.Windows.Forms.Label lblLegendBooked;
        private System.Windows.Forms.GroupBox grpBookConfirm;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCustName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCustPhone;
        private System.Windows.Forms.Label lblSelectedSeats;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Button btnConfirmBooking;
        private System.Windows.Forms.Button btnClearSelection;
        private System.Windows.Forms.TabPage tabMovies;
        private System.Windows.Forms.GroupBox grpMovieForm;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMovieTitle;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMovieGenre;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtMovieDuration;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMoviePrice;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtMovieDesc;
        private System.Windows.Forms.Button btnMovieAdd;
        private System.Windows.Forms.Button btnMovieUpdate;
        private System.Windows.Forms.Button btnMovieDelete;
        private System.Windows.Forms.Button btnMovieClear;
        private System.Windows.Forms.DataGridView dgvMovies;
        private System.Windows.Forms.TabPage tabShowtimes;
        private System.Windows.Forms.GroupBox grpShowtimeForm;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbShowMovie;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbHallName;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dtpShowTime;
        private System.Windows.Forms.Button btnShowAdd;
        private System.Windows.Forms.Button btnShowDelete;
        private System.Windows.Forms.DataGridView dgvShowtimes;
        private System.Windows.Forms.TabPage tabReports;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtSearchBooking;
        private System.Windows.Forms.Button btnSearchBooking;
        private System.Windows.Forms.Button btnCancelBooking;
        private System.Windows.Forms.DataGridView dgvBookings;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Button btnSeat_A1;
        private System.Windows.Forms.Button btnSeat_A2;
        private System.Windows.Forms.Button btnSeat_A3;
        private System.Windows.Forms.Button btnSeat_A4;
        private System.Windows.Forms.Button btnSeat_A5;
        private System.Windows.Forms.Button btnSeat_A6;
        private System.Windows.Forms.Button btnSeat_B1;
        private System.Windows.Forms.Button btnSeat_B2;
        private System.Windows.Forms.Button btnSeat_B3;
        private System.Windows.Forms.Button btnSeat_B4;
        private System.Windows.Forms.Button btnSeat_B5;
        private System.Windows.Forms.Button btnSeat_B6;
        private System.Windows.Forms.Button btnSeat_C1;
        private System.Windows.Forms.Button btnSeat_C2;
        private System.Windows.Forms.Button btnSeat_C3;
        private System.Windows.Forms.Button btnSeat_C4;
        private System.Windows.Forms.Button btnSeat_C5;
        private System.Windows.Forms.Button btnSeat_C6;
        private System.Windows.Forms.Button btnSeat_D1;
        private System.Windows.Forms.Button btnSeat_D2;
        private System.Windows.Forms.Button btnSeat_D3;
        private System.Windows.Forms.Button btnSeat_D4;
        private System.Windows.Forms.Button btnSeat_D5;
        private System.Windows.Forms.Button btnSeat_D6;
        private System.Windows.Forms.Button btnSeat_E1;
        private System.Windows.Forms.Button btnSeat_E2;
        private System.Windows.Forms.Button btnSeat_E3;
        private System.Windows.Forms.Button btnSeat_E4;
        private System.Windows.Forms.Button btnSeat_E5;
        private System.Windows.Forms.Button btnSeat_E6;
    }
}
