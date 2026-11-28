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

namespace _1var
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            AmountTextBox.TextChanged += OnInputChanged;
            RateTextBox.TextChanged += OnInputChanged;
            FeeTextBox.TextChanged += OnInputChanged;
        }

        private void OnInputChanged(object sender, RoutedEventArgs e)
        {
            Calculate();
        }

        private void Calculate()
        {
            ErrorTextBlock.Text = "";

            if (!decimal.TryParse(AmountTextBox.Text, out var amount) || amount < 0)
            { ErrorTextBlock.Text = "Сумма >= 0"; return; }

            if (!decimal.TryParse(RateTextBox.Text, out var rate) || rate <= 0)
            { ErrorTextBlock.Text = "Курс > 0"; return; }

            if (!decimal.TryParse(FeeTextBox.Text, out var fee) || fee < 0)
            { ErrorTextBlock.Text = "Комиссия >= 0"; return; }

            var gross = amount * rate;
            var feeAmount = gross * fee / 100m;
            FeeAmountTextBlock.Text = $"Комиссия: {feeAmount:N2} ";
            TotalTextBlock.Text = $"Итого: {gross - feeAmount:N2} ";
        }
    }
}