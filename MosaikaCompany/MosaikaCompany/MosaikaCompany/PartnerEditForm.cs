using System;
using System.Drawing;
using System.Windows.Forms;

namespace MosaikaCompany
{
    public partial class PartnerEditForm : Form
    {
        public string PartnerType => textBoxType.Text.Trim();
        public string PartnerCompanyName => textBoxName.Text.Trim();
        public string LegalAddress => textBoxAddress.Text.Trim();
        public string Inn => textBoxInn.Text.Trim();
        public string DirectorName => textBoxDirector.Text.Trim();
        public string Phone => textBoxPhone.Text.Trim();
        public string Email => textBoxEmail.Text.Trim();
        public int Rating => (int)numericRating.Value;
        public decimal TotalSalesVolume => numericSales.Value;

        public PartnerEditForm(
            string title,
            string partnerType = "",
            string companyName = "",
            string legalAddress = "",
            string inn = "",
            string directorName = "",
            string phone = "",
            string email = "",
            int? rating = null,
            decimal? totalSalesVolume = null)
        {
            InitializeComponent();
            Text = title;
            ApplyStyleGuide();

            textBoxType.Text = partnerType;
            textBoxName.Text = companyName;
            textBoxAddress.Text = legalAddress;
            textBoxInn.Text = inn;
            textBoxDirector.Text = directorName;
            textBoxPhone.Text = phone;
            textBoxEmail.Text = email;
            numericRating.Value = rating ?? 3;
            numericSales.Value = totalSalesVolume ?? 0;
        }

        private void ApplyStyleGuide()
        {
            this.BackColor = Color.White;
            Color accentColor = ColorTranslator.FromHtml("#546F94");

            buttonOk.BackColor = accentColor;
            buttonOk.ForeColor = Color.White;
            buttonOk.FlatStyle = FlatStyle.Flat;

            buttonCancel.BackColor = accentColor;
            buttonCancel.ForeColor = Color.White;
            buttonCancel.FlatStyle = FlatStyle.Flat;
        }
    }
}

