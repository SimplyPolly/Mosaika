using System;
using System.Drawing;
using System.Windows.Forms;

namespace MosaikaCompany
{
    public partial class MaterialEditForm : Form
    {
        public string MaterialName => textBoxName.Text.Trim();
        public string MaterialType => textBoxType.Text.Trim();
        public int SupplierId => (int)numericSupplierId.Value;
        public int QuantityPerPackage => (int)numericQuantityPerPackage.Value;
        public string UnitOfMeasure => textBoxUnit.Text.Trim();
        public decimal UnitCost => numericUnitCost.Value;
        public int CurrentQuantity => (int)numericCurrentQty.Value;
        public int MinQuantity => (int)numericMinQty.Value;

        public MaterialEditForm(
            string title,
            string materialName = "",
            string materialType = "",
            int supplierId = 1,
            int quantityPerPackage = 1,
            string unitOfMeasure = "кг",
            decimal unitCost = 1,
            int currentQuantity = 0,
            int minQuantity = 0)
        {
            InitializeComponent();
            Text = title;
            ApplyStyleGuide();

            textBoxName.Text = materialName;
            textBoxType.Text = materialType;
            numericSupplierId.Value = supplierId;
            numericQuantityPerPackage.Value = Math.Max(1, quantityPerPackage);
            textBoxUnit.Text = unitOfMeasure;
            numericUnitCost.Value = unitCost > 0 ? unitCost : 1;
            numericCurrentQty.Value = currentQuantity;
            numericMinQty.Value = minQuantity;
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
