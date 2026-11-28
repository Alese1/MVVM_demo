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

namespace _5var
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            BillTextBox.TextChanged += OnInputChanged;
            TipTextBox.TextChanged += OnInputChanged;
            PeopleTextBox.TextChanged += OnInputChanged;

            Calculate();
        }

        private void OnInputChanged(object sender, RoutedEventArgs e) => Calculate();

        private void Calculate()
        {
            ErrorTextBlock.Text = "";

            if (!decimal.TryParse(BillTextBox.Text, out var b) || b < 0)
            { ErrorTextBlock.Text = "Счёт >= 0"; return; }
            if (!decimal.TryParse(TipTextBox.Text, out var t) || t < 0)
            { ErrorTextBlock.Text = "Чаевые >= 0"; return; }
            if (!int.TryParse(PeopleTextBox.Text, out var p) || p <= 0)
            { ErrorTextBlock.Text = "Человек > 0"; return; }

            var tip = b * t / 100m;
            TipAmountTextBlock.Text = $"Чаевые: {tip:N2}";
            PerPersonTextBlock.Text = $"С каждого: {(b + tip) / p:N2}";
        }
    }
}