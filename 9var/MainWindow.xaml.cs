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

namespace _9var
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DistanceTextBox.TextChanged += OnInputChanged;
            BaseTextBox.TextChanged += OnInputChanged;
            PerKmTextBox.TextChanged += OnInputChanged;

            Calculate();
        }

        private void OnInputChanged(object sender, RoutedEventArgs e) => Calculate();

        private void Calculate()
        {
            ErrorTextBlock.Text = "";

            if (!decimal.TryParse(DistanceTextBox.Text, out var d) || d < 0)
            { ErrorTextBlock.Text = "Расстояние >= 0"; return; }
            if (!decimal.TryParse(BaseTextBox.Text, out var b) || b < 0)
            { ErrorTextBlock.Text = "Подача >= 0"; return; }
            if (!decimal.TryParse(PerKmTextBox.Text, out var perKm) || perKm < 0)
            { ErrorTextBlock.Text = "Цена/км >= 0"; return; }

            var ride = d * perKm;
            RideTextBlock.Text = $"Поездка: {ride:N2}";
            TotalTextBlock.Text = $"Итого: {ride + b:N2}";
        }
    }
}
