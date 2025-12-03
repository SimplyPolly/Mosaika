using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MosaikaCompany
{
    public partial class OrderEditForm : Form
    {
        private const string PlaceholderStatus = "— выберите статус —";
        private static readonly string[] StatusOptions =
        {
            "Новая",
            "В процессе",
            "На согласовании",
            "Выполнена",
            "Отменена"
        };

        public int PartnerId
        {
            get
            {
                if (comboBoxPartner.SelectedValue == null) return 0;
                return (int)comboBoxPartner.SelectedValue;
            }
        }

        public int ManagerId
        {
            get
            {
                if (comboBoxManager.SelectedValue == null) return 0;
                return (int)comboBoxManager.SelectedValue;
            }
        }

        public DateTime OrderDate => dateTimePickerOrderDate.Value;
        public string Status => comboBoxStatus.SelectedIndex <= 0 ? string.Empty : comboBoxStatus.SelectedItem?.ToString() ?? string.Empty;
        public decimal? TotalAmount => numericTotalAmount.Value;
        public decimal? DiscountPercent => numericDiscount.Value;
        public decimal? FinalAmount => numericFinalAmount.Value;
        public bool PrepaymentReceived => checkBoxPrepayment.Checked;

        public OrderEditForm(
            string title,
            int partnerId = 0,
            int managerId = 0,
            DateTime? orderDate = null,
            string status = "Новая",
            decimal? totalAmount = null,
            decimal? discountPercent = null,
            decimal? finalAmount = null,
            bool prepaymentReceived = false)
        {
            InitializeComponent();
            Text = title;
            ApplyStyleGuide();
            LoadPartners();
            LoadManagers();
            LoadStatuses(status);

            SelectPartner(partnerId);

            SelectManager(managerId);

            dateTimePickerOrderDate.Value = orderDate ?? DateTime.Now;
            numericTotalAmount.Value = totalAmount ?? 0;
            numericDiscount.Value = discountPercent ?? 0;
            numericFinalAmount.Value = finalAmount ?? 0;
            checkBoxPrepayment.Checked = prepaymentReceived;
        }

        private void LoadPartners()
        {
            try
            {
                var sql = "SELECT partner_id, company_name FROM Partners ORDER BY company_name";
                var table = Module4DataProcessor.LoadFromDatabase(sql);
                InsertPlaceholderRow(table, "partner_id", "company_name", "— выберите партнёра —");
                comboBoxPartner.DataSource = table;
                comboBoxPartner.DisplayMember = "company_name";
                comboBoxPartner.ValueMember = "partner_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнёров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadManagers()
        {
            try
            {
                var sql = "SELECT employee_id, full_name FROM Employees ORDER BY full_name";
                var table = Module4DataProcessor.LoadFromDatabase(sql);
                InsertPlaceholderRow(table, "employee_id", "full_name", "— выберите менеджера —");
                comboBoxManager.DataSource = table;
                comboBoxManager.DisplayMember = "full_name";
                comboBoxManager.ValueMember = "employee_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки менеджеров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void InsertPlaceholderRow(DataTable table, string valueColumn, string textColumn, string placeholderText)
        {
            if (!table.Columns.Contains(valueColumn) || !table.Columns.Contains(textColumn))
            {
                return;
            }

            var placeholder = table.NewRow();
            placeholder[valueColumn] = 0;
            placeholder[textColumn] = placeholderText;
            table.Rows.InsertAt(placeholder, 0);
        }

        private void SelectPartner(int partnerId)
        {
            if (partnerId > 0)
            {
                comboBoxPartner.SelectedValue = partnerId;
            }
            else
            {
                comboBoxPartner.SelectedIndex = 0;
            }
        }

        private void SelectManager(int managerId)
        {
            if (managerId > 0)
            {
                comboBoxManager.SelectedValue = managerId;
            }
            else
            {
                comboBoxManager.SelectedIndex = 0;
            }
        }

        private void LoadStatuses(string currentStatus)
        {
            comboBoxStatus.Items.Clear();
            comboBoxStatus.Items.Add(PlaceholderStatus);
            foreach (var status in StatusOptions)
            {
                comboBoxStatus.Items.Add(status);
            }

            if (!string.IsNullOrWhiteSpace(currentStatus))
            {
                var index = comboBoxStatus.Items.IndexOf(currentStatus);
                if (index == -1)
                {
                    comboBoxStatus.Items.Add(currentStatus);
                    index = comboBoxStatus.Items.IndexOf(currentStatus);
                }
                comboBoxStatus.SelectedIndex = index;
            }
            else
            {
                comboBoxStatus.SelectedIndex = 0;
            }
        }
    }
}

