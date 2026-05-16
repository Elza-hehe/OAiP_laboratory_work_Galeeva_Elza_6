using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для SalaryWindow.xaml
    /// </summary>
    public partial class SalaryWindow : Window
    {
        public SalaryWindow()
        {
            InitializeComponent();
        }
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Foreground = Brushes.Black;
            ResultTextBlock.Text = "зарплата: ";

            if (!double.TryParse(FirstTextBox.Text, out double firstValue))
            {
                ShowError("ошибка, оклад должен быть вещественным числом!");
                return;
            }

            if (!int.TryParse(SecondTextBox.Text, out int secondValue))
            {
                ShowError("ошибка, отработанные дни должны быть целым числом!");
                return;
            }

            if (!int.TryParse(DaysInMonthTextBox.Text, out int daysInMonth))
            {
                ShowError("ошибка, количество дней в месяце должно быть целым числом!");
                return;
            }

            try
            {
                var salary = new Salary { First = firstValue, Second = secondValue };
                double result = salary.Summa(daysInMonth);
                ResultTextBlock.Foreground = Brushes.Green;
                ResultTextBlock.Text = $"зарплата: {result:F2} рублей";
            }
            catch (ArgumentException ex)
            {
                ShowError($"ошибка: {ex.Message}");
            }
        }
        private void ShowError(string message)
        {
            ResultTextBlock.Foreground = Brushes.Red;
            ResultTextBlock.Text = message;
        }

        public class Salary
        {
            private double first;
            private int second;

            public double First
            {
                get => first;
                set
                {
                    if (value <= 0)
                        throw new ArgumentException("оклад должен быть положительным числом!");
                    first = value;
                }
            }
            public int Second
            {
                get => second;
                set
                {
                    if (value <= 0)
                        throw new ArgumentException("количество отработанных дней должно быть положительным целым числом!");
                    second = value;
                }
            }
            public double Summa(int daysInMonth)
            {
                if (daysInMonth <= 0)
                    throw new ArgumentException("количество дней в месяце должно быть положительным!");
                if (second > daysInMonth)
                    throw new ArgumentException("отработанные дни не могут превышать количество дней в месяце!");
                return first / daysInMonth * second;
            }
        }
    }
}
