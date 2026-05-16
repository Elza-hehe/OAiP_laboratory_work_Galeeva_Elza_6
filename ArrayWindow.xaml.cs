using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace lab6
{
    /// <summary>
    /// Логика взаимодействия для ArrayWindow.xaml
    /// </summary>
    public partial class ArrayWindow : Window
    {
        public ArrayWindow()
        {
            InitializeComponent();
        }
        private void CountButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";
            string input = ArrayInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                ErrorText.Text = "ошибка, введите элементы массива!";
                return;
            }

            string[] parts = input.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            List<double> numbers = new List<double>();

            foreach (string part in parts)
            {
                string trimmed = part.Trim();

                if (double.TryParse(trimmed,
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out double num))
                {
                    numbers.Add(num);
                }
                else
                {
                    ErrorText.Text = $"ошибка, некорректное число {trimmed}, используйте точку для дробной части!";
                    return;
                }

            }
            int positive = 0, negative = 0, zero = 0;
            foreach (double num in numbers)
            {
                if (num > 0)
                    positive++;
                else if (num < 0)
                    negative++;
                else
                    zero++;
            }
            PositiveCount.Text = $"положительные: {positive}";
            NegativeCount.Text = $"отрицательные: {negative}";
            ZeroCount.Text = $"нулевые: {zero}";
        }
    }
}

































