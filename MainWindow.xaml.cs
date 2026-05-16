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

namespace lab6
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
        public void ClickEventsWindow(object sender, RoutedEventArgs e) => Open(new ЕventsWindow());
        public void ClickPalindromeWindow(object sender, RoutedEventArgs e) => Open(new PalindromeWindow());
        public void ClickArrayWindow(object sender, RoutedEventArgs e) => Open(new ArrayWindow());
        public void ClickMultiplicationWindow(object sender, RoutedEventArgs e) => Open(new MultiplicationWindow());
        public void ClickMatrixWindow(object sender, RoutedEventArgs e) => Open(new MatrixWindow());
        public void ClickSalaryWindow(object sender, RoutedEventArgs e) => Open(new SalaryWindow());
        public void Open(Window w)
        {
            w.Owner = this;
            w.Closed += (_, _) => Show();
            w.Show();
            Hide();
        }
    }
}