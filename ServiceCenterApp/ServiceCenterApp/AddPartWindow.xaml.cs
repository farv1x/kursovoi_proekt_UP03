using System.Linq;
using System.Windows;

namespace ServiceCenterApp
{
    public partial class AddPartWindow : Window
    {
        public AddPartWindow()
        {
            InitializeComponent();
            LoadManufacturers();
        }

        private void LoadManufacturers()
        {
            using (var db = new user42_dbEntities())
            {
                cmbManufacturer.ItemsSource = db.Service_Manufacturers.ToList();
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPartName.Text))
            {
                lblMsg.Text = "Введите наименование.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDeviceModel.Text))
            {
                lblMsg.Text = "Введите модель устройства.";
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out var qty) || qty < 0)
            {
                lblMsg.Text = "Некорректное количество.";
                return;
            }

            if (!int.TryParse(txtMinQuantity.Text, out var minQty) || minQty < 0)
            {
                lblMsg.Text = "Некорректный минимальный остаток.";
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out var price) || price < 0)
            {
                lblMsg.Text = "Некорректная цена.";
                return;
            }

            int? manufacturerId = null;
            dynamic manufacturer = cmbManufacturer.SelectedItem;
            if (manufacturer != null)
                manufacturerId = manufacturer.ManufacturerID;

            using (var db = new user42_dbEntities())
            {
                var part = new Service_Parts
                {
                    PartName = txtPartName.Text.Trim(),
                    DeviceModel = txtDeviceModel.Text.Trim(),
                    Quantity = qty,
                    MinQuantity = minQty,
                    Price = price,
                    ManufacturerID = manufacturerId
                };

                db.Service_Parts.Add(part);
                db.SaveChanges();
            }

            MessageBox.Show("Комплектующее добавлено.");
            Close();
        }
    }
}