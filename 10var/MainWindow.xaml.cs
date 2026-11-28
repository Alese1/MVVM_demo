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

namespace _10var
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            SizeTextBox.TextChanged += OnInputChanged;
            SpeedTextBox.TextChanged += OnInputChanged;

            Calculate();
        }

        private void OnInputChanged(object sender, RoutedEventArgs e) => Calculate();

        private void Calculate()
        {
            ErrorTextBlock.Text = "";

            if (!decimal.TryParse(SizeTextBox.Text, out var size) || size <= 0)
            { ErrorTextBlock.Text = "Размер > 0"; return; }
            if (!decimal.TryParse(SpeedTextBox.Text, out var speed) || speed <= 0)
            { ErrorTextBlock.Text = "Скорость > 0"; return; }

            var seconds = size * 8 / speed;
            SecondsTextBlock.Text = $"Время: {seconds:N2} с";
            var total = (int)seconds;
            FormattedTextBlock.Text = $"Время: {total / 60} мин {total % 60} с";
        }
    }
}