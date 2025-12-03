using System;
using System.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MosaikaCompany.Tests
{
    [TestClass]
    public class Module4DataProcessorTests
    {
        private DataTable CreateMaterialsTable()
        {
            var table = new DataTable();
            table.Columns.Add("current_quantity", typeof(int));
            table.Columns.Add("min_quantity", typeof(int));
            table.Columns.Add("quantity_per_package", typeof(int));
            table.Columns.Add("unit_cost", typeof(decimal));
            return table;
        }

        [TestMethod]
        public void CalculateMaterialPurchasePlan_P1_DeficitLessThanPackage()
        {
            // Arrange (P1 из positive.csv)
            var table = CreateMaterialsTable();
            table.Rows.Add(80, 100, 25, 150m);

            // Act
            var result = Module4DataProcessor.CalculateMaterialPurchasePlan(table);

            // Assert
            var row = result.Rows[0];
            Assert.AreEqual(25, row["purchase_quantity"]);
            Assert.AreEqual(3750m, row["purchase_cost"]);
        }

        [TestMethod]
        public void CalculateMaterialPurchasePlan_P2_DeficitGreaterThanPackage()
        {
            // Arrange (P2)
            var table = CreateMaterialsTable();
            table.Rows.Add(10, 60, 20, 170m); // дефицит 50 => 3 упаковки * 20 = 60

            // Act
            var result = Module4DataProcessor.CalculateMaterialPurchasePlan(table);

            // Assert
            var row = result.Rows[0];
            Assert.AreEqual(60, row["purchase_quantity"]);
            Assert.AreEqual(10200m, row["purchase_cost"]);
        }

        [TestMethod]
        public void CalculateMaterialPurchasePlan_P3_NoDeficit()
        {
            // Arrange (P3)
            var table = CreateMaterialsTable();
            table.Rows.Add(120, 100, 10, 200m); // дефицит <= 0

            // Act
            var result = Module4DataProcessor.CalculateMaterialPurchasePlan(table);

            // Assert
            var row = result.Rows[0];
            Assert.AreEqual(0, row["purchase_quantity"]);
            Assert.AreEqual(0m, row["purchase_cost"]);
        }

        [TestMethod]
        public void CalculateMaterialPurchasePlan_P4_ZeroStock()
        {
            // Arrange (P4)
            var table = CreateMaterialsTable();
            table.Rows.Add(0, 45, 10, 99.9m);

            // Act
            var result = Module4DataProcessor.CalculateMaterialPurchasePlan(table);

            // Assert
            var row = result.Rows[0];
            Assert.AreEqual(50, row["purchase_quantity"]);
            Assert.AreEqual(4995m, row["purchase_cost"]);
        }

        [TestMethod]
        [ExpectedException(typeof(FormatException))]
        public void CalculateMaterialPurchasePlan_N1_NegativeCurrentQuantity()
        {
            // Arrange (N1)
            var table = CreateMaterialsTable();
            table.Rows.Add(-10, 50, 10, 150m);

            // Act
            Module4DataProcessor.CalculateMaterialPurchasePlan(table);
        }

        [TestMethod]
        [ExpectedException(typeof(OverflowException))]
        public void CalculateMaterialPurchasePlan_N2_NegativeMinQuantity()
        {
            // Arrange (N2)
            var table = CreateMaterialsTable();
            table.Rows.Add(20, -5, 10, 200m);

            // Act
            Module4DataProcessor.CalculateMaterialPurchasePlan(table);
        }

        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void CalculateMaterialPurchasePlan_N3_ZeroPackageSize()
        {
            // Arrange (N3)
            var table = CreateMaterialsTable();
            table.Rows.Add(10, 50, 0, 100m);

            // Act
            Module4DataProcessor.CalculateMaterialPurchasePlan(table);
        }

        [TestMethod]
        public void CalculateMaterialPurchasePlan_N4_NegativeUnitCost_ClampedToZero()
        {
            // Arrange (N4)
            var table = CreateMaterialsTable();
            table.Rows.Add(10, 40, 10, -50m);

            // Act
            var result = Module4DataProcessor.CalculateMaterialPurchasePlan(table);

            // Assert
            var row = result.Rows[0];
            Assert.IsTrue((decimal)row["purchase_cost"] >= 0m);
        }
    }
}