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

namespace _8var
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            CostTextBox.TextChanged += OnInputChanged;
            SaveTextBox.TextChanged += OnInputChanged;

            Calculate();
        }

        private void OnInputChanged(object sender, RoutedEventArgs e) => Calculate();

        private void Calculate()
        {
            ErrorTextBlock.Text = "";

            if (!decimal.TryParse(CostTextBox.Text, out var cost) || cost <= 0)
            { ErrorTextBlock.Text = "Стоимость > 0"; return; }
            if (!decimal.TryParse(SaveTextBox.Text, out var save) || save <= 0)
            { ErrorTextBlock.Text = "Экономия > 0"; return; }

            var months = Math.Ceiling((double)(cost / save));
            MonthsTextBlock.Text = $"Окупится за: {months:N0} мес.";
            YearsTextBlock.Text = $"Примерно {months / 12.0:N1} лет";
        }
    }
}
