using System;

namespace Release_accounting.models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Product_code { get; set; }
        public int Workshop { get; set; }
        public DateTime ProducedAt { get; set; }
        public int Quantity { get; set; }
        public decimal Cost_price { get; set; }
        public decimal Cost { get; set; }
    }
}
