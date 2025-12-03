using System;
using System.Drawing;
using System.Windows.Forms;

namespace MosaikaCompany
{
    public partial class EmployeeEditForm : Form
    {
        public string FullName => textBoxName.Text.Trim();
        public DateTime BirthDate => dateTimePickerBirthDate.Value.Date;
        public string PassportData => textBoxPassport.Text.Trim();
        public string BankDetails => textBoxBank.Text.Trim();
        public string FamilyStatus => textBoxFamily.Text.Trim();
        public string HealthStatus => textBoxHealth.Text.Trim();
        public DateTime HireDate => dateTimePickerHireDate.Value.Date;

        public EmployeeEditForm(
            string title,
            string fullName = "",
            DateTime? birthDate = null,
            string passportData = "",
            string bankDetails = "",
            string familyStatus = "",
            string healthStatus = "",
            DateTime? hireDate = null)
        {
            InitializeComponent();
            Text = title;
            ApplyStyleGuide();

            textBoxName.Text = fullName;
            dateTimePickerBirthDate.Value = birthDate ?? DateTime.Now.AddYears(-30);
            textBoxPassport.Text = passportData;
            textBoxBank.Text = bankDetails;
            textBoxFamily.Text = familyStatus;
            textBoxHealth.Text = healthStatus;
            dateTimePickerHireDate.Value = hireDate ?? DateTime.Now;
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

