using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UfanetApp
{
    public partial class EquipmentPage : Page
    {
        public EquipmentPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var db = new UfanetAppEntities())
                {
                    var equipment = db.equipment.Include(e => e.categories).ToList();
                    dgEquipment.ItemsSource = equipment;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddEditEquipmentWindow addWindow = new AddEditEquipmentWindow();
            addWindow.ShowDialog();
            LoadData();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var equipment = button?.DataContext as equipment;
            if (equipment != null)
            {
                AddEditEquipmentWindow editWindow = new AddEditEquipmentWindow(equipment);
                editWindow.ShowDialog();
                LoadData();
            }
        }

        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgEquipment.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для удаления!", "Внимание");
                return;
            }

            var selected = dgEquipment.SelectedItem as equipment;
            var result = MessageBox.Show($"Удалить '{selected.equipment_name}'?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new UfanetAppEntities())
                    {
                        var item = await db.equipment.FindAsync(selected.equipment_id);
                        if (item != null)
                        {
                            db.equipment.Remove(item);
                            await db.SaveChangesAsync();
                        }
                    }
                    LoadData();
                    MessageBox.Show("Запись удалена!", "Успешно");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }
    }
}