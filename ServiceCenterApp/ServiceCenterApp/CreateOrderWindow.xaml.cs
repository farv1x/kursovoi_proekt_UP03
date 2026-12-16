using System;
using System.Linq;
using System.Windows;

namespace ServiceCenterApp
{
    public partial class CreateOrderWindow : Window
    {
        private readonly int _operatorId;

        public CreateOrderWindow(int operatorId)
        {
            InitializeComponent();
            _operatorId = operatorId;
            LoadDevices();
        }

        private void LoadDevices()
        {
            using (var db = new user42_dbEntities())
            {
                cmbDevice.ItemsSource = db.Service_Devices.ToList();
            }
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientName.Text))
            {
                lblMsg.Text = "Введите ФИО клиента.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtProblem.Text))
            {
                lblMsg.Text = "Опишите проблему клиента.";
                return;
            }

            if (cmbDevice.SelectedItem == null)
            {
                lblMsg.Text = "Выберите устройство.";
                return;
            }

            if (!decimal.TryParse(txtInspectionCost.Text, out var cost))
            {
                lblMsg.Text = "Некорректная стоимость осмотра.";
                return;
            }

            var fio = txtClientName.Text.Trim();
            var phone = txtClientPhone.Text.Trim();
            dynamic device = cmbDevice.SelectedItem;
            int deviceId = device.DevicesID;

            using (var db = new user42_dbEntities())
            {
                var client = db.Service_Users.FirstOrDefault(u =>
                    u.FirstName + " " + u.LastName == fio && u.Phone == phone);

                if (client == null)
                {
                    client = new Service_Users
                    {
                        FirstName = fio,
                        LastName = "",
                        Phone = phone,
                        Email = null,
                        Password = "",
                        RoleID = 1
                    };

                    db.Service_Users.Add(client);
                    db.SaveChanges();
                }

                var order = new Service_Orders
                {
                    ClientID = client.UserID,
                    DeviceID = deviceId,
                    Status = "Новый",
                    Description = txtProblem.Text.Trim(),
                    OrderDate = DateTime.Today,
                    Deadline = dpDeadline.SelectedDate,
                    InspectionCost = cost
                };

                db.Service_Orders.Add(order);
                db.SaveChanges();

                var primary = new Service_PrimaryInspections
                {
                    OrderID = order.OrderID,
                    Scratches = txtScratches.Text.Trim(),
                    ClientProblem = txtProblem.Text.Trim(),
                    InspectionDate = DateTime.Today
                };

                db.Service_PrimaryInspections.Add(primary);
                db.SaveChanges();
            }

            MessageBox.Show("Заказ создан.");
            Close();
        }
    }
}