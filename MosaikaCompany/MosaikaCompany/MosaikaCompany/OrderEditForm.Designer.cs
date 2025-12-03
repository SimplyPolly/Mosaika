namespace MosaikaCompany
{
    partial class OrderEditForm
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
            this.labelPartner = new System.Windows.Forms.Label();
            this.comboBoxPartner = new System.Windows.Forms.ComboBox();
            this.labelManager = new System.Windows.Forms.Label();
            this.comboBoxManager = new System.Windows.Forms.ComboBox();
            this.labelOrderDate = new System.Windows.Forms.Label();
            this.dateTimePickerOrderDate = new System.Windows.Forms.DateTimePicker();
            this.labelStatus = new System.Windows.Forms.Label();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.labelTotalAmount = new System.Windows.Forms.Label();
            this.numericTotalAmount = new System.Windows.Forms.NumericUpDown();
            this.labelDiscount = new System.Windows.Forms.Label();
            this.numericDiscount = new System.Windows.Forms.NumericUpDown();
            this.labelFinalAmount = new System.Windows.Forms.Label();
            this.numericFinalAmount = new System.Windows.Forms.NumericUpDown();
            this.checkBoxPrepayment = new System.Windows.Forms.CheckBox();
            this.buttonOk = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericTotalAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericFinalAmount)).BeginInit();
            this.SuspendLayout();
            // 
            // labelPartner
            // 
            this.labelPartner.AutoSize = true;
            this.labelPartner.Location = new System.Drawing.Point(12, 15);
            this.labelPartner.Name = "labelPartner";
            this.labelPartner.Size = new System.Drawing.Size(60, 18);
            this.labelPartner.TabIndex = 0;
            this.labelPartner.Text = "Партнёр:";
            // 
            // comboBoxPartner
            // 
            this.comboBoxPartner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPartner.FormattingEnabled = true;
            this.comboBoxPartner.Location = new System.Drawing.Point(140, 12);
            this.comboBoxPartner.Name = "comboBoxPartner";
            this.comboBoxPartner.Size = new System.Drawing.Size(240, 26);
            this.comboBoxPartner.TabIndex = 1;
            // 
            // labelManager
            // 
            this.labelManager.AutoSize = true;
            this.labelManager.Location = new System.Drawing.Point(12, 50);
            this.labelManager.Name = "labelManager";
            this.labelManager.Size = new System.Drawing.Size(70, 18);
            this.labelManager.TabIndex = 2;
            this.labelManager.Text = "Менеджер:";
            // 
            // comboBoxManager
            // 
            this.comboBoxManager.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxManager.FormattingEnabled = true;
            this.comboBoxManager.Location = new System.Drawing.Point(140, 47);
            this.comboBoxManager.Name = "comboBoxManager";
            this.comboBoxManager.Size = new System.Drawing.Size(240, 26);
            this.comboBoxManager.TabIndex = 3;
            // 
            // labelOrderDate
            // 
            this.labelOrderDate.AutoSize = true;
            this.labelOrderDate.Location = new System.Drawing.Point(12, 85);
            this.labelOrderDate.Name = "labelOrderDate";
            this.labelOrderDate.Size = new System.Drawing.Size(80, 18);
            this.labelOrderDate.TabIndex = 4;
            this.labelOrderDate.Text = "Дата заявки:";
            // 
            // dateTimePickerOrderDate
            // 
            this.dateTimePickerOrderDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerOrderDate.Location = new System.Drawing.Point(140, 82);
            this.dateTimePickerOrderDate.Name = "dateTimePickerOrderDate";
            this.dateTimePickerOrderDate.Size = new System.Drawing.Size(150, 24);
            this.dateTimePickerOrderDate.TabIndex = 5;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(12, 120);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(50, 18);
            this.labelStatus.TabIndex = 6;
            this.labelStatus.Text = "Статус:";
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Location = new System.Drawing.Point(140, 117);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(240, 26);
            this.comboBoxStatus.TabIndex = 7;
            // 
            // labelTotalAmount
            // 
            this.labelTotalAmount.AutoSize = true;
            this.labelTotalAmount.Location = new System.Drawing.Point(12, 155);
            this.labelTotalAmount.Name = "labelTotalAmount";
            this.labelTotalAmount.Size = new System.Drawing.Size(50, 18);
            this.labelTotalAmount.TabIndex = 8;
            this.labelTotalAmount.Text = "Сумма:";
            // 
            // numericTotalAmount
            // 
            this.numericTotalAmount.DecimalPlaces = 2;
            this.numericTotalAmount.Location = new System.Drawing.Point(140, 152);
            this.numericTotalAmount.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numericTotalAmount.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numericTotalAmount.Name = "numericTotalAmount";
            this.numericTotalAmount.Size = new System.Drawing.Size(150, 24);
            this.numericTotalAmount.TabIndex = 9;
            // 
            // labelDiscount
            // 
            this.labelDiscount.AutoSize = true;
            this.labelDiscount.Location = new System.Drawing.Point(12, 190);
            this.labelDiscount.Name = "labelDiscount";
            this.labelDiscount.Size = new System.Drawing.Size(60, 18);
            this.labelDiscount.TabIndex = 10;
            this.labelDiscount.Text = "Скидка %:";
            // 
            // numericDiscount
            // 
            this.numericDiscount.DecimalPlaces = 2;
            this.numericDiscount.Location = new System.Drawing.Point(140, 187);
            this.numericDiscount.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numericDiscount.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numericDiscount.Name = "numericDiscount";
            this.numericDiscount.Size = new System.Drawing.Size(100, 24);
            this.numericDiscount.TabIndex = 11;
            // 
            // labelFinalAmount
            // 
            this.labelFinalAmount.AutoSize = true;
            this.labelFinalAmount.Location = new System.Drawing.Point(12, 225);
            this.labelFinalAmount.Name = "labelFinalAmount";
            this.labelFinalAmount.Size = new System.Drawing.Size(100, 18);
            this.labelFinalAmount.TabIndex = 12;
            this.labelFinalAmount.Text = "Итоговая сумма:";
            // 
            // numericFinalAmount
            // 
            this.numericFinalAmount.DecimalPlaces = 2;
            this.numericFinalAmount.Location = new System.Drawing.Point(140, 222);
            this.numericFinalAmount.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numericFinalAmount.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numericFinalAmount.Name = "numericFinalAmount";
            this.numericFinalAmount.Size = new System.Drawing.Size(150, 24);
            this.numericFinalAmount.TabIndex = 13;
            // 
            // checkBoxPrepayment
            // 
            this.checkBoxPrepayment.AutoSize = true;
            this.checkBoxPrepayment.Location = new System.Drawing.Point(12, 260);
            this.checkBoxPrepayment.Name = "checkBoxPrepayment";
            this.checkBoxPrepayment.Size = new System.Drawing.Size(115, 22);
            this.checkBoxPrepayment.TabIndex = 14;
            this.checkBoxPrepayment.Text = "Предоплата получена";
            this.checkBoxPrepayment.UseVisualStyleBackColor = true;
            // 
            // buttonOk
            // 
            this.buttonOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonOk.Location = new System.Drawing.Point(224, 290);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new System.Drawing.Size(75, 30);
            this.buttonOk.TabIndex = 15;
            this.buttonOk.Text = "OK";
            this.buttonOk.UseVisualStyleBackColor = false;
            // 
            // buttonCancel
            // 
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(305, 290);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 30);
            this.buttonCancel.TabIndex = 16;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = false;
            // 
            // OrderEditForm
            // 
            this.AcceptButton = this.buttonOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(392, 332);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOk);
            this.Controls.Add(this.checkBoxPrepayment);
            this.Controls.Add(this.numericFinalAmount);
            this.Controls.Add(this.labelFinalAmount);
            this.Controls.Add(this.numericDiscount);
            this.Controls.Add(this.labelDiscount);
            this.Controls.Add(this.numericTotalAmount);
            this.Controls.Add(this.labelTotalAmount);
            this.Controls.Add(this.comboBoxStatus);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.dateTimePickerOrderDate);
            this.Controls.Add(this.labelOrderDate);
            this.Controls.Add(this.comboBoxManager);
            this.Controls.Add(this.labelManager);
            this.Controls.Add(this.comboBoxPartner);
            this.Controls.Add(this.labelPartner);
            this.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OrderEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Заявка";
            ((System.ComponentModel.ISupportInitialize)(this.numericTotalAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericFinalAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelPartner;
        private System.Windows.Forms.ComboBox comboBoxPartner;
        private System.Windows.Forms.Label labelManager;
        private System.Windows.Forms.ComboBox comboBoxManager;
        private System.Windows.Forms.Label labelOrderDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerOrderDate;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.Label labelTotalAmount;
        private System.Windows.Forms.NumericUpDown numericTotalAmount;
        private System.Windows.Forms.Label labelDiscount;
        private System.Windows.Forms.NumericUpDown numericDiscount;
        private System.Windows.Forms.Label labelFinalAmount;
        private System.Windows.Forms.NumericUpDown numericFinalAmount;
        private System.Windows.Forms.CheckBox checkBoxPrepayment;
        private System.Windows.Forms.Button buttonOk;
        private System.Windows.Forms.Button buttonCancel;
    }
}

