using System.Windows;
using System.Windows.Controls;

namespace ExpenseIt
{
    public partial class ExpenseItHome : Page
    {
        public ExpenseItHome()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Przekazanie wybranej osoby jako źródło danych
            var selected = this.peopleListBox.SelectedItem;
            ExpenseReportPage expenseReportPage = new ExpenseReportPage(selected);
            this.NavigationService.Navigate(expenseReportPage);
        }
    }
}
