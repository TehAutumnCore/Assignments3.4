using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Assignments3._4
{
    // ===== Base + Derived Classes =====
    public enum BeverageSize { Small, Medium, Large }
    public enum RoastLevel { Light, Medium, Dark }

    public abstract class Beverage
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public BeverageSize Size { get; set; }
        public decimal Price { get; set; }

        public abstract string GetDescription();
    }

    public class Coffee : Beverage
    {
        public RoastLevel Roast { get; set; } = RoastLevel.Medium;
        public int CaffeineMg { get; set; } = 95;

        public override string GetDescription()
        {
            return $"{Size} {Roast} roast coffee ({CaffeineMg} mg) - {Price:C}";
        }
    }

    // ===== Form =====
    public partial class Form1 : Form
    {
        private readonly BindingList<Coffee> _coffees = new();
        private int _nextId = 1;

        // UI Controls
        private DataGridView grid = new();
        private TextBox txtName = new();
        private ComboBox cmbSize = new();
        private ComboBox cmbRoast = new();
        private NumericUpDown numPrice = new();
        private NumericUpDown numCaffeine = new();
        private Button btnAdd = new();
        private Button btnDelete = new();

        public Form1()
        {
            InitializeComponent();
            BuildUi();
            Seed();
        }

        private void BuildUi()
        {
            Text = "Coffee Manager";
            Width = 820;
            Height = 420;
            StartPosition = FormStartPosition.CenterScreen;

            grid.Dock = DockStyle.Top;
            grid.Height = 220;
            grid.AutoGenerateColumns = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = false;
            grid.DataSource = _coffees;

            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(10),
                WrapContents = true
            };

            // Configure inputs
            txtName.Width = 140;
            txtName.PlaceholderText = "Name";

            cmbSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSize.Width = 110;
            cmbSize.DataSource = Enum.GetValues(typeof(BeverageSize));

            cmbRoast.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoast.Width = 110;
            cmbRoast.DataSource = Enum.GetValues(typeof(RoastLevel));

            numPrice.DecimalPlaces = 2;
            numPrice.Minimum = 0;
            numPrice.Maximum = 1000;
            numPrice.Width = 100;
            numPrice.Value = 3.50m;

            numCaffeine.Minimum = 0;
            numCaffeine.Maximum = 1000;
            numCaffeine.Width = 100;
            numCaffeine.Value = 95;

            btnAdd.Text = "Add";
            btnAdd.AutoSize = true;
            btnAdd.Click += (_, __) => AddCoffee();

            btnDelete.Text = "Delete Selected";
            btnDelete.AutoSize = true;
            btnDelete.Click += (_, __) => DeleteSelected();

            // Labels and controls
            panel.Controls.Add(new Label { Text = "Name", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
            panel.Controls.Add(txtName);

            panel.Controls.Add(new Label { Text = "Size", AutoSize = true, Padding = new Padding(10, 7, 0, 0) });
            panel.Controls.Add(cmbSize);

            panel.Controls.Add(new Label { Text = "Roast", AutoSize = true, Padding = new Padding(10, 7, 0, 0) });
            panel.Controls.Add(cmbRoast);

            panel.Controls.Add(new Label { Text = "Price ($)", AutoSize = true, Padding = new Padding(10, 7, 0, 0) });
            panel.Controls.Add(numPrice);

            panel.Controls.Add(new Label { Text = "Caffeine (mg)", AutoSize = true, Padding = new Padding(10, 7, 0, 0) });
            panel.Controls.Add(numCaffeine);

            panel.Controls.Add(btnAdd);
            panel.Controls.Add(btnDelete);

            Controls.Add(panel);
            Controls.Add(grid);
        }

        private void Seed()
        {
            _coffees.Add(new Coffee
            {
                Id = _nextId++,
                Name = "House Blend",
                Size = BeverageSize.Medium,
                Price = 3.25m,
                Roast = RoastLevel.Medium,
                CaffeineMg = 120
            });

            _coffees.Add(new Coffee
            {
                Id = _nextId++,
                Name = "Dark Roast",
                Size = BeverageSize.Large,
                Price = 3.95m,
                Roast = RoastLevel.Dark,
                CaffeineMg = 140
            });
        }

        private void AddCoffee()
        {
            var name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a coffee name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            var coffee = new Coffee
            {
                Id = _nextId++,
                Name = name,
                Size = (BeverageSize)cmbSize.SelectedItem!,
                Roast = (RoastLevel)cmbRoast.SelectedItem!,
                Price = numPrice.Value,
                CaffeineMg = (int)numCaffeine.Value
            };

            _coffees.Add(coffee);

            // Reset inputs
            txtName.Clear();
            cmbSize.SelectedItem = BeverageSize.Medium;
            cmbRoast.SelectedItem = RoastLevel.Medium;
            numPrice.Value = 3.50m;
            numCaffeine.Value = 95;
            txtName.Focus();
        }

        private void DeleteSelected()
        {
            if (grid.CurrentRow?.DataBoundItem is Coffee selected)
            {
                var confirm = MessageBox.Show(
                    $"Delete \"{selected.Name}\"?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                    _coffees.Remove(selected);
            }
            else
            {
                MessageBox.Show("Select a coffee row first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
