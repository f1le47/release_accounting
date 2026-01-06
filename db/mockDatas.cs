using System;
using System.Collections.Generic;
using Release_accounting.models;

namespace Release_accounting.db
{
    public static class MockDatas
    {
        public static List<Product> GetProducts()
        {
            return new List<Product>
            {
                new Product
                {
                    Name = "Шестерня А",
                    Product_code = 101,
                    Workshop = 1,
                    ProducedAt = new DateTime(2025, 12, 23),
                    Quantity = 150,
                    Cost_price = 500.00m,
                    Cost = 1000.00m,
                },
                new Product
                {
                    Name = "Гайка А",
                    Product_code = 102,
                    Workshop = 2,
                    ProducedAt = new DateTime(2025, 12, 24),
                    Quantity = 132,
                    Cost_price = 250.00m,
                    Cost = 500.00m,
                },
                new Product
                {
                    Name = "Шестерня Б",
                    Product_code = 103,
                    Workshop = 3,
                    ProducedAt = new DateTime(2025, 12, 23),
                    Quantity = 92,
                    Cost_price = 750.00m,
                    Cost = 1500.00m,
                },
            };
        }
    }
}
