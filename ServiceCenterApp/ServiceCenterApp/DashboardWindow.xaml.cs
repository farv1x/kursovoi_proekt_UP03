using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ServiceCenterApp
{
    public partial class DashboardWindow : Window
    {
        private readonly int _userId;
        private readonly string _role;

        public DashboardWindow(int userId, string role)
        {
            InitializeComponent();
            _userId = userId;
            _role = (role ?? string.Empty).Trim();

            lblTitle.Text = $"Панель: {_role}";
            lblUser.Text = $"ID: {_userId}";

            ApplyRoleRestrictions();
            LoadOrders();
            LoadParts();
        }

        private void ApplyRoleRestrictions()
        {
            tabOrders.Visibility = Visibility.Collapsed;
            tabWarehouse.Visibility = Visibility.Collapsed;
            tabReports.Visibility = Visibility.Collapsed;

            var r = _role.ToLowerInvariant();

            if (r.Contains("оператор"))
            {
                tabOrders.Visibility = Visibility.Visible;
                tabReports.Visibility = Visibility.Visible;
            }
            else if (r.Contains("инженер"))
            {
                tabOrders.Visibility = Visibility.Visible;
            }
            else if (r.Contains("склад"))
            {
                tabWarehouse.Visibility = Visibility.Visible;
                tabReports.Visibility = Visibility.Visible;
            }
            else
            {
                tabOrders.Visibility = Visibility.Visible;
                tabWarehouse.Visibility = Visibility.Visible;
                tabReports.Visibility = Visibility.Visible;
            }

            var firstVisible = tabControl.Items
                .OfType<TabItem>()
                .FirstOrDefault(t => t.Visibility == Visibility.Visible);

            if (firstVisible != null)
                tabControl.SelectedItem = firstVisible;
        }

        private void LoadOrders()
        {
            using (var db = new user42_dbEntities())
            {
                var query = from o in db.Service_Orders
                            join c in db.Service_Users on o.ClientID equals c.UserID
                            join d in db.Service_Devices on o.DeviceID equals d.DevicesID
                            select new
                            {
                                o.OrderID,
                                ClientName = c.FirstName + " " + c.LastName,
                                ClientPhone = c.Phone,
                                DeviceName = d.Model,
                                o.Status,
                                o.Description,
                                o.OrderDate,
                                o.Deadline,
                                o.InspectionCost,
                                o.TotalCost,
                                o.MasterID
                            };

                var status = (cmbFilterStatus.SelectedItem as ComboBoxItem)?.Content?.ToString();
                if (!string.IsNullOrEmpty(status) && status != "Все")
                    query = query.Where(x => x.Status == status);

                var search = txtSearch.Text.Trim().ToLowerInvariant();
                if (!string.IsNullOrEmpty(search))
                    query = query.Where(x =>
                        (x.ClientName != null && x.ClientName.ToLower().Contains(search)) ||
                        (x.ClientPhone != null && x.ClientPhone.ToLower().Contains(search)) ||
                        (x.DeviceName != null && x.DeviceName.ToLower().Contains(search)));

                dgOrders.ItemsSource = query.ToList();
            }
        }

        private void LoadParts()
        {
            using (var db = new user42_dbEntities())
            {
                dgParts.ItemsSource = db.Service_Parts.ToList();
            }
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            if (dgOrders != null)
                LoadOrders();
        }

        private void BtnRefreshOrders_Click(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void BtnRefreshParts_Click(object sender, RoutedEventArgs e)
        {
            LoadParts();
        }

        private void BtnChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            if (!_role.ToLowerInvariant().Contains("инженер"))
            {
                MessageBox.Show("Только инженер может менять статус заказа.");
                return;
            }

            if (dgOrders.SelectedItem == null)
            {
                MessageBox.Show("Выберите заказ.");
                return;
            }

            var newStatus = (cmbNewStatus.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (string.IsNullOrEmpty(newStatus))
            {
                MessageBox.Show("Выберите статус.");
                return;
            }

            dynamic row = dgOrders.SelectedItem;
            int orderId = row.OrderID;

            using (var db = new user42_dbEntities())
            {
                var order = db.Service_Orders.FirstOrDefault(o => o.OrderID == orderId);
                if (order == null) return;

                order.Status = newStatus;

                if (newStatus == "В работе")
                    order.MasterID = _userId;

                db.SaveChanges();
            }

            LoadOrders();
        }

        private void BtnNewOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!_role.ToLowerInvariant().Contains("оператор"))
            {
                MessageBox.Show("Только оператор может создать заказ.");
                return;
            }

            new CreateOrderWindow(_userId).ShowDialog();
            LoadOrders();
        }

        private void BtnAddPart_Click(object sender, RoutedEventArgs e)
        {
            if (!_role.ToLowerInvariant().Contains("склад"))
            {
                MessageBox.Show("Только управляющий складом может добавлять детали.");
                return;
            }

            new AddPartWindow().ShowDialog();
            LoadParts();
        }

        private void BtnIssuePart_Click(object sender, RoutedEventArgs e)
        {
            if (!_role.ToLowerInvariant().Contains("склад"))
            {
                MessageBox.Show("Только управляющий складом может выдавать комплектующие.");
                return;
            }

            new IssuePartWindow().ShowDialog();
            LoadParts();
        }

        private void BtnReportStock_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new user42_dbEntities())
            {
                var parts = db.Service_Parts
                    .Select(p => new { p.PartName, p.Quantity, p.Price })
                    .ToList();

                lblReport.Text = "Остатки:\n" +
                    string.Join("\n", parts.Select(p =>
                        $"{p.PartName}: {p.Quantity} шт. ({p.Price} руб.)"));
            }
        }

        private void BtnReportClients_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new user42_dbEntities())
            {
                var orders = (from o in db.Service_Orders
                              join c in db.Service_Users on o.ClientID equals c.UserID
                              select new
                              {
                                  o.OrderID,
                                  ClientName = c.FirstName + " " + c.LastName,
                                  o.Status,
                                  o.OrderDate
                              }).ToList();

                lblReport.Text = $"Заказов всего: {orders.Count}\n" +
                    string.Join("\n", orders.Select(o =>
                        $"{o.ClientName}: заказ #{o.OrderID} — {o.Status}, {o.OrderDate:dd.MM.yyyy}"));
            }
        }

        private void BtnReportEngineers_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new user42_dbEntities())
            {
                var query = db.Service_Orders
                    .Where(o => o.MasterID != null)
                    .GroupBy(o => o.MasterID)
                    .Select(g => new { EngineerID = g.Key, Count = g.Count() })
                    .ToList();

                lblReport.Text = "Загруженность инженеров:\n" +
                    string.Join("\n", query.Select(q =>
                        $"Инженер ID {q.EngineerID}: {q.Count} заказов"));
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }
    }
}