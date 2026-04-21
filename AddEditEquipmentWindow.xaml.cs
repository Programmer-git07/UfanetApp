using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UfanetApp
{
    public partial class AddEditEquipmentWindow : Window
    {
        private equipment _editingEquipment;
        private bool _isEditMode = false;

        public AddEditEquipmentWindow()
        {
            InitializeComponent();
            _isEditMode = false;
            tbTitle.Text = "Добавление оборудования";
            LoadCategories();
        }

        public AddEditEquipmentWindow(equipment equip)
        {
            InitializeComponent();
            _isEditMode = true;
            _editingEquipment = equip;
            tbTitle.Text = "Редактирование оборудования";
            LoadCategories();
            LoadEquipmentData();
        }

        private void LoadCategories()
        {
            using (var db = new UfanetAppEntities())
            {
                var categories = db.categories.ToList();
                cbCategory.ItemsSource = categories;
                cbCategory.SelectedValuePath = "category_id";
                cbCategory.DisplayMemberPath = "category_name";
            }
        }

        private void LoadEquipmentData()
        {
            tbEquipmentName.Text = _editingEquipment.equipment_name;
            cbCategory.SelectedValue = _editingEquipment.category_id;
            tbSerialNumber.Text = _editingEquipment.serial_number;
            tbModel.Text = _editingEquipment.model;
            tbPrice.Text = _editingEquipment.price.ToString();
            cbStatus.Text = _editingEquipment.status;
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbEquipmentName.Text))
            {
                MessageBox.Show("Введите наименование!", "Внимание");
                return;
            }

            if (cbCategory.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию!", "Внимание");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbSerialNumber.Text))
            {
                MessageBox.Show("Введите серийный номер!", "Внимание");
                return;
            }

            decimal price = 0;
            if (!string.IsNullOrWhiteSpace(tbPrice.Text))
                decimal.TryParse(tbPrice.Text, out price);

            try
            {
                using (var db = new UfanetAppEntities())
                {
                    if (_isEditMode)
                    {
                        var equip = await db.equipment.FindAsync(_editingEquipment.equipment_id);
                        if (equip != null)
                        {
                            equip.equipment_name = tbEquipmentName.Text.Trim();
                            equip.category_id = (int)cbCategory.SelectedValue;
                            equip.serial_number = tbSerialNumber.Text.Trim();
                            equip.model = tbModel.Text.Trim();
                            equip.price = price;
                            equip.status = (cbStatus.SelectedItem as ComboBoxItem)?.Content.ToString();
                            await db.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        var newEquip = new equipment
                        {
                            equipment_name = tbEquipmentName.Text.Trim(),
                            category_id = (int)cbCategory.SelectedValue,
                            serial_number = tbSerialNumber.Text.Trim(),
                            model = tbModel.Text.Trim(),
                            price = price,
                            status = (cbStatus.SelectedItem as ComboBoxItem)?.Content.ToString()
                        };
                        db.equipment.Add(newEquip);
                        await db.SaveChangesAsync();
                    }
                }

                MessageBox.Show("Данные сохранены!", "Успешно");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}