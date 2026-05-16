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
    /// Логика взаимодействия для PalindromeWindow.xaml
    /// </summary>
    public partial class PalindromeWindow : Window
    {
        public PalindromeWindow()
        {
            InitializeComponent();
        }
        private void FindButton_Click(object sender, RoutedEventArgs e)
        {
            ResultListBox.Items.Clear();
            StatusTextBlock.Text = "";

            string input = InputTextBox.Text.Trim();
            if (!long.TryParse(input, out long N))
            {
                N = 0;
            }
            int count = 0;
            for (int i = 1; i < N; i++)
            {
                if (IsPalindrome(i))
                {
                    ResultListBox.Items.Add(i);
                    count++;
                }
            }
        }
        private bool IsPalindrome(int number)
        {
            string str = number.ToString();
            int len = str.Length;
            for (int i = 0; i < len / 2; i++)
            {
                if (str[i] != str[len - 1 - i])
                    return false;
            }
            return true;
        }
    }
}