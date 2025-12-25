using System.Windows;
using FinanceTracker.Data;
using FinanceTracker.Models;
using FinanceTracker.Services;

namespace FinanceTracker
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Database.Init();
            UpdateBalance();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var t = new Transaction
            {
                Amount = double.Parse(AmountBox.Text),
                Category = CategoryBox.Text,
                Type = ((System.Windows.Controls.ComboBoxItem)TypeBox.SelectedItem).Content.ToString(),
                Date = System.DateTime.Now
            };

            Database.Add(t);
            UpdateBalance();
        }

        private void UpdateBalance()
        {
            var data = Database.GetAll();
            BalanceText.Text = "Баланс: " + ReportService.Balance(data);
        }
    }
}