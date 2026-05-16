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
    /// Логика взаимодействия для MultiplicationWindow.xaml
    /// </summary>
    public partial class MultiplicationWindow : Window
    {
        private Random _random = new Random();
        private int _currentQuestionIndex; 
        private int _correctAnswers;          
        private int _num1, _num2, _correctAnswer;

        public MultiplicationWindow()
        {
            InitializeComponent();
            ResetTest(); 
        }
        private void GenerateQuestion()
        {
            _num1 = _random.Next(1, 10);
            _num2 = _random.Next(1, 10);
            _correctAnswer = _num1 * _num2;
            QuestionTextBlock.Text = $"{_num1} * {_num2} = ?";
            UpdateInfo();
            ClearError(); 
        }

        private void UpdateInfo()
        {
            InfoTextBlock.Text = $"вопрос {_currentQuestionIndex + 1} из 10. правильных: {_correctAnswers}";
        }

        private void ClearError()
        {
            ErrorTextBlock.Text = "";
        }

        private void ResetTest()
        {
            _currentQuestionIndex = 0;
            _correctAnswers = 0;
            GenerateQuestion();    
            AnswerTextBox.Clear();
            AnswerTextBox.IsEnabled = true;
            CheckButton.IsEnabled = true;
            NewTestButton.Visibility = Visibility.Collapsed;
            AnswerTextBox.Focus();
        }
        private string GetGrade(int correctCount)
        {
            if (correctCount == 10) return "отлично!";
            if (correctCount >= 8) return "хорошо!";
            if (correctCount >= 6) return "удовлетворительно.";
            return "неудовлетворительно.";
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentQuestionIndex >= 10) return;

            if (!int.TryParse(AnswerTextBox.Text, out int userAnswer))
            {
                ErrorTextBlock.Text = "пожалуйста, введите целое число!";
                return;
            }
            ClearError();

            if (userAnswer == _correctAnswer)
            {
                _correctAnswers++;
            }

            _currentQuestionIndex++;

            if (_currentQuestionIndex == 10)
            {
                string grade = GetGrade(_correctAnswers);
                InfoTextBlock.Text = $"тест завершён! правильных ответов: {_correctAnswers} из 10.\nоценка: {grade}";
                AnswerTextBox.IsEnabled = false;
                CheckButton.IsEnabled = false;
                NewTestButton.Visibility = Visibility.Visible;
            }
            else
            {
                GenerateQuestion();
                AnswerTextBox.Clear();
                AnswerTextBox.Focus();
            }
        }
        private void NewTestButton_Click(object sender, RoutedEventArgs e)
        {
            ResetTest();
        }
    }
}
