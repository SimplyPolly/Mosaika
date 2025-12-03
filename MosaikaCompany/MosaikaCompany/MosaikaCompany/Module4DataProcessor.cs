using System;
using System.Data;
using System.Data.SqlClient;

namespace MosaikaCompany
{
    public static class Module4DataProcessor
    {
        /// <summary>
        /// Строка подключения к базе данных MosaikaCompany на локальном SQL Server.
        /// </summary>
        private const string ConnectionString =
            "Data Source=LAPTOP-NCCP0RJ6\\SQLEXPRESS;" +
            "Initial Catalog=MosaikaCompany;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        /// <summary>
        /// Загружает данные из базы данных по указанному SQL‑запросу в DataTable.
        /// </summary>
        public static DataTable LoadFromDatabase(string sql)
        {
            var table = new DataTable();

            using var connection = new SqlConnection(ConnectionString);
            using var command = new SqlCommand(sql, connection);
            using var adapter = new SqlDataAdapter(command);

            connection.Open();
            adapter.Fill(table);

            return table;
        }

        /// <summary>
        /// Выполняет SQL‑команду без возврата результата (INSERT/UPDATE/DELETE).
        /// </summary>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using var connection = new SqlConnection(ConnectionString);
            using var command = new SqlCommand(sql, connection);
            if (parameters is { Length: > 0 })
            {
                command.Parameters.AddRange(parameters);
            }

            connection.Open();
            return command.ExecuteNonQuery();
        }

        /// <summary>
        /// Расчёт плана закупки материалов и стоимости закупки по алгоритму модуля учёта материалов (блок‑схема).
        /// Для каждой строки определяется дефицит, минимальный объём закупки с учётом упаковки
        /// и итоговая стоимость закупки, округлённая до 2 знаков. Отрицательная стоимость
        /// принудительно устанавливается в ноль.
        public static DataTable CalculateMaterialPurchasePlan(DataTable materialsTable)
        {
            if (!materialsTable.Columns.Contains("purchase_quantity"))
            {
                materialsTable.Columns.Add("purchase_quantity", typeof(int));
            }

            if (!materialsTable.Columns.Contains("purchase_cost"))
            {
                materialsTable.Columns.Add("purchase_cost", typeof(decimal));
            }

            foreach (DataRow row in materialsTable.Rows)
            {
                int currentQuantity = Convert.ToInt32(row["current_quantity"]);
                int minQuantity = Convert.ToInt32(row["min_quantity"]);
                int quantityPerPackage = Convert.ToInt32(row["quantity_per_package"]);
                decimal unitCost = Convert.ToDecimal(row["unit_cost"]);

                int deficit = minQuantity - currentQuantity;
                if (deficit <= 0)
                {
                    row["purchase_quantity"] = 0;
                    row["purchase_cost"] = 0m;
                    continue;
                }

                int packagesCount = (int)Math.Ceiling((double)deficit / quantityPerPackage);
                int minPurchaseVolume = packagesCount * quantityPerPackage;

                decimal purchaseCost = Math.Round(minPurchaseVolume * unitCost, 2);
                if (purchaseCost < 0)
                {
                    purchaseCost = 0;
                }

                row["purchase_quantity"] = minPurchaseVolume;
                row["purchase_cost"] = purchaseCost;
            }

            return materialsTable;
        }

        public static void InsertMaterial(string materialType, string materialName, int supplierId,
            int quantityPerPackage, string unitOfMeasure, decimal unitCost, int currentQuantity, int minQuantity)
        {
            const string sql = @"
                                INSERT INTO Materials
                                    (material_type, material_name, supplier_id, quantity_per_package,
                                     unit_of_measure, unit_cost, current_quantity, min_quantity)
                                VALUES
                                    (@material_type, @material_name, @supplier_id, @quantity_per_package,
                                     @unit_of_measure, @unit_cost, @current_quantity, @min_quantity);";

            ExecuteNonQuery(sql,
                new SqlParameter("@material_type", materialType),
                new SqlParameter("@material_name", materialName),
                new SqlParameter("@supplier_id", supplierId),
                new SqlParameter("@quantity_per_package", quantityPerPackage),
                new SqlParameter("@unit_of_measure", unitOfMeasure),
                new SqlParameter("@unit_cost", unitCost),
                new SqlParameter("@current_quantity", currentQuantity),
                new SqlParameter("@min_quantity", minQuantity));
        }

        public static void UpdateMaterial(int materialId, string materialType, string materialName, int supplierId,
            int quantityPerPackage, string unitOfMeasure, decimal unitCost, int currentQuantity, int minQuantity)
        {
            const string sql = @"
                                UPDATE Materials
                                SET material_type = @material_type,
                                    material_name = @material_name,
                                    supplier_id = @supplier_id,
                                    quantity_per_package = @quantity_per_package,
                                    unit_of_measure = @unit_of_measure,
                                    unit_cost = @unit_cost,
                                    current_quantity = @current_quantity,
                                    min_quantity = @min_quantity
                                WHERE material_id = @material_id;";

            ExecuteNonQuery(sql,
                new SqlParameter("@material_id", materialId),
                new SqlParameter("@material_type", materialType),
                new SqlParameter("@material_name", materialName),
                new SqlParameter("@supplier_id", supplierId),
                new SqlParameter("@quantity_per_package", quantityPerPackage),
                new SqlParameter("@unit_of_measure", unitOfMeasure),
                new SqlParameter("@unit_cost", unitCost),
                new SqlParameter("@current_quantity", currentQuantity),
                new SqlParameter("@min_quantity", minQuantity));
        }

        public static void DeleteMaterial(int materialId)
        {
            const string sql = "DELETE FROM Materials WHERE material_id = @material_id;";
            ExecuteNonQuery(sql, new SqlParameter("@material_id", materialId));
        }

        public static void InsertEmployee(string fullName, DateTime birthDate, string passportData,
            string bankDetails, string familyStatus, string healthStatus, DateTime hireDate)
        {
            const string sql = @"
                                INSERT INTO Employees
                                    (full_name, birth_date, passport_data, bank_details, family_status, health_status, hire_date)
                                VALUES
                                    (@full_name, @birth_date, @passport_data, @bank_details, @family_status, @health_status, @hire_date);";

            ExecuteNonQuery(sql,
                new SqlParameter("@full_name", fullName),
                new SqlParameter("@birth_date", birthDate),
                new SqlParameter("@passport_data", passportData),
                new SqlParameter("@bank_details", bankDetails ?? (object)DBNull.Value),
                new SqlParameter("@family_status", familyStatus ?? (object)DBNull.Value),
                new SqlParameter("@health_status", healthStatus ?? (object)DBNull.Value),
                new SqlParameter("@hire_date", hireDate));
        }

        public static void UpdateEmployee(int employeeId, string fullName, DateTime birthDate, string passportData,
            string bankDetails, string familyStatus, string healthStatus, DateTime hireDate)
        {
            const string sql = @"
                                UPDATE Employees
                                SET full_name = @full_name,
                                    birth_date = @birth_date,
                                    passport_data = @passport_data,
                                    bank_details = @bank_details,
                                    family_status = @family_status,
                                    health_status = @health_status,
                                    hire_date = @hire_date
                                WHERE employee_id = @employee_id;";

            ExecuteNonQuery(sql,
                new SqlParameter("@employee_id", employeeId),
                new SqlParameter("@full_name", fullName),
                new SqlParameter("@birth_date", birthDate),
                new SqlParameter("@passport_data", passportData),
                new SqlParameter("@bank_details", bankDetails ?? (object)DBNull.Value),
                new SqlParameter("@family_status", familyStatus ?? (object)DBNull.Value),
                new SqlParameter("@health_status", healthStatus ?? (object)DBNull.Value),
                new SqlParameter("@hire_date", hireDate));
        }

        public static void DeleteEmployee(int employeeId)
        {
            const string sql = "DELETE FROM Employees WHERE employee_id = @employee_id;";
            ExecuteNonQuery(sql, new SqlParameter("@employee_id", employeeId));
        }

        public static void InsertPartner(string partnerType, string companyName, string legalAddress, string inn,
            string directorName, string phone, string email, int? rating, decimal? totalSalesVolume)
        {
            const string sql = @"
                                INSERT INTO Partners
                                    (partner_type, company_name, legal_address, inn, director_name, phone, email, rating, total_sales_volume)
                                VALUES
                                    (@partner_type, @company_name, @legal_address, @inn, @director_name, @phone, @email, @rating, @total_sales_volume);";

            ExecuteNonQuery(sql,
                new SqlParameter("@partner_type", partnerType),
                new SqlParameter("@company_name", companyName),
                new SqlParameter("@legal_address", legalAddress),
                new SqlParameter("@inn", inn),
                new SqlParameter("@director_name", directorName),
                new SqlParameter("@phone", phone ?? (object)DBNull.Value),
                new SqlParameter("@email", email ?? (object)DBNull.Value),
                new SqlParameter("@rating", rating ?? (object)DBNull.Value),
                new SqlParameter("@total_sales_volume", totalSalesVolume ?? (object)DBNull.Value));
        }

        public static void UpdatePartner(int partnerId, string partnerType, string companyName, string legalAddress, string inn,
            string directorName, string phone, string email, int? rating, decimal? totalSalesVolume)
        {
            const string sql = @"
                                UPDATE Partners
                                SET partner_type = @partner_type,
                                    company_name = @company_name,
                                    legal_address = @legal_address,
                                    inn = @inn,
                                    director_name = @director_name,
                                    phone = @phone,
                                    email = @email,
                                    rating = @rating,
                                    total_sales_volume = @total_sales_volume
                                WHERE partner_id = @partner_id;";

            ExecuteNonQuery(sql,
                new SqlParameter("@partner_id", partnerId),
                new SqlParameter("@partner_type", partnerType),
                new SqlParameter("@company_name", companyName),
                new SqlParameter("@legal_address", legalAddress),
                new SqlParameter("@inn", inn),
                new SqlParameter("@director_name", directorName),
                new SqlParameter("@phone", phone ?? (object)DBNull.Value),
                new SqlParameter("@email", email ?? (object)DBNull.Value),
                new SqlParameter("@rating", rating ?? (object)DBNull.Value),
                new SqlParameter("@total_sales_volume", totalSalesVolume ?? (object)DBNull.Value));
        }

        public static void DeletePartner(int partnerId)
        {
            const string sql = "DELETE FROM Partners WHERE partner_id = @partner_id;";
            ExecuteNonQuery(sql, new SqlParameter("@partner_id", partnerId));
        }

        public static void InsertOrder(int partnerId, int managerId, DateTime orderDate, string status,
            decimal? totalAmount, decimal? discountPercent, decimal? finalAmount, bool prepaymentReceived)
        {
            const string sql = @"
                                INSERT INTO Orders
                                    (partner_id, manager_id, order_date, status, total_amount, discount_percent, final_amount, prepayment_received)
                                VALUES
                                    (@partner_id, @manager_id, @order_date, @status, @total_amount, @discount_percent, @final_amount, @prepayment_received);";

            ExecuteNonQuery(sql,
                new SqlParameter("@partner_id", partnerId),
                new SqlParameter("@manager_id", managerId),
                new SqlParameter("@order_date", orderDate),
                new SqlParameter("@status", status ?? (object)DBNull.Value),
                new SqlParameter("@total_amount", totalAmount ?? (object)DBNull.Value),
                new SqlParameter("@discount_percent", discountPercent ?? (object)DBNull.Value),
                new SqlParameter("@final_amount", finalAmount ?? (object)DBNull.Value),
                new SqlParameter("@prepayment_received", prepaymentReceived));
        }

        public static void UpdateOrder(int orderId, int partnerId, int managerId, DateTime orderDate, string status,
            decimal? totalAmount, decimal? discountPercent, decimal? finalAmount, bool prepaymentReceived)
        {
            const string sql = @"
                                UPDATE Orders
                                SET partner_id = @partner_id,
                                    manager_id = @manager_id,
                                    order_date = @order_date,
                                    status = @status,
                                    total_amount = @total_amount,
                                    discount_percent = @discount_percent,
                                    final_amount = @final_amount,
                                    prepayment_received = @prepayment_received
                                WHERE order_id = @order_id;";

            ExecuteNonQuery(sql,
                new SqlParameter("@order_id", orderId),
                new SqlParameter("@partner_id", partnerId),
                new SqlParameter("@manager_id", managerId),
                new SqlParameter("@order_date", orderDate),
                new SqlParameter("@status", status ?? (object)DBNull.Value),
                new SqlParameter("@total_amount", totalAmount ?? (object)DBNull.Value),
                new SqlParameter("@discount_percent", discountPercent ?? (object)DBNull.Value),
                new SqlParameter("@final_amount", finalAmount ?? (object)DBNull.Value),
                new SqlParameter("@prepayment_received", prepaymentReceived));
        }

        public static void DeleteOrder(int orderId)
        {
            const string sql = "DELETE FROM Orders WHERE order_id = @order_id;";
            ExecuteNonQuery(sql, new SqlParameter("@order_id", orderId));
        }
    }
}


