using System;
using System.Collections.Generic;
using System.Data;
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
    /// Логика взаимодействия для MatrixWindow.xaml
    /// </summary>
    public partial class MatrixWindow : Window
    {
        private Random rnd = new Random();
        public MatrixWindow()
        {
            InitializeComponent();
        }
        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";

            if (!int.TryParse(txtRows.Text, out int rows) || rows <= 0)
            {
                ErrorText.Text = "количество строк должно быть целым положительным числом!";
                return;
            }

            if (!int.TryParse(txtCols.Text, out int cols) || cols <= 0)
            {
                ErrorText.Text = "количество столбцов должно быть целым положительным числом!";
                return;
            }

            if (rows == cols)
            {
                ErrorText.Text = "матрица должна быть неквадратной!";
                return;
            }

            if (rows > 20 || cols > 20)
            {
                ErrorText.Text = "размеры матрицы не должны превышать 20 на 20!";
                return;
            }

            double[,] originalMatrix = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    originalMatrix[i, j] = rnd.NextDouble() * 20 - 10;

            dgOriginal.ItemsSource = ConvertMatrixToDataTable(originalMatrix).DefaultView;

            double[,] reflectedMatrix = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    reflectedMatrix[i, j] = originalMatrix[i, cols - 1 - j];

            dgReflected.ItemsSource = ConvertMatrixToDataTable(reflectedMatrix).DefaultView;
        }

        private DataTable ConvertMatrixToDataTable(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            DataTable dt = new DataTable();

            for (int j = 0; j < cols; j++)
                dt.Columns.Add($"C{j + 1}", typeof(double));

            for (int i = 0; i < rows; i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < cols; j++)
                    row[j] = matrix[i, j];
                dt.Rows.Add(row);
            }

            // C1 C2 C3
            // 1  2  3 - 0
            // 4  5  6
            // 7  8  9

            return dt;
        }

        private void DgOriginal_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.Column is DataGridTextColumn textColumn)
                textColumn.Binding.StringFormat = "F2";
        }

        private void DgReflected_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.Column is DataGridTextColumn textColumn)
                textColumn.Binding.StringFormat = "F2";
        }
    }
}