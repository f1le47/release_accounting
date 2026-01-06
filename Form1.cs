using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Release_accounting.models;
using Release_accounting.store;

namespace Release_accounting
{
    public partial class Form1 : Form
    {
        private ProductsStore _productsStore;
        private Product _selectedProduct;

        public Form1(ProductsStore productsStore)
        {
            InitializeComponent();
            productsNames_box.DisplayMember = "Name";

            _productsStore = productsStore;
            _selectedProduct = null;


            // Добавление обработчиков
            _productsStore.FilteredProductsChanged += EnrichDataGrid;
            _productsStore.FilteredProductsChanged += PaintUpdatedValues;
            _productsStore.ProductsNamesChanged += FillProductsNames;

            EnrichDataGrid();
            PaintUpdatedValues();
            UpdateButtonsState();
            FillProductsNames();
        }

        // Обработчики формы
        private void add_button_Click(object sender, EventArgs e)
        {
            _productsStore.AddProduct(GetProductFromForm());

            ClearSelection();
        }
        private void made_earlier_btn_Click(object sender, EventArgs e)
        {
            product_amount.Text = _productsStore.ProductsMadeEarlierThen(made_earlier_date.Value).ToString();
        }
        private void change_button_Click(object sender, EventArgs e)
        {
            Product updatedProduct = GetProductFromForm();
            updatedProduct.Id = _selectedProduct.Id; // Берем айди из объекта выбранного продукта

            _productsStore.UpdateProduct(updatedProduct);

            ClearSelection();
        }
        private void find_workshop_btn_Click(object sender, EventArgs e)
        {
            if (workshop_box.Text.Length > 0)
            {
                _productsStore.ChoosenWorkshop = int.Parse(workshop_box.Text);
                _productsStore.CostPriceEqualCost = shiza_checkbox.Checked;
            }

            ClearSelection();
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Клик по заголовку
            if (e.RowIndex < 0)
                return;

            // получаем id из строки
            int id = (int)dataGridView1.Rows[e.RowIndex].Tag;

            // ищем продукт в Store
            _selectedProduct = _productsStore.filteredProducts
                .Find(p => p.Id == id);

            if (_selectedProduct == null)
                return;

            FillFormFromProduct(_selectedProduct);

            UpdateButtonsState();
        }
        private void delete_button_Click(object sender, EventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Выберите продукт для удаления");
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить продукт {_selectedProduct.Name}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                _productsStore.DeleteProduct(_selectedProduct.Id);
                ClearSelection(); // очищаем форму и дизейблим кнопки
            }
        }
        private void clear_workshop_btn_Click(object sender, EventArgs e)
        {
            workshop_box.Text = "";
            _productsStore.ChoosenWorkshop = 0;
            shiza_checkbox.Checked = false;
            _productsStore.CostPriceEqualCost = false;

            ClearSelection();
        }
        private void productsNames_box_TextUpdate(object sender, EventArgs e)
        {
            _productsStore.ProductName = productsNames_box.Text;
        }
        private void find_cost_Click(object sender, EventArgs e)
        {
            PaintProductCost();
        }
        private void delete_lower_then_Click(object sender, EventArgs e)
        {
            if (_productsStore.Products.Count == 0)
            {
                MessageBox.Show("Нет данных для удаления");
                return;
            }

            var result = MessageBox.Show(
                "Удалить все продукты с ценой ниже средней?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            _productsStore.DeleteProductsBelowAveragePrice();
        }

        // Обработчики
        private void SelectionWasClear()
        {
            ClearForm();
            UpdateButtonsState();
        }

        // UI
        // Наполнение таблицы
        public void EnrichDataGrid()
        {

            var products = _productsStore.filteredProducts;

            dataGridView1.Rows.Clear();

            foreach (var p in products)
            {
                int rowIndex = dataGridView1.Rows.Add(
                    p.Name,
                    p.Product_code,
                    p.Workshop,
                    p.ProducedAt.ToShortDateString(),
                    p.Quantity,
                    p.Cost_price,
                    p.Cost
                );

                dataGridView1.Rows[rowIndex].Tag = p.Id;
            }
        }
        
        // Очистка формы
        public void ClearForm()
        {
            name_input.Text = "";
            code_input.Text = "";
            workspace_input.Text = "";
            productedAt_input.Value = DateTime.Today;
            quantity_input.Text = "";
            costPrice_input.Text = "";
            cost_name_input.Text = "";
        }

        // Обновление состояния кнопок
        private void UpdateButtonsState()
        {
            bool hasSelection = _selectedProduct != null;

            change_button.Enabled = hasSelection;
            delete_button.Enabled = hasSelection;
        }

        // Заполнение формы продуктом
        private void FillFormFromProduct(Product product)
        {
            if (product == null)
                return;

            name_input.Text = product.Name;
            code_input.Text = product.Product_code.ToString();
            workspace_input.Text = product.Workshop.ToString();
            productedAt_input.Value = product.ProducedAt;
            quantity_input.Text = product.Quantity.ToString();
            costPrice_input.Text = product.Cost_price.ToString();
            cost_name_input.Text = product.Cost.ToString();
        }

        private void PaintUpdatedValues()
        {
            PaintTotalProfit();
            PaintProductCost();
            FillWorkshopBox();
            PaintProductCost();
        }

        // Наполнение селекта с выбором цехов
        private void FillWorkshopBox()
        {
            workshop_box.Items.Clear();
            List<int> workshops = _productsStore.existsWorkshops;
            if (workshops.Count > 0)
            {
                for (int i = 0; i < workshops.Count; i++)
                {
                    workshop_box.Items.Add(workshops[i]);
                }
            }
        }

        // Наполнение селекта с выбором имен продуктов
        private void FillProductsNames()
        {
            productsNames_box.Items.Clear();

            List<Product> products = _productsStore.productsNames;

            foreach (var product in products)
            {
                productsNames_box.Items.Add(product);
            }

            productsNames_box.SelectionStart = productsNames_box.Text.Length;
            productsNames_box.SelectionLength = 0;
        }

        // Отрисовка прибыли
        private void PaintTotalProfit()
        {
            total_profit_field.Text = _productsStore.totalProfit.ToString() + " ₽";
        }
        // Отрисовка цены по названию
        private void PaintProductCost()
        {
            product_cost.Text = "";

            Product product = productsNames_box.SelectedItem as Product;
            if (product != null)
            {
                decimal cost = _productsStore.CostByName(product);
                product_cost.Text = cost.ToString();
            }
        }

        // Утилиты
        // Получение продукта из формы
        private Product GetProductFromForm()
        {
            int quantity;
            if (!int.TryParse(quantity_input.Text, out quantity))
            {
                MessageBox.Show("Неверное количество");
                return null;
            }

            decimal costPrice;
            if (!decimal.TryParse(costPrice_input.Text, out costPrice))
            {
                MessageBox.Show("Неверная себестоимость");
                return null;
            }

            decimal cost;
            if (!decimal.TryParse(cost_name_input.Text, out cost))
            {
                MessageBox.Show("Неверная цена");
                return null;
            }

            return new Product
            {
                Name = name_input.Text,
                Product_code = int.Parse(code_input.Text),
                Workshop = int.Parse(workspace_input.Text),
                ProducedAt = productedAt_input.Value,
                Quantity = quantity,
                Cost_price = costPrice,
                Cost = cost
            };
        }

        // Очистка выделенного продукта
        private void ClearSelection()
        {
            _selectedProduct = null;
            SelectionWasClear();
        }
    }
}
