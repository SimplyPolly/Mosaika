using System;
using System.Drawing;
using System.Windows.Forms;

namespace MosaikaCompany
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ApplyStyleGuide();
        }

        private void ReloadOrders()
        {
            var sql = "SELECT order_id, partner_id, manager_id, order_date, status, " +
                      "total_amount, discount_percent, final_amount, prepayment_received " +
                      "FROM Orders";
            var table = Module4DataProcessor.LoadFromDatabase(sql);
            dataGridViewOrders.DataSource = table;
        }

        private void ReloadEmployees()
        {
            var sql = "SELECT employee_id, full_name, birth_date, passport_data, bank_details, " +
                      "family_status, health_status, hire_date FROM Employees";
            var table = Module4DataProcessor.LoadFromDatabase(sql);
            dataGridViewEmployees.DataSource = table;
        }

        private void ReloadPartners()
        {
            var sql = "SELECT partner_id, partner_type, company_name, legal_address, inn, " +
                      "director_name, phone, email, rating, total_sales_volume FROM Partners";
            var table = Module4DataProcessor.LoadFromDatabase(sql);
            dataGridViewPartners.DataSource = table;
        }

        private void ReloadMaterials()
        {
            var sql = "SELECT material_id, material_type, material_name, supplier_id, quantity_per_package, " +
                      "unit_of_measure, unit_cost, current_quantity, min_quantity " +
                      "FROM Materials";
            var table = Module4DataProcessor.LoadFromDatabase(sql);
            Module4DataProcessor.CalculateMaterialPurchasePlan(table);
            dataGridViewMaterials.DataSource = table;
        }

        private void ApplyStyleGuide()
        {
            this.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.BackColor = Color.White;

            Color secondaryColor = ColorTranslator.FromHtml("#ABCFCE");
            Color accentColor = ColorTranslator.FromHtml("#546F94");

            tabControlMain.BackColor = secondaryColor;
            labelTitle.ForeColor = Color.Black;

            ApplyStyleToControls(this, accentColor, secondaryColor);
        }

        private void ApplyStyleToControls(Control parent, Color accentColor, Color secondaryColor)
        {
            foreach (Control ctrl in parent.Controls)
            {
                ctrl.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point);

                if (ctrl is Button button)
                {
                    button.BackColor = accentColor;
                    button.ForeColor = Color.White;
                    button.FlatStyle = FlatStyle.Flat;
                }
                else if (ctrl is TabPage tabPage)
                {
                    tabPage.BackColor = secondaryColor;
                }
                else if (ctrl is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.White;
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = secondaryColor;
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                }

                if (ctrl.HasChildren)
                {
                    ApplyStyleToControls(ctrl, accentColor, secondaryColor);
                }
            }
        }

        private void buttonLoadOrders_Click(object sender, EventArgs e)
        {
            try
            {
                ReloadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonLoadEmployees_Click(object sender, EventArgs e)
        {
            try
            {
                ReloadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonLoadPartners_Click(object sender, EventArgs e)
        {
            try
            {
                ReloadPartners();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнёров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCalculateMaterials_Click(object sender, EventArgs e)
        {
            try
            {
                ReloadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчёта закупки материалов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAddMaterial_Click(object sender, EventArgs e)
        {
            using var form = new MaterialEditForm("Добавление материала");
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                Module4DataProcessor.InsertMaterial(
                    form.MaterialType,
                    form.MaterialName,
                    form.SupplierId,
                    form.QuantityPerPackage,
                    form.UnitOfMeasure,
                    form.UnitCost,
                    form.CurrentQuantity,
                    form.MinQuantity);

                ReloadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления материала: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonEditMaterial_Click(object sender, EventArgs e)
        {
            if (dataGridViewMaterials.CurrentRow == null)
            {
                MessageBox.Show("Выберите материал для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dataGridViewMaterials.CurrentRow;
            var dataRowView = row.DataBoundItem as System.Data.DataRowView;
            if (dataRowView == null)
            {
                MessageBox.Show("Ошибка получения данных строки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int materialId = Convert.ToInt32(dataRowView["material_id"]);

            using var form = new MaterialEditForm(
                "Редактирование материала",
                Convert.ToString(dataRowView["material_name"]) ?? string.Empty,
                Convert.ToString(dataRowView["material_type"]) ?? string.Empty,
                Convert.ToInt32(dataRowView["supplier_id"]),
                Convert.ToInt32(dataRowView["quantity_per_package"]),
                Convert.ToString(dataRowView["unit_of_measure"]) ?? "кг",
                Convert.ToDecimal(dataRowView["unit_cost"]),
                Convert.ToInt32(dataRowView["current_quantity"]),
                Convert.ToInt32(dataRowView["min_quantity"]));

            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                Module4DataProcessor.UpdateMaterial(
                    materialId,
                    form.MaterialType,
                    form.MaterialName,
                    form.SupplierId,
                    form.QuantityPerPackage,
                    form.UnitOfMeasure,
                    form.UnitCost,
                    form.CurrentQuantity,
                    form.MinQuantity);

                ReloadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения материала: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDeleteMaterial_Click(object sender, EventArgs e)
        {
            if (dataGridViewMaterials.CurrentRow == null)
            {
                MessageBox.Show("Выберите материал для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dataGridViewMaterials.CurrentRow;
            var dataRowView = row.DataBoundItem as System.Data.DataRowView;
            if (dataRowView == null)
            {
                MessageBox.Show("Ошибка получения данных строки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int materialId = Convert.ToInt32(dataRowView["material_id"]);

            var result = MessageBox.Show("Удалить выбранный материал?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Module4DataProcessor.DeleteMaterial(materialId);
                ReloadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления материала: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAddEmployee_Click(object sender, EventArgs e)
        {
            using var form = new EmployeeEditForm("Добавление сотрудника");
            if (form.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                Module4DataProcessor.InsertEmployee(
                    form.FullName, form.BirthDate, form.PassportData,
                    form.BankDetails, form.FamilyStatus, form.HealthStatus, form.HireDate);
                ReloadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления сотрудника: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonEditEmployee_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmployees.CurrentRow == null)
            {
                MessageBox.Show("Выберите сотрудника для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dataGridViewEmployees.CurrentRow;
            var dataRowView = row.DataBoundItem as System.Data.DataRowView;
            if (dataRowView == null)
            {
                MessageBox.Show("Ошибка получения данных строки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int employeeId = Convert.ToInt32(dataRowView["employee_id"]);

            using var form = new EmployeeEditForm(
                "Редактирование сотрудника",
                Convert.ToString(dataRowView["full_name"]) ?? string.Empty,
                dataRowView["birth_date"] != DBNull.Value ? Convert.ToDateTime(dataRowView["birth_date"]) : (DateTime?)null,
                Convert.ToString(dataRowView["passport_data"]) ?? string.Empty,
                Convert.ToString(dataRowView["bank_details"]) ?? string.Empty,
                Convert.ToString(dataRowView["family_status"]) ?? string.Empty,
                Convert.ToString(dataRowView["health_status"]) ?? string.Empty,
                dataRowView["hire_date"] != DBNull.Value ? Convert.ToDateTime(dataRowView["hire_date"]) : (DateTime?)null);

            if (form.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                Module4DataProcessor.UpdateEmployee(
                    employeeId, form.FullName, form.BirthDate, form.PassportData,
                    form.BankDetails, form.FamilyStatus, form.HealthStatus, form.HireDate);
                ReloadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения сотрудника: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmployees.CurrentRow == null)
            {
                MessageBox.Show("Выберите сотрудника для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dataGridViewEmployees.CurrentRow;
            var dataRowView = row.DataBoundItem as System.Data.DataRowView;
            if (dataRowView == null)
            {
                MessageBox.Show("Ошибка получения данных строки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int employeeId = Convert.ToInt32(dataRowView["employee_id"]);

            if (MessageBox.Show("Удалить выбранного сотрудника?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                Module4DataProcessor.DeleteEmployee(employeeId);
                ReloadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления сотрудника: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAddPartner_Click(object sender, EventArgs e)
        {
            using var form = new PartnerEditForm("Добавление партнёра");
            if (form.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                Module4DataProcessor.InsertPartner(
                    form.PartnerType, form.PartnerCompanyName, form.LegalAddress, form.Inn,
                    form.DirectorName, form.Phone, form.Email, form.Rating,
                    form.TotalSalesVolume > 0 ? (decimal?)form.TotalSalesVolume : null);
                ReloadPartners();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления партнёра: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonEditPartner_Click(object sender, EventArgs e)
        {
            if (dataGridViewPartners.CurrentRow == null)
            {
                MessageBox.Show("Выберите партнёра для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dataGridViewPartners.CurrentRow;
            var dataRowView = row.DataBoundItem as System.Data.DataRowView;
            if (dataRowView == null)
            {
                MessageBox.Show("Ошибка получения данных строки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int partnerId = Convert.ToInt32(dataRowView["partner_id"]);

            using var form = new PartnerEditForm(
                "Редактирование партнёра",
                Convert.ToString(dataRowView["partner_type"]) ?? string.Empty,
                Convert.ToString(dataRowView["company_name"]) ?? string.Empty,
                Convert.ToString(dataRowView["legal_address"]) ?? string.Empty,
                Convert.ToString(dataRowView["inn"]) ?? string.Empty,
                Convert.ToString(dataRowView["director_name"]) ?? string.Empty,
                Convert.ToString(dataRowView["phone"]) ?? string.Empty,
                Convert.ToString(dataRowView["email"]) ?? string.Empty,
                dataRowView["rating"] != DBNull.Value ? (int?)Convert.ToInt32(dataRowView["rating"]) : null,
                dataRowView["total_sales_volume"] != DBNull.Value ? (decimal?)Convert.ToDecimal(dataRowView["total_sales_volume"]) : null);

            if (form.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                Module4DataProcessor.UpdatePartner(
                    partnerId, form.PartnerType, form.PartnerCompanyName, form.LegalAddress, form.Inn,
                    form.DirectorName, form.Phone, form.Email, form.Rating,
                    form.TotalSalesVolume > 0 ? (decimal?)form.TotalSalesVolume : null);
                ReloadPartners();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения партнёра: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDeletePartner_Click(object sender, EventArgs e)
        {
            if (dataGridViewPartners.CurrentRow == null)
            {
                MessageBox.Show("Выберите партнёра для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dataGridViewPartners.CurrentRow;
            var dataRowView = row.DataBoundItem as System.Data.DataRowView;
            if (dataRowView == null)
            {
                MessageBox.Show("Ошибка получения данных строки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int partnerId = Convert.ToInt32(dataRowView["partner_id"]);

            if (MessageBox.Show("Удалить выбранного партнёра?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                Module4DataProcessor.DeletePartner(partnerId);
                ReloadPartners();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления партнёра: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAddOrder_Click(object sender, EventArgs e)
        {
            using var form = new OrderEditForm("Добавление заявки");
            if (form.ShowDialog(this) != DialogResult.OK) return;

            if (form.PartnerId == 0)
            {
                MessageBox.Show("Необходимо выбрать партнёра.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (form.ManagerId == 0)
            {
                MessageBox.Show("Необходимо выбрать менеджера.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(form.Status))
            {
                MessageBox.Show("Необходимо выбрать статус.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Module4DataProcessor.InsertOrder(
                    form.PartnerId, form.ManagerId, form.OrderDate, form.Status,
                    form.TotalAmount,
                    form.DiscountPercent,
                    form.FinalAmount,
                    form.PrepaymentReceived);
                ReloadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления заявки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonEditOrder_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.CurrentRow == null)
            {
                MessageBox.Show("Выберите заявку для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dataGridViewOrders.CurrentRow;
            var dataRowView = row.DataBoundItem as System.Data.DataRowView;
            if (dataRowView == null)
            {
                MessageBox.Show("Ошибка получения данных строки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int orderId = Convert.ToInt32(dataRowView["order_id"]);
            var partnerId = dataRowView["partner_id"] != DBNull.Value ? Convert.ToInt32(dataRowView["partner_id"]) : 0;
            var managerId = dataRowView["manager_id"] != DBNull.Value ? Convert.ToInt32(dataRowView["manager_id"]) : 0;
            
            using var form = new OrderEditForm(
                "Редактирование заявки",
                partnerId,
                managerId,
                dataRowView["order_date"] != DBNull.Value ? Convert.ToDateTime(dataRowView["order_date"]) : (DateTime?)null,
                Convert.ToString(dataRowView["status"]) ?? "Новая",
                dataRowView["total_amount"] != DBNull.Value ? (decimal?)Convert.ToDecimal(dataRowView["total_amount"]) : null,
                dataRowView["discount_percent"] != DBNull.Value ? (decimal?)Convert.ToDecimal(dataRowView["discount_percent"]) : null,
                dataRowView["final_amount"] != DBNull.Value ? (decimal?)Convert.ToDecimal(dataRowView["final_amount"]) : null,
                dataRowView["prepayment_received"] != DBNull.Value && Convert.ToBoolean(dataRowView["prepayment_received"]));

            if (form.ShowDialog(this) != DialogResult.OK) return;

            if (string.IsNullOrWhiteSpace(form.Status))
            {
                MessageBox.Show("Необходимо выбрать статус.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Module4DataProcessor.UpdateOrder(
                    orderId, form.PartnerId, form.ManagerId, form.OrderDate, form.Status,
                    form.TotalAmount,
                    form.DiscountPercent,
                    form.FinalAmount,
                    form.PrepaymentReceived);
                ReloadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения заявки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDeleteOrder_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.CurrentRow == null)
            {
                MessageBox.Show("Выберите заявку для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dataGridViewOrders.CurrentRow;
            var dataRowView = row.DataBoundItem as System.Data.DataRowView;
            if (dataRowView == null)
            {
                MessageBox.Show("Ошибка получения данных строки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int orderId = Convert.ToInt32(dataRowView["order_id"]);

            if (MessageBox.Show("Удалить выбранную заявку?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                Module4DataProcessor.DeleteOrder(orderId);
                ReloadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления заявки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
