namespace MosaikaCompany
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPageOrders;
        private System.Windows.Forms.TabPage tabPageEmployees;
        private System.Windows.Forms.TabPage tabPagePartners;
        private System.Windows.Forms.TabPage tabPageMaterials;
        private System.Windows.Forms.DataGridView dataGridViewOrders;
        private System.Windows.Forms.DataGridView dataGridViewEmployees;
        private System.Windows.Forms.DataGridView dataGridViewPartners;
        private System.Windows.Forms.DataGridView dataGridViewMaterials;
        private System.Windows.Forms.Button buttonLoadOrders;
        private System.Windows.Forms.Button buttonAddOrder;
        private System.Windows.Forms.Button buttonEditOrder;
        private System.Windows.Forms.Button buttonDeleteOrder;
        private System.Windows.Forms.Button buttonLoadEmployees;
        private System.Windows.Forms.Button buttonAddEmployee;
        private System.Windows.Forms.Button buttonEditEmployee;
        private System.Windows.Forms.Button buttonDeleteEmployee;
        private System.Windows.Forms.Button buttonLoadPartners;
        private System.Windows.Forms.Button buttonAddPartner;
        private System.Windows.Forms.Button buttonEditPartner;
        private System.Windows.Forms.Button buttonDeletePartner;
        private System.Windows.Forms.Button buttonCalculateMaterials;
        private System.Windows.Forms.Button buttonAddMaterial;
        private System.Windows.Forms.Button buttonEditMaterial;
        private System.Windows.Forms.Button buttonDeleteMaterial;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.PictureBox pictureBoxLogo;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tabControlMain = new TabControl();
            tabPageOrders = new TabPage();
            buttonDeleteOrder = new Button();
            buttonEditOrder = new Button();
            buttonAddOrder = new Button();
            buttonLoadOrders = new Button();
            dataGridViewOrders = new DataGridView();
            colOrderId = new DataGridViewTextBoxColumn();
            colOrderPartnerId = new DataGridViewTextBoxColumn();
            colManagerId = new DataGridViewTextBoxColumn();
            colOrderDate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colTotalAmount = new DataGridViewTextBoxColumn();
            colDiscount = new DataGridViewTextBoxColumn();
            colFinalAmount = new DataGridViewTextBoxColumn();
            colPrepayment = new DataGridViewCheckBoxColumn();
            tabPageEmployees = new TabPage();
            buttonDeleteEmployee = new Button();
            buttonEditEmployee = new Button();
            buttonAddEmployee = new Button();
            buttonLoadEmployees = new Button();
            dataGridViewEmployees = new DataGridView();
            colEmployeeId = new DataGridViewTextBoxColumn();
            colEmployeeName = new DataGridViewTextBoxColumn();
            colBirthDate = new DataGridViewTextBoxColumn();
            colPassport = new DataGridViewTextBoxColumn();
            colBank = new DataGridViewTextBoxColumn();
            colFamily = new DataGridViewTextBoxColumn();
            colHealth = new DataGridViewTextBoxColumn();
            colHire = new DataGridViewTextBoxColumn();
            tabPagePartners = new TabPage();
            buttonDeletePartner = new Button();
            buttonEditPartner = new Button();
            buttonAddPartner = new Button();
            buttonLoadPartners = new Button();
            dataGridViewPartners = new DataGridView();
            colPartnerIdGrid = new DataGridViewTextBoxColumn();
            colPartnerType = new DataGridViewTextBoxColumn();
            colPartnerName = new DataGridViewTextBoxColumn();
            colLegalAddress = new DataGridViewTextBoxColumn();
            colInn = new DataGridViewTextBoxColumn();
            colDirector = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colRating = new DataGridViewTextBoxColumn();
            colTotalSales = new DataGridViewTextBoxColumn();
            tabPageMaterials = new TabPage();
            buttonDeleteMaterial = new Button();
            buttonEditMaterial = new Button();
            buttonAddMaterial = new Button();
            buttonCalculateMaterials = new Button();
            dataGridViewMaterials = new DataGridView();
            colMaterialId = new DataGridViewTextBoxColumn();
            colMaterialType = new DataGridViewTextBoxColumn();
            colMaterialName = new DataGridViewTextBoxColumn();
            colSupplierId = new DataGridViewTextBoxColumn();
            colQtyPerPack = new DataGridViewTextBoxColumn();
            colUnit = new DataGridViewTextBoxColumn();
            colUnitCost = new DataGridViewTextBoxColumn();
            colCurrentQty = new DataGridViewTextBoxColumn();
            colMinQty = new DataGridViewTextBoxColumn();
            colPurchaseQty = new DataGridViewTextBoxColumn();
            colPurchaseCost = new DataGridViewTextBoxColumn();
            labelTitle = new Label();
            pictureBoxLogo = new PictureBox();
            tabControlMain.SuspendLayout();
            tabPageOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOrders).BeginInit();
            tabPageEmployees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).BeginInit();
            tabPagePartners.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPartners).BeginInit();
            tabPageMaterials.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMaterials).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // tabControlMain
            // 
            tabControlMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControlMain.Controls.Add(tabPageOrders);
            tabControlMain.Controls.Add(tabPageEmployees);
            tabControlMain.Controls.Add(tabPagePartners);
            tabControlMain.Controls.Add(tabPageMaterials);
            tabControlMain.Location = new Point(12, 72);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1201, 500);
            tabControlMain.TabIndex = 0;
            // 
            // tabPageOrders
            // 
            tabPageOrders.Controls.Add(buttonDeleteOrder);
            tabPageOrders.Controls.Add(buttonEditOrder);
            tabPageOrders.Controls.Add(buttonAddOrder);
            tabPageOrders.Controls.Add(buttonLoadOrders);
            tabPageOrders.Controls.Add(dataGridViewOrders);
            tabPageOrders.Location = new Point(4, 29);
            tabPageOrders.Name = "tabPageOrders";
            tabPageOrders.Padding = new Padding(3);
            tabPageOrders.Size = new Size(1193, 467);
            tabPageOrders.TabIndex = 0;
            tabPageOrders.Text = "Заказы";
            tabPageOrders.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteOrder
            // 
            buttonDeleteOrder.Location = new Point(218, 6);
            buttonDeleteOrder.Name = "buttonDeleteOrder";
            buttonDeleteOrder.Size = new Size(100, 29);
            buttonDeleteOrder.TabIndex = 4;
            buttonDeleteOrder.Text = "Удалить";
            buttonDeleteOrder.UseVisualStyleBackColor = true;
            buttonDeleteOrder.Click += buttonDeleteOrder_Click;
            // 
            // buttonEditOrder
            // 
            buttonEditOrder.Location = new Point(112, 6);
            buttonEditOrder.Name = "buttonEditOrder";
            buttonEditOrder.Size = new Size(100, 29);
            buttonEditOrder.TabIndex = 3;
            buttonEditOrder.Text = "Изменить";
            buttonEditOrder.UseVisualStyleBackColor = true;
            buttonEditOrder.Click += buttonEditOrder_Click;
            // 
            // buttonAddOrder
            // 
            buttonAddOrder.Location = new Point(6, 6);
            buttonAddOrder.Name = "buttonAddOrder";
            buttonAddOrder.Size = new Size(100, 29);
            buttonAddOrder.TabIndex = 2;
            buttonAddOrder.Text = "Добавить";
            buttonAddOrder.UseVisualStyleBackColor = true;
            buttonAddOrder.Click += buttonAddOrder_Click;
            // 
            // buttonLoadOrders
            // 
            buttonLoadOrders.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonLoadOrders.Location = new Point(1029, 6);
            buttonLoadOrders.Name = "buttonLoadOrders";
            buttonLoadOrders.Size = new Size(158, 29);
            buttonLoadOrders.TabIndex = 1;
            buttonLoadOrders.Text = "Загрузить заказы";
            buttonLoadOrders.UseVisualStyleBackColor = true;
            buttonLoadOrders.Click += buttonLoadOrders_Click;
            // 
            // dataGridViewOrders
            // 
            dataGridViewOrders.AllowUserToAddRows = false;
            dataGridViewOrders.AllowUserToDeleteRows = false;
            dataGridViewOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOrders.Columns.AddRange(new DataGridViewColumn[] { colOrderId, colOrderPartnerId, colManagerId, colOrderDate, colStatus, colTotalAmount, colDiscount, colFinalAmount, colPrepayment });
            dataGridViewOrders.Location = new Point(6, 41);
            dataGridViewOrders.Name = "dataGridViewOrders";
            dataGridViewOrders.ReadOnly = true;
            dataGridViewOrders.RowHeadersWidth = 51;
            dataGridViewOrders.Size = new Size(1181, 420);
            dataGridViewOrders.TabIndex = 0;
            // 
            // colOrderId
            // 
            colOrderId.DataPropertyName = "order_id";
            colOrderId.HeaderText = "ID заявки";
            colOrderId.MinimumWidth = 6;
            colOrderId.Name = "colOrderId";
            colOrderId.ReadOnly = true;
            // 
            // colOrderPartnerId
            // 
            colOrderPartnerId.DataPropertyName = "partner_id";
            colOrderPartnerId.HeaderText = "Партнёр";
            colOrderPartnerId.MinimumWidth = 6;
            colOrderPartnerId.Name = "colOrderPartnerId";
            colOrderPartnerId.ReadOnly = true;
            // 
            // colManagerId
            // 
            colManagerId.DataPropertyName = "manager_id";
            colManagerId.HeaderText = "Менеджер";
            colManagerId.MinimumWidth = 6;
            colManagerId.Name = "colManagerId";
            colManagerId.ReadOnly = true;
            // 
            // colOrderDate
            // 
            colOrderDate.DataPropertyName = "order_date";
            colOrderDate.HeaderText = "Дата заявки";
            colOrderDate.MinimumWidth = 6;
            colOrderDate.Name = "colOrderDate";
            colOrderDate.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "status";
            colStatus.HeaderText = "Статус";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colTotalAmount
            // 
            colTotalAmount.DataPropertyName = "total_amount";
            colTotalAmount.HeaderText = "Сумма";
            colTotalAmount.MinimumWidth = 6;
            colTotalAmount.Name = "colTotalAmount";
            colTotalAmount.ReadOnly = true;
            // 
            // colDiscount
            // 
            colDiscount.DataPropertyName = "discount_percent";
            colDiscount.HeaderText = "Скидка, %";
            colDiscount.MinimumWidth = 6;
            colDiscount.Name = "colDiscount";
            colDiscount.ReadOnly = true;
            // 
            // colFinalAmount
            // 
            colFinalAmount.DataPropertyName = "final_amount";
            colFinalAmount.HeaderText = "Итоговая сумма";
            colFinalAmount.MinimumWidth = 6;
            colFinalAmount.Name = "colFinalAmount";
            colFinalAmount.ReadOnly = true;
            // 
            // colPrepayment
            // 
            colPrepayment.DataPropertyName = "prepayment_received";
            colPrepayment.HeaderText = "Предоплата";
            colPrepayment.MinimumWidth = 6;
            colPrepayment.Name = "colPrepayment";
            colPrepayment.ReadOnly = true;
            // 
            // tabPageEmployees
            // 
            tabPageEmployees.Controls.Add(buttonDeleteEmployee);
            tabPageEmployees.Controls.Add(buttonEditEmployee);
            tabPageEmployees.Controls.Add(buttonAddEmployee);
            tabPageEmployees.Controls.Add(buttonLoadEmployees);
            tabPageEmployees.Controls.Add(dataGridViewEmployees);
            tabPageEmployees.Location = new Point(4, 29);
            tabPageEmployees.Name = "tabPageEmployees";
            tabPageEmployees.Padding = new Padding(3);
            tabPageEmployees.Size = new Size(1193, 467);
            tabPageEmployees.TabIndex = 1;
            tabPageEmployees.Text = "Сотрудники";
            tabPageEmployees.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteEmployee
            // 
            buttonDeleteEmployee.Location = new Point(218, 6);
            buttonDeleteEmployee.Name = "buttonDeleteEmployee";
            buttonDeleteEmployee.Size = new Size(100, 29);
            buttonDeleteEmployee.TabIndex = 5;
            buttonDeleteEmployee.Text = "Удалить";
            buttonDeleteEmployee.UseVisualStyleBackColor = true;
            buttonDeleteEmployee.Click += buttonDeleteEmployee_Click;
            // 
            // buttonEditEmployee
            // 
            buttonEditEmployee.Location = new Point(112, 6);
            buttonEditEmployee.Name = "buttonEditEmployee";
            buttonEditEmployee.Size = new Size(100, 29);
            buttonEditEmployee.TabIndex = 4;
            buttonEditEmployee.Text = "Изменить";
            buttonEditEmployee.UseVisualStyleBackColor = true;
            buttonEditEmployee.Click += buttonEditEmployee_Click;
            // 
            // buttonAddEmployee
            // 
            buttonAddEmployee.Location = new Point(6, 6);
            buttonAddEmployee.Name = "buttonAddEmployee";
            buttonAddEmployee.Size = new Size(100, 29);
            buttonAddEmployee.TabIndex = 3;
            buttonAddEmployee.Text = "Добавить";
            buttonAddEmployee.UseVisualStyleBackColor = true;
            buttonAddEmployee.Click += buttonAddEmployee_Click;
            // 
            // buttonLoadEmployees
            // 
            buttonLoadEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonLoadEmployees.Location = new Point(1029, 6);
            buttonLoadEmployees.Name = "buttonLoadEmployees";
            buttonLoadEmployees.Size = new Size(158, 29);
            buttonLoadEmployees.TabIndex = 2;
            buttonLoadEmployees.Text = "Загрузить сотрудников";
            buttonLoadEmployees.UseVisualStyleBackColor = true;
            buttonLoadEmployees.Click += buttonLoadEmployees_Click;
            // 
            // dataGridViewEmployees
            // 
            dataGridViewEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmployees.Columns.AddRange(new DataGridViewColumn[] { colEmployeeId, colEmployeeName, colBirthDate, colPassport, colBank, colFamily, colHealth, colHire });
            dataGridViewEmployees.Location = new Point(6, 41);
            dataGridViewEmployees.Name = "dataGridViewEmployees";
            dataGridViewEmployees.RowHeadersWidth = 51;
            dataGridViewEmployees.Size = new Size(1181, 420);
            dataGridViewEmployees.TabIndex = 1;
            // 
            // colEmployeeId
            // 
            colEmployeeId.DataPropertyName = "employee_id";
            colEmployeeId.HeaderText = "ID";
            colEmployeeId.MinimumWidth = 6;
            colEmployeeId.Name = "colEmployeeId";
            // 
            // colEmployeeName
            // 
            colEmployeeName.DataPropertyName = "full_name";
            colEmployeeName.HeaderText = "ФИО";
            colEmployeeName.MinimumWidth = 6;
            colEmployeeName.Name = "colEmployeeName";
            // 
            // colBirthDate
            // 
            colBirthDate.DataPropertyName = "birth_date";
            colBirthDate.HeaderText = "Дата рождения";
            colBirthDate.MinimumWidth = 6;
            colBirthDate.Name = "colBirthDate";
            // 
            // colPassport
            // 
            colPassport.DataPropertyName = "passport_data";
            colPassport.HeaderText = "Паспорт";
            colPassport.MinimumWidth = 6;
            colPassport.Name = "colPassport";
            // 
            // colBank
            // 
            colBank.DataPropertyName = "bank_details";
            colBank.HeaderText = "Банк. реквизиты";
            colBank.MinimumWidth = 6;
            colBank.Name = "colBank";
            // 
            // colFamily
            // 
            colFamily.DataPropertyName = "family_status";
            colFamily.HeaderText = "Семейное положение";
            colFamily.MinimumWidth = 6;
            colFamily.Name = "colFamily";
            // 
            // colHealth
            // 
            colHealth.DataPropertyName = "health_status";
            colHealth.HeaderText = "Здоровье";
            colHealth.MinimumWidth = 6;
            colHealth.Name = "colHealth";
            // 
            // colHire
            // 
            colHire.DataPropertyName = "hire_date";
            colHire.HeaderText = "Принят на работу";
            colHire.MinimumWidth = 6;
            colHire.Name = "colHire";
            // 
            // tabPagePartners
            // 
            tabPagePartners.Controls.Add(buttonDeletePartner);
            tabPagePartners.Controls.Add(buttonEditPartner);
            tabPagePartners.Controls.Add(buttonAddPartner);
            tabPagePartners.Controls.Add(buttonLoadPartners);
            tabPagePartners.Controls.Add(dataGridViewPartners);
            tabPagePartners.Location = new Point(4, 29);
            tabPagePartners.Name = "tabPagePartners";
            tabPagePartners.Padding = new Padding(3);
            tabPagePartners.Size = new Size(1193, 467);
            tabPagePartners.TabIndex = 2;
            tabPagePartners.Text = "Партнёры";
            tabPagePartners.UseVisualStyleBackColor = true;
            // 
            // buttonDeletePartner
            // 
            buttonDeletePartner.Location = new Point(218, 6);
            buttonDeletePartner.Name = "buttonDeletePartner";
            buttonDeletePartner.Size = new Size(100, 29);
            buttonDeletePartner.TabIndex = 5;
            buttonDeletePartner.Text = "Удалить";
            buttonDeletePartner.UseVisualStyleBackColor = true;
            buttonDeletePartner.Click += buttonDeletePartner_Click;
            // 
            // buttonEditPartner
            // 
            buttonEditPartner.Location = new Point(112, 6);
            buttonEditPartner.Name = "buttonEditPartner";
            buttonEditPartner.Size = new Size(100, 29);
            buttonEditPartner.TabIndex = 4;
            buttonEditPartner.Text = "Изменить";
            buttonEditPartner.UseVisualStyleBackColor = true;
            buttonEditPartner.Click += buttonEditPartner_Click;
            // 
            // buttonAddPartner
            // 
            buttonAddPartner.Location = new Point(6, 6);
            buttonAddPartner.Name = "buttonAddPartner";
            buttonAddPartner.Size = new Size(100, 29);
            buttonAddPartner.TabIndex = 3;
            buttonAddPartner.Text = "Добавить";
            buttonAddPartner.UseVisualStyleBackColor = true;
            buttonAddPartner.Click += buttonAddPartner_Click;
            // 
            // buttonLoadPartners
            // 
            buttonLoadPartners.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonLoadPartners.Location = new Point(1029, 6);
            buttonLoadPartners.Name = "buttonLoadPartners";
            buttonLoadPartners.Size = new Size(158, 29);
            buttonLoadPartners.TabIndex = 2;
            buttonLoadPartners.Text = "Загрузить партнёров";
            buttonLoadPartners.UseVisualStyleBackColor = true;
            buttonLoadPartners.Click += buttonLoadPartners_Click;
            // 
            // dataGridViewPartners
            // 
            dataGridViewPartners.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewPartners.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPartners.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPartners.Columns.AddRange(new DataGridViewColumn[] { colPartnerIdGrid, colPartnerType, colPartnerName, colLegalAddress, colInn, colDirector, colPhone, colEmail, colRating, colTotalSales });
            dataGridViewPartners.Location = new Point(6, 41);
            dataGridViewPartners.Name = "dataGridViewPartners";
            dataGridViewPartners.RowHeadersWidth = 51;
            dataGridViewPartners.Size = new Size(1181, 420);
            dataGridViewPartners.TabIndex = 1;
            // 
            // colPartnerIdGrid
            // 
            colPartnerIdGrid.DataPropertyName = "partner_id";
            colPartnerIdGrid.HeaderText = "ID";
            colPartnerIdGrid.MinimumWidth = 6;
            colPartnerIdGrid.Name = "colPartnerIdGrid";
            // 
            // colPartnerType
            // 
            colPartnerType.DataPropertyName = "partner_type";
            colPartnerType.HeaderText = "Тип";
            colPartnerType.MinimumWidth = 6;
            colPartnerType.Name = "colPartnerType";
            // 
            // colPartnerName
            // 
            colPartnerName.DataPropertyName = "company_name";
            colPartnerName.HeaderText = "Компания";
            colPartnerName.MinimumWidth = 6;
            colPartnerName.Name = "colPartnerName";
            // 
            // colLegalAddress
            // 
            colLegalAddress.DataPropertyName = "legal_address";
            colLegalAddress.HeaderText = "Юр. адрес";
            colLegalAddress.MinimumWidth = 6;
            colLegalAddress.Name = "colLegalAddress";
            // 
            // colInn
            // 
            colInn.DataPropertyName = "inn";
            colInn.HeaderText = "ИНН";
            colInn.MinimumWidth = 6;
            colInn.Name = "colInn";
            // 
            // colDirector
            // 
            colDirector.DataPropertyName = "director_name";
            colDirector.HeaderText = "Директор";
            colDirector.MinimumWidth = 6;
            colDirector.Name = "colDirector";
            // 
            // colPhone
            // 
            colPhone.DataPropertyName = "phone";
            colPhone.HeaderText = "Телефон";
            colPhone.MinimumWidth = 6;
            colPhone.Name = "colPhone";
            // 
            // colEmail
            // 
            colEmail.DataPropertyName = "email";
            colEmail.HeaderText = "Email";
            colEmail.MinimumWidth = 6;
            colEmail.Name = "colEmail";
            // 
            // colRating
            // 
            colRating.DataPropertyName = "rating";
            colRating.HeaderText = "Рейтинг";
            colRating.MinimumWidth = 6;
            colRating.Name = "colRating";
            // 
            // colTotalSales
            // 
            colTotalSales.DataPropertyName = "total_sales_volume";
            colTotalSales.HeaderText = "Объём продаж";
            colTotalSales.MinimumWidth = 6;
            colTotalSales.Name = "colTotalSales";
            // 
            // tabPageMaterials
            // 
            tabPageMaterials.Controls.Add(buttonDeleteMaterial);
            tabPageMaterials.Controls.Add(buttonEditMaterial);
            tabPageMaterials.Controls.Add(buttonAddMaterial);
            tabPageMaterials.Controls.Add(buttonCalculateMaterials);
            tabPageMaterials.Controls.Add(dataGridViewMaterials);
            tabPageMaterials.Location = new Point(4, 29);
            tabPageMaterials.Name = "tabPageMaterials";
            tabPageMaterials.Padding = new Padding(3);
            tabPageMaterials.Size = new Size(1193, 467);
            tabPageMaterials.TabIndex = 3;
            tabPageMaterials.Text = "Материалы";
            tabPageMaterials.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteMaterial
            // 
            buttonDeleteMaterial.Location = new Point(218, 6);
            buttonDeleteMaterial.Name = "buttonDeleteMaterial";
            buttonDeleteMaterial.Size = new Size(100, 29);
            buttonDeleteMaterial.TabIndex = 5;
            buttonDeleteMaterial.Text = "Удалить";
            buttonDeleteMaterial.UseVisualStyleBackColor = true;
            buttonDeleteMaterial.Click += buttonDeleteMaterial_Click;
            // 
            // buttonEditMaterial
            // 
            buttonEditMaterial.Location = new Point(112, 6);
            buttonEditMaterial.Name = "buttonEditMaterial";
            buttonEditMaterial.Size = new Size(100, 29);
            buttonEditMaterial.TabIndex = 4;
            buttonEditMaterial.Text = "Изменить";
            buttonEditMaterial.UseVisualStyleBackColor = true;
            buttonEditMaterial.Click += buttonEditMaterial_Click;
            // 
            // buttonAddMaterial
            // 
            buttonAddMaterial.Location = new Point(6, 6);
            buttonAddMaterial.Name = "buttonAddMaterial";
            buttonAddMaterial.Size = new Size(100, 29);
            buttonAddMaterial.TabIndex = 3;
            buttonAddMaterial.Text = "Добавить";
            buttonAddMaterial.UseVisualStyleBackColor = true;
            buttonAddMaterial.Click += buttonAddMaterial_Click;
            // 
            // buttonCalculateMaterials
            // 
            buttonCalculateMaterials.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCalculateMaterials.Location = new Point(1029, 6);
            buttonCalculateMaterials.Name = "buttonCalculateMaterials";
            buttonCalculateMaterials.Size = new Size(158, 29);
            buttonCalculateMaterials.TabIndex = 2;
            buttonCalculateMaterials.Text = "Рассчитать закупку";
            buttonCalculateMaterials.UseVisualStyleBackColor = true;
            buttonCalculateMaterials.Click += buttonCalculateMaterials_Click;
            // 
            // dataGridViewMaterials
            // 
            dataGridViewMaterials.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewMaterials.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMaterials.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMaterials.Columns.AddRange(new DataGridViewColumn[] { colMaterialId, colMaterialType, colMaterialName, colSupplierId, colQtyPerPack, colUnit, colUnitCost, colCurrentQty, colMinQty, colPurchaseQty, colPurchaseCost });
            dataGridViewMaterials.Location = new Point(6, 41);
            dataGridViewMaterials.Name = "dataGridViewMaterials";
            dataGridViewMaterials.RowHeadersWidth = 51;
            dataGridViewMaterials.Size = new Size(1181, 420);
            dataGridViewMaterials.TabIndex = 1;
            // 
            // colMaterialId
            // 
            colMaterialId.DataPropertyName = "material_id";
            colMaterialId.HeaderText = "ID";
            colMaterialId.MinimumWidth = 6;
            colMaterialId.Name = "colMaterialId";
            // 
            // colMaterialType
            // 
            colMaterialType.DataPropertyName = "material_type";
            colMaterialType.HeaderText = "Тип";
            colMaterialType.MinimumWidth = 6;
            colMaterialType.Name = "colMaterialType";
            // 
            // colMaterialName
            // 
            colMaterialName.DataPropertyName = "material_name";
            colMaterialName.HeaderText = "Материал";
            colMaterialName.MinimumWidth = 6;
            colMaterialName.Name = "colMaterialName";
            // 
            // colSupplierId
            // 
            colSupplierId.DataPropertyName = "supplier_id";
            colSupplierId.HeaderText = "Поставщик";
            colSupplierId.MinimumWidth = 6;
            colSupplierId.Name = "colSupplierId";
            // 
            // colQtyPerPack
            // 
            colQtyPerPack.DataPropertyName = "quantity_per_package";
            colQtyPerPack.HeaderText = "Кол-во в упаковке";
            colQtyPerPack.MinimumWidth = 6;
            colQtyPerPack.Name = "colQtyPerPack";
            // 
            // colUnit
            // 
            colUnit.DataPropertyName = "unit_of_measure";
            colUnit.HeaderText = "Ед. изм.";
            colUnit.MinimumWidth = 6;
            colUnit.Name = "colUnit";
            // 
            // colUnitCost
            // 
            colUnitCost.DataPropertyName = "unit_cost";
            colUnitCost.HeaderText = "Цена за единицу";
            colUnitCost.MinimumWidth = 6;
            colUnitCost.Name = "colUnitCost";
            // 
            // colCurrentQty
            // 
            colCurrentQty.DataPropertyName = "current_quantity";
            colCurrentQty.HeaderText = "На складе";
            colCurrentQty.MinimumWidth = 6;
            colCurrentQty.Name = "colCurrentQty";
            // 
            // colMinQty
            // 
            colMinQty.DataPropertyName = "min_quantity";
            colMinQty.HeaderText = "Мин. количество";
            colMinQty.MinimumWidth = 6;
            colMinQty.Name = "colMinQty";
            // 
            // colPurchaseQty
            // 
            colPurchaseQty.DataPropertyName = "purchase_quantity";
            colPurchaseQty.HeaderText = "К закупке";
            colPurchaseQty.MinimumWidth = 6;
            colPurchaseQty.Name = "colPurchaseQty";
            // 
            // colPurchaseCost
            // 
            colPurchaseCost.DataPropertyName = "purchase_cost";
            colPurchaseCost.HeaderText = "Стоимость закупки";
            colPurchaseCost.MinimumWidth = 6;
            colPurchaseCost.Name = "colPurchaseCost";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Comic Sans MS", 14F, FontStyle.Bold);
            labelTitle.Location = new Point(96, 18);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(314, 35);
            labelTitle.TabIndex = 1;
            labelTitle.Text = "Мозаика: управление БД";
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Image = (Image)resources.GetObject("pictureBoxLogo.Image");
            pictureBoxLogo.Location = new Point(12, 12);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(72, 48);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 2;
            pictureBoxLogo.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1225, 584);
            Controls.Add(labelTitle);
            Controls.Add(pictureBoxLogo);
            Controls.Add(tabControlMain);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mosaika Company";
            tabControlMain.ResumeLayout(false);
            tabPageOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOrders).EndInit();
            tabPageEmployees.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).EndInit();
            tabPagePartners.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewPartners).EndInit();
            tabPageMaterials.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewMaterials).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private DataGridViewTextBoxColumn colOrderId;
        private DataGridViewTextBoxColumn colOrderPartnerId;
        private DataGridViewTextBoxColumn colManagerId;
        private DataGridViewTextBoxColumn colOrderDate;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colTotalAmount;
        private DataGridViewTextBoxColumn colDiscount;
        private DataGridViewTextBoxColumn colFinalAmount;
        private DataGridViewCheckBoxColumn colPrepayment;
        private DataGridViewTextBoxColumn colEmployeeId;
        private DataGridViewTextBoxColumn colEmployeeName;
        private DataGridViewTextBoxColumn colBirthDate;
        private DataGridViewTextBoxColumn colPassport;
        private DataGridViewTextBoxColumn colBank;
        private DataGridViewTextBoxColumn colFamily;
        private DataGridViewTextBoxColumn colHealth;
        private DataGridViewTextBoxColumn colHire;
        private DataGridViewTextBoxColumn colPartnerIdGrid;
        private DataGridViewTextBoxColumn colPartnerType;
        private DataGridViewTextBoxColumn colPartnerName;
        private DataGridViewTextBoxColumn colLegalAddress;
        private DataGridViewTextBoxColumn colInn;
        private DataGridViewTextBoxColumn colDirector;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colRating;
        private DataGridViewTextBoxColumn colTotalSales;
        private DataGridViewTextBoxColumn colMaterialId;
        private DataGridViewTextBoxColumn colMaterialType;
        private DataGridViewTextBoxColumn colMaterialName;
        private DataGridViewTextBoxColumn colSupplierId;
        private DataGridViewTextBoxColumn colQtyPerPack;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colUnitCost;
        private DataGridViewTextBoxColumn colCurrentQty;
        private DataGridViewTextBoxColumn colMinQty;
        private DataGridViewTextBoxColumn colPurchaseQty;
        private DataGridViewTextBoxColumn colPurchaseCost;
    }
}
