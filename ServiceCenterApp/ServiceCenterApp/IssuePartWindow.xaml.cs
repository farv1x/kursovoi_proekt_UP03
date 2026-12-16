using System.Linq;
using System.Windows;

namespace ServiceCenterApp
{
    public partial class IssuePartWindow : Window
    {
        public IssuePartWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new user42_dbEntities())
            {
                cmbOrder.ItemsSource = db.Service_Orders.ToList();
                cmbPart.ItemsSource = db.Service_Parts.ToList();
            }
        }

        private void BtnIssue_Click(object sender, RoutedEventArgs e)
        {
            if (cmbOrder.SelectedItem == null || cmbPart.SelectedItem == null)
            {
                lblMsg.Text = "Выберите заказ и комплектующее.";
                return;
            }
            if (!int.TryParse(txtQty.Text, out var qty) || qty <= 0)
            {
                lblMsg.Text = "Количество должно быть больше нуля.";
                return;
            }

            dynamic order = cmbOrder.SelectedItem;
            dynamic part = cmbPart.SelectedItem;
            int orderId = order.OrderID;
            int partId = part.PartID;

            using (var db = new user42_dbEntities())
            {
                var dbPart = db.Service_Parts.FirstOrDefault(p => p.PartID == partId);
                if (dbPart == null) return;

                if (dbPart.Quantity < qty)
                {
                    lblMsg.Text = $"Недостаточно на складе (есть {dbPart.Quantity}).";
                    return;
                }

                // Списание остатка
                dbPart.Quantity -= qty;

                // Запись в связь заказ-деталь
                db.Service_OrderParts.Add(new Service_OrderParts
                {
                    OrderID = orderId,
                    PartID = partId,
                    Quantity = qty
                });

                db.SaveChanges();
            }

            MessageBox.Show("Комплектующее выдано, остаток списан.");
            Close();
        }
    }
}