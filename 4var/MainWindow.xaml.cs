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

namespace _4var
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
            ConsumptionTextBox.TextChanged += OnInputChanged;
            PriceTextBox.TextChanged += OnInputChanged;

            Calculate();
        }

        private void OnInputChanged(object sender, RoutedEventArgs e) => Calculate();

        private void Calculate()
        {
            ErrorTextBlock.Text = "";

            if (!decimal.TryParse(DistanceTextBox.Text, out var d) || d <= 0)
            { ErrorTextBlock.Text = "Расстояние > 0"; return; }
            if (!decimal.TryParse(ConsumptionTextBox.Text, out var c) || c <= 0)
            { ErrorTextBlock.Text = "Расход > 0"; return; }
            if (!decimal.TryParse(PriceTextBox.Text, out var p) || p < 0)
            { ErrorTextBlock.Text = "Цена >= 0"; return; }

            var liters = d * c / 100m;
            LitersTextBlock.Text = $"Нужно литров: {liters:N2}";
            CostTextBlock.Text = $"Стоимость: {liters * p:N2} ";
        }
    }
}