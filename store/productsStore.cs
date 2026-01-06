using System;
using System.Collections.Generic;
using Release_accounting.models;
using Release_accounting.db;
using System.Linq;
using Npgsql.Internal.TypeHandling;

namespace Release_accounting.store
{
    public class ProductsStore
    {
        private List<Product> _products = new List<Product>();
        private int _choosenWorkshop = 0;
        private bool _costPriceEqualCost = false;
        private string _productName = "";

        public List<int> existsWorkshops = new List<int>();
        public decimal totalProfit = 0;
        public List<Product> filteredProducts = new List<Product>();
        public List<Product> productsNames = new List<Product>();

        // События
        public event Action FilteredProductsChanged;
        public event Action ProductsNamesChanged;

        public List<Product> Products
        {
            get {
                return _products;
            }
            set
            {
                _products = value;
                OnProductsChanged();
            }
        }
        public int ChoosenWorkshop
        {
            get
            {
                return _choosenWorkshop;
            }
            set
            {
                _choosenWorkshop = value;
                FilterProducts();
            }
        }
        public bool CostPriceEqualCost
        {
            get
            {
                return _costPriceEqualCost;
            }
            set
            {
                _costPriceEqualCost = value;
                FilterProducts();
            }
        }
        public string ProductName
        {
            get
            {
                return _productName;
            }
            set
            {
                _productName = value;
                FilterProductsNames();
            }
        }

        // CRUD
        public void AddProduct(Product product) {
            if (product == null)
                return;

            var newProduct = Db.AddProduct(product);
            _products.Add(newProduct);

            OnProductsChanged(); // уведомляем форму
        }
        public void UpdateProduct(Product product)
        {
            if (product == null)
                return;

            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].Id == product.Id)
                {
                    _products[i] = product; // замена объекта в списке
                    break;
                }
            }

            Db.UpdateProduct(product); // Обновляем в БД

            OnProductsChanged(); // уведомляем форму
        }
        public void DeleteProduct(int productId)
        {
            if (productId == null)
                return;

            // Удаляем из списка
            _products.RemoveAll(p => p.Id == productId);

            // Удаляем из БД
            Db.DeleteProduct(productId);

            // Уведомляем форму для обновления DataGridView
            OnProductsChanged();
        }

        // Обработчики событий
        // Внутрение
        private void OnProductsChanged()
        {
            CalculateTotalProfit();
            WriteExistsWorkshops();
            FilterProducts();
            FilterProductsNames();
        }

        // Внешние
        private void onFilteredProductsChanged()
        {
            FilteredProductsChanged?.Invoke();
        }
        private void onProductsNamesChanged()
        {
            ProductsNamesChanged?.Invoke();
        }
        

        private void CalculateTotalProfit()
        {
            if (_products.Count == 0)
            {
                totalProfit = 0;
                return;
            }

            decimal profit = 0;

            for (int i = 0; i < _products.Count; i++)
            {
                profit += (_products[i].Cost - _products[i].Cost_price) * _products[i].Quantity;
            }

            totalProfit = profit;
        }

        public int ProductsMadeEarlierThen(DateTime beforeDate)
        {
            if (_products.Count == 0 || beforeDate == null)
            {
                return 0;
            }

            DateTime limitDate = beforeDate.Date;

            int productsCount = 0;

            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].ProducedAt.Date < limitDate)
                {
                    productsCount += _products[i].Quantity;
                }
            }

            return productsCount;
        }

        private void WriteExistsWorkshops()
        {
            if (_products.Count == 0)
            {
                existsWorkshops = new List<int>();
                return;
            }

            List<int> workshops = new List<int>();

            for (int i = 0; i < _products.Count; i++) {
                if (workshops.IndexOf(_products[i].Workshop) == -1)
                {
                    workshops.Add(_products[i].Workshop);
                }
            }

            existsWorkshops = workshops;
        }

        private void FilterProducts()
        {
            bool needFilterByWorkshop = _choosenWorkshop > 0;
            bool needFilterByCostEqual = _costPriceEqualCost;

            List<Product> products = _products
                .Where(product =>
                    {
                        bool isValid = true;

                        if (isValid && needFilterByWorkshop)
                        {
                            isValid = product.Workshop == _choosenWorkshop;
                        }
                        if (isValid && needFilterByCostEqual)
                        {
                            isValid = product.Cost / 2 == product.Cost_price;
                        }

                        return isValid;
                    }
                ).ToList();

            filteredProducts = products;

            onFilteredProductsChanged();
        }

        private void FilterProductsNames()
        {
            List<Product> updated = new List<Product>();

            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].Name.Contains(_productName))
                {
                    updated.Add(_products[i]);
                }
            }

            productsNames = updated;

            onProductsNamesChanged();
        }

        public decimal CostByName(Product product)
        {
            return product.Cost;
        }

        public void DeleteProductsBelowAveragePrice()
        {
            if (_products.Count == 0)
                return;

            decimal averagePrice = _products.Average(p => p.Cost);

            // Удаляем из БД
            Db.DeleteProductsBelowAveragePrice();

            // Удаляем из локального списка
            _products.RemoveAll(p => p.Cost < averagePrice);

            OnProductsChanged(); // уведомляем форму
        }
    }
}
