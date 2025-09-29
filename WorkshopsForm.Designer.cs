using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    partial class WorkshopsForm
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
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Цеха производства";
            this.BackColor = Color.White;
            this.Font = new Font("Candara", 10);

            // Панель управления
            var controlPanel = new Panel();
            controlPanel.Dock = DockStyle.Top;
            controlPanel.Height = 80;
            controlPanel.BackColor = Color.FromArgb(210, 223, 255);

            // Заголовок
            _lblTitle = new Label();
            _lblTitle.Text = "Цеха производства";
            _lblTitle.Font = new Font("Candara", 14, FontStyle.Bold);
            _lblTitle.ForeColor = Color.FromArgb(53, 92, 189);
            _lblTitle.Location = new Point(20, 15);
            _lblTitle.Size = new Size(300, 30);

            // Выбор продукта
            var lblProduct = new Label { Text = "Продукт:", Location = new Point(20, 50), Size = new Size(60, 20) };
            _cmbProducts = new ComboBox { Location = new Point(90, 48), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbProducts.SelectedIndexChanged += cmbProducts_SelectedIndexChanged;

            _btnShowAll = new Button { Text = "Все цеха", Location = new Point(300, 48), Size = new Size(80, 25) };
            _btnShowAll.BackColor = Color.FromArgb(53, 92, 189);
            _btnShowAll.ForeColor = Color.White;
            _btnShowAll.FlatStyle = FlatStyle.Flat;
            _btnShowAll.Click += btnShowAll_Click;

            _btnClose = new Button { Text = "Закрыть", Location = new Point(650, 48), Size = new Size(80, 25) };
            _btnClose.BackColor = Color.FromArgb(210, 223, 255);
            _btnClose.FlatStyle = FlatStyle.Flat;
            _btnClose.Click += (s, e) => this.Close();

            controlPanel.Controls.AddRange(new Control[] {
                _lblTitle, lblProduct, _cmbProducts, _btnShowAll, _btnClose
            });

            // DataGridView
            _dataGridView = new DataGridView();
            _dataGridView.Dock = DockStyle.Fill;
            _dataGridView.ReadOnly = true;
            _dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.Controls.Add(_dataGridView);
            this.Controls.Add(controlPanel);
            this.ResumeLayout(false);

        }

        #endregion
        private DataGridView _dataGridView;
        private Label _lblTitle;
        private Button _btnClose;
        private ComboBox _cmbProducts;
        private Button _btnShowAll;
    }
}