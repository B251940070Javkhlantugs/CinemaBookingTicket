using System;
using System.Windows.Forms;

namespace CinemaBookingSystem
{
    public partial class ReceiptForm : Form
    {
        public ReceiptForm(string movie, string showtime, string seats, string customer, string phone, decimal total)
        {
            InitializeComponent();

            lblReceiptDetails.Text =
                $"--------------------------------------\n" +
                $"Кино       : {movie}\n" +
                $"Цаг/Танхим : {showtime}\n" +
                $"Суудал     : {seats}\n" +
                $"Захиалагч  : {customer}\n" +
                $"Утас       : {(string.IsNullOrEmpty(phone) ? "-" : phone)}\n" +
                $"Огноо      : {DateTime.Now:yyyy-MM-dd HH:mm}\n" +
                $"--------------------------------------\n" +
                $"НИЙТ ТӨЛСӨН: {total:N0}₮\n" +
                $"Кассчин    : {DbHelper.CurrentUserFullName}";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
