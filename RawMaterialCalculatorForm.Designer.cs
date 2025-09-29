using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    partial class RawMaterialCalculatorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Калькулятор сырья";
            this.BackColor = Color.White;
            this.Font = new Font("Candara", 10);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            _lblTitle = new Label();
            _lblTitle.Text = "Расчет необходимого сырья";
            _lblTitle.Font = new Font("Candara", 14, FontStyle.Bold);
            _lblTitle.ForeColor = Color.FromArgb(53, 92, 189);
            _lblTitle.Location = new Point(20, 20);
            _lblTitle.Size = new Size(400, 30);

            // Тип продукции
            var lblProductType = new Label { Text = "Тип продукции:", Location = new Point(20, 70), Size = new Size(120, 20) };
            _cmbProductType = new ComboBox { Location = new Point(150, 68), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            // Тип материала
            var lblMaterialType = new Label { Text = "Тип материала:", Location = new Point(20, 110), Size = new Size(120, 20) };
            _cmbMaterialType = new ComboBox { Location = new Point(150, 108), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            // Количество продукции
            var lblQuantity = new Label { Text = "Количество:", Location = new Point(20, 150), Size = new Size(120, 20) };
            _numQuantity = new NumericUpDown { Location = new Point(150, 148), Size = new Size(100, 25), Minimum = 1, Maximum = 10000, Value = 1 };

            // Параметры продукции
            var lblParameter1 = new Label { Text = "Параметр 1:", Location = new Point(20, 190), Size = new Size(120, 20) };
            _numParameter1 = new NumericUpDown { Location = new Point(150, 188), Size = new Size(100, 25), Minimum = 0.1m, Maximum = 1000, Value = 1, DecimalPlaces = 2 };

            var lblParameter2 = new Label { Text = "Параметр 2:", Location = new Point(20, 230), Size = new Size(120, 20) };
            _numParameter2 = new NumericUpDown { Location = new Point(150, 228), Size = new Size(100, 25), Minimum = 0.1m, Maximum = 1000, Value = 1, DecimalPlaces = 2 };

            // Результат
            var lblResult = new Label { Text = "Результат:", Location = new Point(20, 270), Size = new Size(120, 20) };
            _txtResult = new TextBox { Location = new Point(150, 268), Size = new Size(200, 25), ReadOnly = true, BackColor = Color.WhiteSmoke };

            // Кнопки
            _btnCalculate = new Button { Text = "Рассчитать", Location = new Point(150, 310), Size = new Size(100, 35) };
            _btnCalculate.BackColor = Color.FromArgb(53, 92, 189);
            _btnCalculate.ForeColor = Color.White;
            _btnCalculate.FlatStyle = FlatStyle.Flat;
            _btnCalculate.Click += btnCalculate_Click;

            _btnClose = new Button { Text = "Закрыть", Location = new Point(260, 310), Size = new Size(80, 35) };
            _btnClose.BackColor = Color.FromArgb(210, 223, 255);
            _btnClose.FlatStyle = FlatStyle.Flat;
            _btnClose.Click += (s, e) => this.Close();

            // Добавление элементов
            this.Controls.AddRange(new Control[] {
                _lblTitle, lblProductType, _cmbProductType, lblMaterialType, _cmbMaterialType,
                lblQuantity, _numQuantity, lblParameter1, _numParameter1, lblParameter2, _numParameter2,
                lblResult, _txtResult, _btnCalculate, _btnClose
            });

            this.ResumeLayout(false);

        }

        #endregion
        private Label _lblTitle;
        private ComboBox _cmbProductType;
        private ComboBox _cmbMaterialType;
        private NumericUpDown _numQuantity;
        private NumericUpDown _numParameter1;
        private NumericUpDown _numParameter2;
        private TextBox _txtResult;
        private Button _btnCalculate;
        private Button _btnClose;
    }
}