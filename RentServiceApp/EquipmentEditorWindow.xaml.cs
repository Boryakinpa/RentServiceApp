using Microsoft.Win32;
using RentServiceApp.DBModels;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace RentServiceApp
{
    public partial class EquipmentEditorWindow : Window
    {
        private readonly RentServiceContext _context;
        private readonly Equipment _equipment;
        private string _imagePath;

        public EquipmentEditorWindow(RentServiceContext context, Equipment? equipment = null)
        {
            InitializeComponent();
            _context = context;

            TypeComboBox.ItemsSource = _context.EquipmentTypes.Select(t => t.Type).ToList();
            ManufacturerComboBox.ItemsSource = _context.Manufacturers.Select(m => m.Name).ToList();
            VendorComboBox.ItemsSource = _context.Vendors.Select(v => v.Name).ToList();
            RentUnitComboBox.ItemsSource = _context.RentalUnits.Select(r => r.Unit).ToList();

            if (equipment != null)
            {
                _equipment = equipment;
                LoadEquipmentData();
            }
            else
            {
                _equipment = new Equipment();
            }
        }

        private void LoadEquipmentData()
        {
            NameTextBox.Text = _equipment.Name;
            TypeComboBox.SelectedItem = _equipment.EquipmentType.Type;
            DescriptionTextBox.Text = _equipment.Description;
            ManufacturerComboBox.SelectedItem = _equipment.Manufacturer.Name;
            VendorComboBox.SelectedItem = _equipment.Vendor.Name;
            CostTextBox.Text = _equipment.Cost.ToString();
            RentUnitComboBox.SelectedItem = _equipment.RentUnit.Unit;
            AmountTextBox.Text = _equipment.Amount.ToString();
            DiscountTextBox.Text = _equipment.Discount.ToString();

            _imagePath = _equipment.PhotoPath ?? "Images/picture.png";
            EquipmentImage.Source = new BitmapImage(new Uri(_imagePath, UriKind.RelativeOrAbsolute));
        }

        private void ChooseImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                var bitmap = new BitmapImage(new Uri(dlg.FileName));
                if (bitmap.PixelWidth > 300 || bitmap.PixelHeight > 300)
                {
                    MessageBox.Show("Изображение должно быть не более 300x300 пикселей");
                    return;
                }

                _imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", System.IO.Path.GetFileName(dlg.FileName));
                _imagePath = dlg.FileName;
                EquipmentImage.Source = bitmap;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _equipment.Name = NameTextBox.Text;
                _equipment.Description = DescriptionTextBox.Text;
                _equipment.Cost = decimal.Parse(CostTextBox.Text);
                _equipment.Amount = int.Parse(AmountTextBox.Text);
                _equipment.Discount = decimal.Parse(DiscountTextBox.Text);

                _equipment.EquipmentTypeId = _context.EquipmentTypes.First(t => t.Type == (string)TypeComboBox.SelectedItem).Id;
                _equipment.ManufacturerId = _context.Manufacturers.First(m => m.Name == (string)ManufacturerComboBox.SelectedItem).Id;
                _equipment.VendorId = _context.Vendors.First(v => v.Name == (string)VendorComboBox.SelectedItem).Id;
                _equipment.RentUnitId = _context.RentalUnits.First(r => r.Unit == (string)RentUnitComboBox.SelectedItem).Id;

                bool a = File.Exists(_imagePath);
                Console.WriteLine(a);
                if (!string.IsNullOrEmpty(_imagePath) && File.Exists(_imagePath) && _imagePath != _equipment.PhotoPath)
                {
                    string destPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", System.IO.Path.GetFileName(_imagePath));
                    if (!Directory.Exists(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images")))
                        Directory.CreateDirectory(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images"));

                    File.Copy(_imagePath, destPath, true);
                    if (!string.IsNullOrEmpty(_equipment.PhotoPath) && File.Exists(_equipment.PhotoPath))
                        File.Delete(_equipment.PhotoPath);
                    _equipment.PhotoPath = destPath;
                }

                if (_equipment.Id == 0)
                {
                    _equipment.Id = _context.Equipments.Max(e => e.Id) + 1;
                    _context.Equipments.Add(_equipment);
                }

                _context.SaveChanges();
                MessageBox.Show("Данные сохранены");
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_equipment.Orders.Any())
            {
                MessageBox.Show("Невозможно удалить оборудование, которое в аренде!");
                return;
            }

            if (MessageBox.Show("Удалить оборудование?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Equipments.Remove(_equipment);
                _context.SaveChanges();
                this.DialogResult = true;
                this.Close();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
