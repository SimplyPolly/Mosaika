namespace MosaikaCompany
{
    partial class MaterialEditForm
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
            this.labelName = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelType = new System.Windows.Forms.Label();
            this.textBoxType = new System.Windows.Forms.TextBox();
            this.labelSupplier = new System.Windows.Forms.Label();
            this.numericSupplierId = new System.Windows.Forms.NumericUpDown();
            this.labelQtyPack = new System.Windows.Forms.Label();
            this.numericQuantityPerPackage = new System.Windows.Forms.NumericUpDown();
            this.labelUnit = new System.Windows.Forms.Label();
            this.textBoxUnit = new System.Windows.Forms.TextBox();
            this.labelUnitCost = new System.Windows.Forms.Label();
            this.numericUnitCost = new System.Windows.Forms.NumericUpDown();
            this.labelCurrentQty = new System.Windows.Forms.Label();
            this.numericCurrentQty = new System.Windows.Forms.NumericUpDown();
            this.labelMinQty = new System.Windows.Forms.Label();
            this.numericMinQty = new System.Windows.Forms.NumericUpDown();
            this.buttonOk = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericSupplierId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericQuantityPerPackage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUnitCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericCurrentQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMinQty)).BeginInit();
            this.SuspendLayout();
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(12, 15);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(95, 18);
            this.labelName.TabIndex = 0;
            this.labelName.Text = "Наименование:";
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(140, 12);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(240, 24);
            this.textBoxName.TabIndex = 1;
            // 
            // labelType
            // 
            this.labelType.AutoSize = true;
            this.labelType.Location = new System.Drawing.Point(12, 50);
            this.labelType.Name = "labelType";
            this.labelType.Size = new System.Drawing.Size(90, 18);
            this.labelType.TabIndex = 2;
            this.labelType.Text = "Тип материала:";
            // 
            // textBoxType
            // 
            this.textBoxType.Location = new System.Drawing.Point(140, 47);
            this.textBoxType.Name = "textBoxType";
            this.textBoxType.Size = new System.Drawing.Size(240, 24);
            this.textBoxType.TabIndex = 3;
            // 
            // labelSupplier
            // 
            this.labelSupplier.AutoSize = true;
            this.labelSupplier.Location = new System.Drawing.Point(12, 85);
            this.labelSupplier.Name = "labelSupplier";
            this.labelSupplier.Size = new System.Drawing.Size(95, 18);
            this.labelSupplier.TabIndex = 4;
            this.labelSupplier.Text = "ID поставщика:";
            // 
            // numericSupplierId
            // 
            this.numericSupplierId.Location = new System.Drawing.Point(140, 82);
            this.numericSupplierId.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericSupplierId.Name = "numericSupplierId";
            this.numericSupplierId.Size = new System.Drawing.Size(100, 24);
            this.numericSupplierId.TabIndex = 5;
            this.numericSupplierId.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelQtyPack
            // 
            this.labelQtyPack.AutoSize = true;
            this.labelQtyPack.Location = new System.Drawing.Point(12, 120);
            this.labelQtyPack.Name = "labelQtyPack";
            this.labelQtyPack.Size = new System.Drawing.Size(120, 18);
            this.labelQtyPack.TabIndex = 6;
            this.labelQtyPack.Text = "Кол-во в упаковке:";
            // 
            // numericQuantityPerPackage
            // 
            this.numericQuantityPerPackage.Location = new System.Drawing.Point(140, 117);
            this.numericQuantityPerPackage.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericQuantityPerPackage.Name = "numericQuantityPerPackage";
            this.numericQuantityPerPackage.Size = new System.Drawing.Size(100, 24);
            this.numericQuantityPerPackage.TabIndex = 7;
            this.numericQuantityPerPackage.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelUnit
            // 
            this.labelUnit.AutoSize = true;
            this.labelUnit.Location = new System.Drawing.Point(12, 155);
            this.labelUnit.Name = "labelUnit";
            this.labelUnit.Size = new System.Drawing.Size(95, 18);
            this.labelUnit.TabIndex = 8;
            this.labelUnit.Text = "Ед. измерения:";
            // 
            // textBoxUnit
            // 
            this.textBoxUnit.Location = new System.Drawing.Point(140, 152);
            this.textBoxUnit.Name = "textBoxUnit";
            this.textBoxUnit.Size = new System.Drawing.Size(100, 24);
            this.textBoxUnit.TabIndex = 9;
            this.textBoxUnit.Text = "кг";
            // 
            // labelUnitCost
            // 
            this.labelUnitCost.AutoSize = true;
            this.labelUnitCost.Location = new System.Drawing.Point(12, 190);
            this.labelUnitCost.Name = "labelUnitCost";
            this.labelUnitCost.Size = new System.Drawing.Size(100, 18);
            this.labelUnitCost.TabIndex = 10;
            this.labelUnitCost.Text = "Цена за единицу:";
            // 
            // numericUnitCost
            // 
            this.numericUnitCost.DecimalPlaces = 2;
            this.numericUnitCost.Location = new System.Drawing.Point(140, 187);
            this.numericUnitCost.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericUnitCost.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numericUnitCost.Name = "numericUnitCost";
            this.numericUnitCost.Size = new System.Drawing.Size(100, 24);
            this.numericUnitCost.TabIndex = 11;
            this.numericUnitCost.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelCurrentQty
            // 
            this.labelCurrentQty.AutoSize = true;
            this.labelCurrentQty.Location = new System.Drawing.Point(12, 225);
            this.labelCurrentQty.Name = "labelCurrentQty";
            this.labelCurrentQty.Size = new System.Drawing.Size(140, 18);
            this.labelCurrentQty.TabIndex = 12;
            this.labelCurrentQty.Text = "Количество на складе:";
            // 
            // numericCurrentQty
            // 
            this.numericCurrentQty.Location = new System.Drawing.Point(160, 222);
            this.numericCurrentQty.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericCurrentQty.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numericCurrentQty.Name = "numericCurrentQty";
            this.numericCurrentQty.Size = new System.Drawing.Size(100, 24);
            this.numericCurrentQty.TabIndex = 13;
            // 
            // labelMinQty
            // 
            this.labelMinQty.AutoSize = true;
            this.labelMinQty.Location = new System.Drawing.Point(12, 260);
            this.labelMinQty.Name = "labelMinQty";
            this.labelMinQty.Size = new System.Drawing.Size(115, 18);
            this.labelMinQty.TabIndex = 14;
            this.labelMinQty.Text = "Мин. количество:";
            // 
            // numericMinQty
            // 
            this.numericMinQty.Location = new System.Drawing.Point(160, 257);
            this.numericMinQty.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericMinQty.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numericMinQty.Name = "numericMinQty";
            this.numericMinQty.Size = new System.Drawing.Size(100, 24);
            this.numericMinQty.TabIndex = 15;
            // 
            // buttonOk
            // 
            this.buttonOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonOk.Location = new System.Drawing.Point(224, 295);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new System.Drawing.Size(75, 30);
            this.buttonOk.TabIndex = 16;
            this.buttonOk.Text = "OK";
            this.buttonOk.UseVisualStyleBackColor = false;
            // 
            // buttonCancel
            // 
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(305, 295);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 30);
            this.buttonCancel.TabIndex = 17;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = false;
            // 
            // MaterialEditForm
            // 
            this.AcceptButton = this.buttonOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(392, 337);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOk);
            this.Controls.Add(this.numericMinQty);
            this.Controls.Add(this.labelMinQty);
            this.Controls.Add(this.numericCurrentQty);
            this.Controls.Add(this.labelCurrentQty);
            this.Controls.Add(this.numericUnitCost);
            this.Controls.Add(this.labelUnitCost);
            this.Controls.Add(this.textBoxUnit);
            this.Controls.Add(this.labelUnit);
            this.Controls.Add(this.numericQuantityPerPackage);
            this.Controls.Add(this.labelQtyPack);
            this.Controls.Add(this.numericSupplierId);
            this.Controls.Add(this.labelSupplier);
            this.Controls.Add(this.textBoxType);
            this.Controls.Add(this.labelType);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.labelName);
            this.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MaterialEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Материал";
            ((System.ComponentModel.ISupportInitialize)(this.numericSupplierId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericQuantityPerPackage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUnitCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericCurrentQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMinQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelType;
        private System.Windows.Forms.TextBox textBoxType;
        private System.Windows.Forms.Label labelSupplier;
        private System.Windows.Forms.NumericUpDown numericSupplierId;
        private System.Windows.Forms.Label labelQtyPack;
        private System.Windows.Forms.NumericUpDown numericQuantityPerPackage;
        private System.Windows.Forms.Label labelUnit;
        private System.Windows.Forms.TextBox textBoxUnit;
        private System.Windows.Forms.Label labelUnitCost;
        private System.Windows.Forms.NumericUpDown numericUnitCost;
        private System.Windows.Forms.Label labelCurrentQty;
        private System.Windows.Forms.NumericUpDown numericCurrentQty;
        private System.Windows.Forms.Label labelMinQty;
        private System.Windows.Forms.NumericUpDown numericMinQty;
        private System.Windows.Forms.Button buttonOk;
        private System.Windows.Forms.Button buttonCancel;
    }
}

