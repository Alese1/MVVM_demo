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

namespace _2var
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            PrincipalTextBox.TextChanged += OnInputChanged;
            RateTextBox.TextChanged += OnInputChanged;
            MonthsTextBox.TextChanged += OnInputChanged;
        }
        private void OnInputChanged(object sender, RoutedEventArgs e) => Calculate();

        private void Calculate()
        {
            ErrorTextBlock.Text = "";

            if (!decimal.TryParse(PrincipalTextBox.Text, out var p) || p <= 0)
            { ErrorTextBlock.Text = "Сумма > 0"; return; }
            if (!decimal.TryParse(RateTextBox.Text, out var r) || r < 0)
            { ErrorTextBlock.Text = "Ставка >= 0"; return; }
            if (!int.TryParse(MonthsTextBox.Text, out var n) || n <= 0)
            { ErrorTextBlock.Text = "Срок > 0"; return; }

            var m = r / 100m / 12m;
            decimal pay;
            if (m == 0) pay = p / n;
            else
            {
                var pow = (decimal)Math.Pow((double)(1 + m), n);
                pay = p * m * pow / (pow - 1);
            }
            MonthlyTextBlock.Text = $"Платёж/мес: {pay:N2}";
            OverpayTextBlock.Text = $"Переплата: {pay * n - p:N2}";
        }
    }
}