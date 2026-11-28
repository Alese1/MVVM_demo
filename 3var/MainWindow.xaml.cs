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

namespace _3var
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            GrossTextBox.TextChanged += OnInputChanged;
            NdflTextBox.TextChanged += OnInputChanged;

            Calculate();
        }

        private void OnInputChanged(object sender, RoutedEventArgs e) => Calculate();

        private void Calculate()
        {
            ErrorTextBlock.Text = "";

            if (!decimal.TryParse(GrossTextBox.Text, out var g) || g < 0)
            { ErrorTextBlock.Text = "Оклад >= 0"; return; }
            if (!decimal.TryParse(NdflTextBox.Text, out var n) || n < 0 || n > 100)
            { ErrorTextBlock.Text = "НДФЛ 0..100"; return; }

            var tax = g * n / 100m;
            NdflAmountTextBlock.Text = $"НДФЛ: {tax:N2}";
            NetTextBlock.Text = $"На руки: {g - tax:N2}";
        }
    }
}