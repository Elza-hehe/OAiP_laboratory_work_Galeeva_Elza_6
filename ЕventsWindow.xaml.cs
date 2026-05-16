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
    /// Логика взаимодействия для ЕventsWindow.xaml
    /// </summary>
    public partial class ЕventsWindow : Window
    {
        public ЕventsWindow()
        {
            InitializeComponent();
        }
        private void CheckAgeButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(AgeInput.Text))
            {
                AgeResult.Text = "ошибка, поле возраста не может быть пустым!";
                return;
            }
            if (!long.TryParse(AgeInput.Text.Trim(), out long age))
            {
                AgeResult.Text = "ошибка, введите целое число!";
                return;
            }
            if (age <= 0)
            {
                AgeResult.Text = "ошибка, возраст должен быть положительным числом!";
                return;
            }

            var eligible = new List<string>();
            var notEligible = new List<string>();

            if (MoviePG12.IsChecked == true)
            {
                if (age >= 12) eligible.Add("вы можете пойти на фильм Шерлок!");
                else notEligible.Add("вы не можете посмотреть фильм Шерлок, требуется 12+");
            }
            if (MovieG.IsChecked == true)
            {
                if (age >= 16) eligible.Add("вы можете пойти на Гарри Поттера!");
                else notEligible.Add("вы не можете посмотреть Гарри Поттера последнюю часть, требуется 16+");
            }
            if (Vote.IsChecked == true)
            {
                if (age >= 18) eligible.Add("вы можете голосовать!");
                else notEligible.Add("вы не можете голосовать, требуется 18+");
            }
            if (Drive.IsChecked == true)
            {
                if (age >= 18) eligible.Add("вы можете водить!");
                else notEligible.Add("вы не можете водить, требуется 18+");
            }
            if (Casino.IsChecked == true)
            {
                if (age >= 21) eligible.Add("вы можете пойти в депутаты!");
                else notEligible.Add("вы не можете пойти в депутаты, требуется 21+");
            }
            if (MoviePG12.IsChecked == false && MovieG.IsChecked == false &&
                Vote.IsChecked == false && Drive.IsChecked == false && Casino.IsChecked == false)
            {
                AgeResult.Text = "вы не выбрали ни одного мероприятия!";
                return;
            }

            string result = "";
            if (eligible.Count > 0)
                result += "доступно:\n• " + string.Join("\n• ", eligible) + "\n";
            if (notEligible.Count > 0)
                result += "\nнедоступно:\n• " + string.Join("\n• ", notEligible);

            AgeResult.Text = result;
        }
    }
}
