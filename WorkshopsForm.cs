using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class WorkshopsForm : Form
    {
        private DatabaseHelper _dbHelper;
        private string _selectedProductArticle;
        public WorkshopsForm(string productArticle = null)
        {
            InitializeComponent();
            this._dbHelper = new DatabaseHelper();
            this._selectedProductArticle = productArticle;
            LoadData();
        }
        private void LoadData()
        {
            LoadProductsComboBox();

            if (!string.IsNullOrEmpty(_selectedProductArticle))
            {
                ShowWorkshopsForProduct(_selectedProductArticle);
                SelectProductInComboBox(_selectedProductArticle);
            }
            else
            {
                ShowAllWorkshops();
            }
        }

        private void LoadProductsComboBox()
        {
            try
            {
                var products = _dbHelper.GetProducts();
                _cmbProducts.Items.Clear();
                _cmbProducts.Items.Add("-- Все продукты --");

                foreach (DataRow row in products.Rows)
                {
                    string productInfo = $"{row["Наименование"]} ({row["Артикул"]})";
                    _cmbProducts.Items.Add(new ProductItem
                    {
                        DisplayText = productInfo,
                        Article = row["Артикул"].ToString()
                    });
                }

                if (_cmbProducts.Items.Count > 0)
                    _cmbProducts.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки продуктов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectProductInComboBox(string article)
        {
            foreach (var item in _cmbProducts.Items)
            {
                if (item is ProductItem productItem && productItem.Article == article)
                {
                    _cmbProducts.SelectedItem = item;
                    break;
                }
            }
        }

        private void ShowAllWorkshops()
        {
            try
            {
                var workshops = _dbHelper.GetWorkshops();
                _dataGridView.DataSource = workshops;
                ConfigureDataGridView();
                _lblTitle.Text = "Все цеха производства";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки цехов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowWorkshopsForProduct(string article)
        {
            try
            {
                var workshops = _dbHelper.GetWorkshopsForProduct(article);
                _dataGridView.DataSource = workshops;
                ConfigureDataGridView();

                // Получаем название продукта для заголовка
                var product = _dbHelper.GetProductById(article);
                if (product != null)
                {
                    _lblTitle.Text = $"Цеха для: {product.Name}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки цехов для продукта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            _dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(53, 92, 189);
            _dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Candara", 10, FontStyle.Bold);
            _dataGridView.EnableHeadersVisualStyles = false;

            // Форматирование числовых колонок
            if (_dataGridView.Columns["Количество_человек_для_производства"] != null)
            {
                _dataGridView.Columns["Количество_человек_для_производства"].HeaderText = "Кол-во человек";
                _dataGridView.Columns["Количество_человек_для_производства"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }

            if (_dataGridView.Columns["Время_изготовления"] != null)
            {
                _dataGridView.Columns["Время_изготовления"].HeaderText = "Время изготовления (час)";
                _dataGridView.Columns["Время_изготовления"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                _dataGridView.Columns["Время_изготовления"].DefaultCellStyle.Format = "N1";
            }
        }

        private void cmbProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cmbProducts.SelectedIndex == 0) // "-- Все продукты --"
            {
                ShowAllWorkshops();
            }
            else if (_cmbProducts.SelectedItem is ProductItem productItem)
            {
                ShowWorkshopsForProduct(productItem.Article);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            _cmbProducts.SelectedIndex = 0;
            ShowAllWorkshops();
        }

        private class ProductItem
        {
            public string DisplayText { get; set; }
            public string Article { get; set; }
            public override string ToString() => DisplayText;
        }
    }
}
