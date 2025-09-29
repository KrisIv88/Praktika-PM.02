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
    public partial class RawMaterialCalculatorForm : Form
    {
        private DatabaseHelper _dbHelper;
        public RawMaterialCalculatorForm()
        {
            InitializeComponent();
            this._dbHelper = new DatabaseHelper();
            LoadComboBoxData();
        }
        private void LoadComboBoxData()
        {
            try
            {
                // Загрузка типов продукции
                var productTypes = _dbHelper.GetProductTypesList();
                _cmbProductType.Items.Clear();
                foreach (var type in productTypes)
                {
                    _cmbProductType.Items.Add(type);
                }

                // Загрузка типов материалов
                var materialTypes = _dbHelper.GetMaterialTypesList();
                _cmbMaterialType.Items.Clear();
                foreach (var type in materialTypes)
                {
                    _cmbMaterialType.Items.Add(type);
                }

                if (_cmbProductType.Items.Count > 0)
                    _cmbProductType.SelectedIndex = 0;
                if (_cmbMaterialType.Items.Count > 0)
                    _cmbMaterialType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (_cmbProductType.SelectedItem == null || _cmbMaterialType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип продукции и тип материала", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string productType = _cmbProductType.SelectedItem.ToString();
            string materialType = _cmbMaterialType.SelectedItem.ToString();
            int quantity = (int)_numQuantity.Value;
            double parameter1 = (double)_numParameter1.Value;
            double parameter2 = (double)_numParameter2.Value;

            int result = _dbHelper.CalculateRawMaterialRequired(
                productType, materialType, quantity, parameter1, parameter2);

            if (result == -1)
            {
                _txtResult.Text = "Ошибка расчета";
                _txtResult.BackColor = Color.LightPink;
            }
            else
            {
                _txtResult.Text = $"{result} единиц";
                _txtResult.BackColor = Color.LightGreen;
            }
        }
    }
}
