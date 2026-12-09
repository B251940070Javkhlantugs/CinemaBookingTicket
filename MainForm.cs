using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CinemaBookingSystem
{
    public partial class MainForm : Form
    {
        List<string> selectedSeats = new List<string>();
        decimal currentTicketPrice = 0;
        int selectedMovieIdForEdit = 0;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblHeaderUser.Text = $"Нэвтэрсэн: {DbHelper.CurrentUserFullName} ({DbHelper.CurrentUserRole})";

            // Хэрэв Кассчин бол Админы цэсүүдийг нууна
            if (DbHelper.CurrentUserRole != "Admin")
            {
                tabControl1.TabPages.Remove(tabMovies);
                tabControl1.TabPages.Remove(tabShowtimes);
            }

            if (cmbHallName.Items.Count > 0)
                cmbHallName.SelectedIndex = 0;

            LoadAllData();
        }

        private void LoadAllData()
        {
            LoadMoviesData();
            LoadShowtimesGrid();
            LoadBookingsReport("");
        }

        // ==========================================================
        // ХЭСЭГ 1: ТАСАЛБАР ЗАХИАЛГА (СУУДАЛ СОНГОХ БА ХАДГАЛАХ)
        // ==========================================================
        private void LoadMoviesData()
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string query = "SELECT MovieID, Title, Genre, DurationMinutes, TicketPrice, Description FROM Movies";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Захиалгын ComboBox
                    cmbMovies.DisplayMember = "Title";
                    cmbMovies.ValueMember = "MovieID";
                    cmbMovies.DataSource = dt.Copy();

                    // Цагийн хуваарь нэмэх ComboBox
                    cmbShowMovie.DisplayMember = "Title";
                    cmbShowMovie.ValueMember = "MovieID";
                    cmbShowMovie.DataSource = dt.Copy();

                    // Кино удирдлагын хүснэгт
                    dgvMovies.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Киноны мэдээлэл татахад алдаа гарлаа: " + ex.Message);
            }
        }

        private void cmbMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMovies.SelectedItem is DataRowView row)
            {
                int movieId = Convert.ToInt32(row["MovieID"]);
                currentTicketPrice = Convert.ToDecimal(row["TicketPrice"]);
                int duration = Convert.ToInt32(row["DurationMinutes"]);
                string genre = row["Genre"]?.ToString() ?? "";

                lblMovieInfo.Text = $"Үнэ: {currentTicketPrice:N0}₮ | Хугацаа: {duration} мин\nТөрөл: {genre}";
                LoadShowtimesForBooking(movieId);
            }
        }

        private void LoadShowtimesForBooking(int movieId)
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string query = @"SELECT ShowtimeID, 
                                     HallName + ' | ' + FORMAT(StartTime, 'yyyy-MM-dd HH:mm') AS DisplayInfo 
                                     FROM Showtimes 
                                     WHERE MovieID = @MovieID 
                                     ORDER BY StartTime";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@MovieID", movieId);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbShowtimes.DisplayMember = "DisplayInfo";
                    cmbShowtimes.ValueMember = "ShowtimeID";
                    cmbShowtimes.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        ResetSeatColors();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Цагийн хуваарь татахад алдаа гарлаа: " + ex.Message);
            }
        }

        private void cmbShowtimes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbShowtimes.SelectedValue != null && int.TryParse(cmbShowtimes.SelectedValue.ToString(), out int showtimeId))
            {
                RefreshSeats(showtimeId);
            }
        }

        private void ResetSeatColors()
        {
            selectedSeats.Clear();
            UpdateBookingSummary();

            foreach (Control ctrl in grpSeats.Controls)
            {
                if (ctrl is Button btn && btn.Name.StartsWith("btnSeat_"))
                {
                    btn.BackColor = Color.LightGray;
                    btn.ForeColor = Color.Black;
                }
            }
        }

        private void RefreshSeats(int showtimeId)
        {
            ResetSeatColors();

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT SeatNumber FROM Bookings WHERE ShowtimeID = @ShowtimeID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ShowtimeID", showtimeId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string bookedSeat = reader["SeatNumber"]?.ToString() ?? "";
                            foreach (Control ctrl in grpSeats.Controls)
                            {
                                if (ctrl is Button btn && btn.Text == bookedSeat)
                                {
                                    btn.BackColor = Color.IndianRed;
                                    btn.ForeColor = Color.White;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Суудлын төлөв шалгахад алдаа гарлаа: " + ex.Message);
            }
        }

        private void SeatButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.BackColor == Color.IndianRed)
            {
                MessageBox.Show("Энэ суудал аль хэдийн захиалагдсан байна!", "Анхаар");
                return;
            }

            if (btn.BackColor == Color.LightGray)
            {
                btn.BackColor = Color.LightGreen;
                selectedSeats.Add(btn.Text);
            }
            else if (btn.BackColor == Color.LightGreen)
            {
                btn.BackColor = Color.LightGray;
                selectedSeats.Remove(btn.Text);
            }

            UpdateBookingSummary();
        }

        private void UpdateBookingSummary()
        {
            if (selectedSeats.Count == 0)
            {
                lblSelectedSeats.Text = "Сонгосон суудал: Байхгүй";
                lblTotalAmount.Text = "Нийт дүн: 0₮";
            }
            else
            {
                lblSelectedSeats.Text = $"Сонгосон суудал ({selectedSeats.Count} ш): " + string.Join(", ", selectedSeats);
                decimal total = selectedSeats.Count * currentTicketPrice;
                lblTotalAmount.Text = $"Нийт дүн: {total:N0}₮";
            }
        }

        private void btnConfirmBooking_Click(object sender, EventArgs e)
        {
            if (cmbShowtimes.SelectedValue == null)
            {
                MessageBox.Show("Цагийн хуваариа сонгоно уу!", "Анхаар");
                return;
            }

            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Хамгийн багадаа 1 суудал сонгоно уу!", "Анхаар");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCustName.Text))
            {
                MessageBox.Show("Үйлчлүүлэгчийн нэрийг оруулна уу!", "Анхаар");
                txtCustName.Focus();
                return;
            }

            int showtimeId = Convert.ToInt32(cmbShowtimes.SelectedValue);
            string custName = txtCustName.Text.Trim();
            string custPhone = txtCustPhone.Text.Trim();
            string movieTitle = cmbMovies.Text;
            string showtimeInfo = cmbShowtimes.Text;
            string seatsStr = string.Join(", ", selectedSeats);
            decimal totalPaid = selectedSeats.Count * currentTicketPrice;

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    foreach (string seat in selectedSeats)
                    {
                        string sql = @"INSERT INTO Bookings (ShowtimeID, SeatNumber, CustomerName, CustomerPhone, TicketPrice) 
                                       VALUES (@ShowtimeID, @SeatNumber, @CustomerName, @CustomerPhone, @TicketPrice)";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@ShowtimeID", showtimeId);
                        cmd.Parameters.AddWithValue("@SeatNumber", seat);
                        cmd.Parameters.AddWithValue("@CustomerName", custName);
                        cmd.Parameters.AddWithValue("@CustomerPhone", custPhone);
                        cmd.Parameters.AddWithValue("@TicketPrice", currentTicketPrice);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Баримт (Тасалбар)-ын цонх нээж харуулна
                ReceiptForm receipt = new ReceiptForm(movieTitle, showtimeInfo, seatsStr, custName, custPhone, totalPaid);
                receipt.ShowDialog();

                txtCustName.Clear();
                txtCustPhone.Clear();
                RefreshSeats(showtimeId);
                LoadBookingsReport("");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Захиалга хадгалахад алдаа гарлаа: " + ex.Message);
            }
        }

        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            if (cmbShowtimes.SelectedValue != null && int.TryParse(cmbShowtimes.SelectedValue.ToString(), out int showtimeId))
            {
                RefreshSeats(showtimeId);
            }
        }

        // ==========================================================
        // ХЭСЭГ 2: КИНО БҮРТГЭЛ (CRUD - НЭМЭХ, ЗАСАХ, УСТГАХ)
        // ==========================================================
        private void dgvMovies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMovies.Rows[e.RowIndex];
                selectedMovieIdForEdit = Convert.ToInt32(row.Cells["MovieID"].Value);
                txtMovieTitle.Text = row.Cells["Title"].Value.ToString();
                txtMovieGenre.Text = row.Cells["Genre"].Value.ToString();
                txtMovieDuration.Text = row.Cells["DurationMinutes"].Value.ToString();
                txtMoviePrice.Text = row.Cells["TicketPrice"].Value.ToString();
                txtMovieDesc.Text = row.Cells["Description"].Value?.ToString() ?? "";
            }
        }

        private void btnMovieAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateMovieInputs(out int duration, out decimal price)) return;

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"INSERT INTO Movies (Title, Genre, DurationMinutes, TicketPrice, Description) 
                                   VALUES (@Title, @Genre, @Duration, @Price, @Desc)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Title", txtMovieTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@Genre", txtMovieGenre.Text.Trim());
                    cmd.Parameters.AddWithValue("@Duration", duration);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Desc", txtMovieDesc.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Шинэ кино амжилттай нэмэгдлээ!", "Амжилттай");
                ClearMovieInputs();
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Кино нэмэхэд алдаа гарлаа: " + ex.Message);
            }
        }

        private void btnMovieUpdate_Click(object sender, EventArgs e)
        {
            if (selectedMovieIdForEdit == 0)
            {
                MessageBox.Show("Засах киног хүснэгтээс сонгоно уу!", "Анхаар");
                return;
            }

            if (!ValidateMovieInputs(out int duration, out decimal price)) return;

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"UPDATE Movies 
                                   SET Title = @Title, Genre = @Genre, DurationMinutes = @Duration, 
                                       TicketPrice = @Price, Description = @Desc 
                                   WHERE MovieID = @MovieID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MovieID", selectedMovieIdForEdit);
                    cmd.Parameters.AddWithValue("@Title", txtMovieTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@Genre", txtMovieGenre.Text.Trim());
                    cmd.Parameters.AddWithValue("@Duration", duration);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Desc", txtMovieDesc.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Киноны мэдээлэл шинэчлэгдлээ!", "Амжилттай");
                ClearMovieInputs();
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Засварлахад алдаа гарлаа: " + ex.Message);
            }
        }

        private void btnMovieDelete_Click(object sender, EventArgs e)
        {
            if (selectedMovieIdForEdit == 0)
            {
                MessageBox.Show("Устгах киног хүснэгтээс сонгоно уу!", "Анхаар");
                return;
            }

            DialogResult confirm = MessageBox.Show("Энэ киног устгах уу? Холбоотой цагийн хуваарь болон захиалгууд мөн устана!", 
                                                   "Баталгаажуулах", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DbHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = "DELETE FROM Movies WHERE MovieID = @MovieID";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MovieID", selectedMovieIdForEdit);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Кино устгагдлаа!", "Амжилттай");
                    ClearMovieInputs();
                    LoadAllData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Устгахад алдаа гарлаа: " + ex.Message);
                }
            }
        }

        private void btnMovieClear_Click(object sender, EventArgs e)
        {
            ClearMovieInputs();
        }

        private void ClearMovieInputs()
        {
            selectedMovieIdForEdit = 0;
            txtMovieTitle.Clear();
            txtMovieGenre.Clear();
            txtMovieDuration.Clear();
            txtMoviePrice.Clear();
            txtMovieDesc.Clear();
        }

        private bool ValidateMovieInputs(out int duration, out decimal price)
        {
            duration = 0;
            price = 0;

            if (string.IsNullOrWhiteSpace(txtMovieTitle.Text) || string.IsNullOrWhiteSpace(txtMovieGenre.Text))
            {
                MessageBox.Show("Киноны нэр болон төрлийг заавал оруулна уу!");
                return false;
            }

            if (!int.TryParse(txtMovieDuration.Text, out duration) || duration <= 0)
            {
                MessageBox.Show("Үргэлжлэх хугацааг зөв тоогоор оруулна уу!");
                return false;
            }

            if (!decimal.TryParse(txtMoviePrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Тасалбарын үнийг зөв тоогоор оруулна уу!");
                return false;
            }

            return true;
        }

        // ==========================================================
        // ХЭСЭГ 3: ЦАГИЙН ХУВААРЬ УДИРДАХ
        // ==========================================================
        private void LoadShowtimesGrid()
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string sql = @"SELECT s.ShowtimeID, m.Title AS [Киноны нэр], s.HallName AS [Танхим], 
                                   FORMAT(s.StartTime, 'yyyy-MM-dd HH:mm') AS [Эхлэх цаг]
                                   FROM Showtimes s
                                   INNER JOIN Movies m ON s.MovieID = m.MovieID
                                   ORDER BY s.StartTime DESC";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvShowtimes.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Цагийн хуваарь ачаалахад алдаа гарлаа: " + ex.Message);
            }
        }

        private void btnShowAdd_Click(object sender, EventArgs e)
        {
            if (cmbShowMovie.SelectedValue == null)
            {
                MessageBox.Show("Киногоо сонгоно уу!");
                return;
            }

            int movieId = Convert.ToInt32(cmbShowMovie.SelectedValue);
            string hall = cmbHallName.Text;
            DateTime startTime = dtpShowTime.Value;

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "INSERT INTO Showtimes (MovieID, HallName, StartTime) VALUES (@MovieID, @Hall, @Time)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MovieID", movieId);
                    cmd.Parameters.AddWithValue("@Hall", hall);
                    cmd.Parameters.AddWithValue("@Time", startTime);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Цагийн хуваарь нэмэгдлээ!", "Амжилттай");
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Алдаа гарлаа: " + ex.Message);
            }
        }

        private void btnShowDelete_Click(object sender, EventArgs e)
        {
            if (dgvShowtimes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Устгах цагийн хуваариа хүснэгтээс сонгоно уу!");
                return;
            }

            int showtimeId = Convert.ToInt32(dgvShowtimes.SelectedRows[0].Cells["ShowtimeID"].Value);

            if (MessageBox.Show("Энэ цагийн хуваарийг устгах уу?", "Баталгаажуулах", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DbHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = "DELETE FROM Showtimes WHERE ShowtimeID = @ID";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@ID", showtimeId);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Устгагдлаа!", "Амжилттай");
                    LoadAllData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Алдаа гарлаа: " + ex.Message);
                }
            }
        }

        // ==========================================================
        // ХЭСЭГ 4: ЗАХИАЛГЫН ТҮҮХ БА БОРЛУУЛАЛТЫН ТАЙЛАН
        // ==========================================================
        private void LoadBookingsReport(string keyword)
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string sql = @"SELECT b.BookingID, m.Title AS [Кино], s.HallName AS [Танхим], 
                                   FORMAT(s.StartTime, 'yyyy-MM-dd HH:mm') AS [Үзвэрийн цаг],
                                   b.SeatNumber AS [Суудал], b.CustomerName AS [Үйлчлүүлэгч], 
                                   b.CustomerPhone AS [Утас], b.TicketPrice AS [Үнэ], 
                                   FORMAT(b.BookingDate, 'yyyy-MM-dd HH:mm') AS [Захиалсан огноо]
                                   FROM Bookings b
                                   INNER JOIN Showtimes s ON b.ShowtimeID = s.ShowtimeID
                                   INNER JOIN Movies m ON s.MovieID = m.MovieID
                                   WHERE b.CustomerName LIKE @Keyword OR m.Title LIKE @Keyword
                                   ORDER BY b.BookingID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvBookings.DataSource = dt;

                    // Нийт борлуулалтын дүнг бодох
                    decimal totalRevenue = 0;
                    foreach (DataRow r in dt.Rows)
                    {
                        totalRevenue += Convert.ToDecimal(r["Үнэ"]);
                    }
                    lblTotalRevenue.Text = $"Нийт борлуулалт: {dt.Rows.Count} тасалбар | Нийт орлого: {totalRevenue:N0}₮";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Тайлан татахад алдаа гарлаа: " + ex.Message);
            }
        }

        private void btnSearchBooking_Click(object sender, EventArgs e)
        {
            LoadBookingsReport(txtSearchBooking.Text.Trim());
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Цуцлах захиалгаа хүснэгтээс сонгоно уу!");
                return;
            }

            int bookingId = Convert.ToInt32(dgvBookings.SelectedRows[0].Cells["BookingID"].Value);

            if (MessageBox.Show("Сонгосон тасалбарын захиалгыг цуцлах уу?", "Баталгаажуулах", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = DbHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = "DELETE FROM Bookings WHERE BookingID = @ID";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@ID", bookingId);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Захиалга цуцлагдлаа. Суудал дахин сул боллоо!", "Амжилттай");
                    LoadBookingsReport(txtSearchBooking.Text.Trim());

                    if (cmbShowtimes.SelectedValue != null && int.TryParse(cmbShowtimes.SelectedValue.ToString(), out int showtimeId))
                    {
                        RefreshSeats(showtimeId);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Алдаа гарлаа: " + ex.Message);
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            this.Hide();
            login.ShowDialog();
            this.Close();
        }
    }
}
