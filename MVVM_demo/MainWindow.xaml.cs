using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MVVM_demo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void PriceTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            Calculate();
        }

        private void DiscountTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            Calculate();
        }

        private void IncludeNDSCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            Calculate();
        }

        private void IncludeNDSCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            Calculate();
        }

        private void Calculate()
        {
            if (!decimal.TryParse(PriceTextBox.Text, out var price) ||
                !decimal.TryParse(DiscountTextBox.Text, out var discount))
            {
                FinalPriceTextBlock.Text = "Ошибка ввода";
                return;
            }
            // - скидка
            var discounted = price * (1 - discount / 100m);
            //20% НДС
            var withVat = IncludeNDSCheckBox.IsChecked == true ? discounted * 1.2m : discounted;
            FinalPriceTextBlock.Text = $"{withVat:f2} рублей";
        }
    }
}