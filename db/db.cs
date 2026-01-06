using System;
using System.Collections.Generic;
using Npgsql;
using Release_accounting.models;
using Release_accounting.store;

namespace Release_accounting.db
{
    public static class Db
    {
        // Настройки подключения к серверу PostgreSQL
        private static string AdminConnectionString = "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=postgres";
        private static string DatabaseName = "factory_production";

        // Подключение к рабочей базе
        private static string AppConnectionString => $"Host=localhost;Port=5432;Username=postgres;Password=postgres;Database={DatabaseName}";

        public static void PreparingDB(ProductsStore store)
        {
            Db.InitializeDatabase(); // Проверяем и создаём базу при первом запуске
            Db.EnsureTables(); // Создаём таблицы, если их нет
            Db.SeedDataFromMock(); // Заполняем таблицы mock-данными, если они пустые

            // Получаем и записываем все продукты
            List<Product> products = Db.GetAllProducts();
            store.Products = products;
        }

        public static void InitializeDatabase()
        {
            try
            {
                // Подключаемся к системной БД postgres
                using (var conn = new NpgsqlConnection(AdminConnectionString))
                {
                    conn.Open();

                    // Проверяем, существует ли база
                    string checkDbQuery = "SELECT 1 FROM pg_database WHERE datname = @dbName";
                    using (var checkCmd = new NpgsqlCommand(checkDbQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("dbName", DatabaseName);
                        var exists = checkCmd.ExecuteScalar();

                        if (exists == null)
                        {
                            // Если базы нет — создаём её
                            string createDbQuery = $"CREATE DATABASE \"{DatabaseName}\"";
                            using (var createCmd = new NpgsqlCommand(createDbQuery, conn))
                            {
                                createCmd.ExecuteNonQuery();
                                Console.WriteLine($"База {DatabaseName} успешно создана.");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"База {DatabaseName} уже существует.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при проверке/создании базы данных: " + ex.Message);
                throw;
            }
        }

        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(AppConnectionString);
            conn.Open();
            return conn;
        }

        public static void EnsureTables()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    string createProductsTable = @"
                    CREATE TABLE IF NOT EXISTS products (
                        id SERIAL PRIMARY KEY,
                        name TEXT NOT NULL,
                        product_code INT NOT NULL,
                        workshop INT NOT NULL,
                        produced_at TIMESTAMP NOT NULL,
                        quantity INT NOT NULL,
                        cost_price NUMERIC(12,2) NOT NULL,
                        cost NUMERIC(12,2) NOT NULL
                    );";

                    using (var cmd = new NpgsqlCommand(createProductsTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                        Console.WriteLine("Таблица products проверена/создана.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при создании таблиц: " + ex.Message);
                throw;
            }
        }

        public static void SeedDataFromMock()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    // Проверяем, есть ли уже записи
                    string checkQuery = "SELECT COUNT(*) FROM products";
                    using (var checkCmd = new NpgsqlCommand(checkQuery, conn))
                    {
                        long count = (long)checkCmd.ExecuteScalar();
                        if (count > 0)
                            return; // Данные уже есть
                    }

                    // Вставляем данные из MockDatas
                    foreach (var product in MockDatas.GetProducts())
                    {
                        string insertQuery = @"
                    INSERT INTO products 
                    (name, product_code, workshop, produced_at, quantity, cost_price, cost)
                    VALUES (@name, @product_code, @workshop, @produced_at, @quantity, @cost_price, @cost)";

                        using (var cmd = new NpgsqlCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("name", product.Name);
                            cmd.Parameters.AddWithValue("product_code", product.Product_code);
                            cmd.Parameters.AddWithValue("workshop", product.Workshop);
                            cmd.Parameters.AddWithValue("produced_at", product.ProducedAt);
                            cmd.Parameters.AddWithValue("quantity", product.Quantity);
                            cmd.Parameters.AddWithValue("cost_price", product.Cost_price);
                            cmd.Parameters.AddWithValue("cost", product.Cost);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    Console.WriteLine("Моковые данные успешно добавлены.");
                }
            }
            catch (Exception ex) {
                Console.WriteLine("Ошибка при добавлении моковых данных: " + ex.Message);
                throw;
            }

        }

        public static List<Product> GetAllProducts()
        {
            var products = new List<Product>();

            try
            {
                using (var conn = new NpgsqlConnection(AppConnectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT id, name, product_code, workshop, produced_at, quantity, cost_price, cost
                        FROM products
                        ORDER BY id"; // сортировка по id

                    using (var cmd = new NpgsqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var product = new Product
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Product_code = reader.GetInt32(2),
                                Workshop = reader.GetInt32(3),
                                ProducedAt = reader.GetDateTime(4),
                                Quantity = reader.GetInt32(5),
                                Cost_price = reader.GetDecimal(6),
                                Cost = reader.GetDecimal(7)
                            };

                            products.Add(product);
                        }
                    }
                }
            }
            catch (Exception ex) {
                Console.WriteLine("Ошибка при получении продуктов из БД: " + ex.Message);
            }

            return products;
        }

        public static Product AddProduct(Product product)
        {
            try
            {
                using (var conn = new NpgsqlConnection(AppConnectionString))
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO products
                        (name, product_code, workshop, produced_at, quantity, cost_price, cost)
                        VALUES
                        (@name, @product_code, @workshop, @produced_at, @quantity, @cost_price, @cost)
                        RETURNING id;";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("name", product.Name);
                        cmd.Parameters.AddWithValue("product_code", product.Product_code);
                        cmd.Parameters.AddWithValue("workshop", product.Workshop);
                        cmd.Parameters.AddWithValue("produced_at", product.ProducedAt);
                        cmd.Parameters.AddWithValue("quantity", product.Quantity);
                        cmd.Parameters.AddWithValue("cost_price", product.Cost_price);
                        cmd.Parameters.AddWithValue("cost", product.Cost);

                        var newId = (int)cmd.ExecuteScalar();

                        product.Id = newId;

                        return product;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка при добавлении продукта в БД: " + ex.Message);
            }
        }

        public static void UpdateProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            try
            {
                using (var conn = new NpgsqlConnection(AppConnectionString))
                {
                    conn.Open();

                    string query = @"
                        UPDATE products
                        SET 
                            name = @name,
                            workshop = @workshop,
                            produced_at = @produced_at,
                            quantity = @quantity,
                            cost_price = @cost_price,
                            cost = @cost,
                            product_code = @product_code
                        WHERE id = @id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("name", product.Name);
                        cmd.Parameters.AddWithValue("workshop", product.Workshop);
                        cmd.Parameters.AddWithValue("produced_at", product.ProducedAt);
                        cmd.Parameters.AddWithValue("quantity", product.Quantity);
                        cmd.Parameters.AddWithValue("cost_price", product.Cost_price);
                        cmd.Parameters.AddWithValue("cost", product.Cost);
                        cmd.Parameters.AddWithValue("product_code", product.Product_code);
                        cmd.Parameters.AddWithValue("id", product.Id);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            throw new Exception("Продукт с таким айди не найден в БД");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка при обновлении продукта: " + ex.Message);
            }
        }

        public static void DeleteProduct(int productId)
        {
            try
            {
                using (var conn = new NpgsqlConnection(AppConnectionString))
                {
                    conn.Open();

                    string query = "DELETE FROM products WHERE id = @id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("id", productId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            throw new Exception("Продукт с айди не найден в БД");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка при удалении продукта: " + ex.Message);
            }
        }

        public static int DeleteProductsBelowAveragePrice()
        {
            try
            {
                using (var conn = new NpgsqlConnection(AppConnectionString))
                {
                    conn.Open();

                    string query = @"
                DELETE FROM products
                WHERE cost < (SELECT AVG(cost) FROM products)";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        return cmd.ExecuteNonQuery(); // сколько строк удалено
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка при удалении продуктов ниже средней цены: " + ex.Message);
            }
        }
    }

}
