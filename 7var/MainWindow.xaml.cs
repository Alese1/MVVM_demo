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

namespace _7var
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MonthlyTextBox.TextChanged += OnInputChanged;
            MonthsTextBox.TextChanged += OnInputChanged;
            UtilTextBox.TextChanged += OnInputChanged;

            Calculate();
        }

        private void OnInputChanged(object sender, RoutedEventArgs e) => Calculate();

        private void Calculate()
        {
            ErrorTextBlock.Text = "";

            if (!decimal.TryParse(MonthlyTextBox.Text, out var m) || m < 0)
            { ErrorTextBlock.Text = "Аренда >= 0"; return; }
            if (!int.TryParse(MonthsTextBox.Text, out var n) || n <= 0)
            { ErrorTextBlock.Text = "Месяцев > 0"; return; }
            if (!decimal.TryParse(UtilTextBox.Text, out var u) || u < 0)
            { ErrorTextBlock.Text = "Коммуналка >= 0"; return; }

            var rent = m * n;
            RentTextBlock.Text = $"Аренда: {rent:N2}";
            TotalTextBlock.Text = $"Итого: {rent + u * n:N2}";
        }
    }
}
