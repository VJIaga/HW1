using System;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace Lesson1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(aTextBox.Text, out double a) ||
                !double.TryParse(bTextBox.Text, out double b) ||
                !double.TryParse(cTextBox.Text, out double c))
            {
                resultTextBlock.Text = "Ошибка: Введите корректные числовые значения для a, b и c.";
                resultTextBlock.Foreground = Brushes.Red;
                return;
            }

            if (a == 0)
            {
                resultTextBlock.Text = "Ошибка: Коэффициент 'a' не может быть равен нулю. Это не квадратное уравнение.";
                resultTextBlock.Foreground = Brushes.Red;
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Уравнение: {a}x² + ({b})x + ({c}) = 0");
            sb.AppendLine();

            double D = (b * b) - (4 * a * c);
            sb.AppendLine($"1. Вычисляем дискриминант D = b² - 4ac:");
            sb.AppendLine($"   D = ({b})² - 4 * ({a}) * ({c}) = {D}");
            sb.AppendLine();

            if (D > 0)
            {
                sb.AppendLine("2. D > 0, значит уравнение имеет два действительных корня.");
                double sqrtD = Math.Sqrt(D);
                double x1 = (-b + sqrtD) / (2 * a);
                double x2 = (-b - sqrtD) / (2 * a);

                sb.AppendLine($"   x1 = (-b + √D) / 2a = (-({b}) + {sqrtD:F2}) / (2 * {a}) = {x1:F2}");
                sb.AppendLine($"   x2 = (-b - √D) / 2a = (-({b}) - {sqrtD:F2}) / (2 * {a}) = {x2:F2}");
            }
            else if (D == 0)
            {
                sb.AppendLine("2. D = 0, значит уравнение имеет один действительный корень (два совпадающих).");
                double x = -b / (2 * a);
                sb.AppendLine($"   x = -b / 2a = -({b}) / (2 * {a}) = {x:F2}");
            }
            else
            {
                sb.AppendLine("2. D < 0, значит уравнение не имеет действительных корней (корни комплексные).");
            }

            resultTextBlock.Text = sb.ToString();
            resultTextBlock.Foreground = Brushes.DarkGreen;
        }

        private void CheckAnswers_Click(object sender, RoutedEventArgs e)
        {
            int score = 0;
            StringBuilder quizResult = new StringBuilder();

            if (cbQuestion1.IsChecked == true) score++;
            if (cbQuestion2.IsChecked == true) score++;
            if (cbQuestion3.IsChecked == true) score++;
            if (cbQuestion4.IsChecked == true) score--;
            if (cbQuestion5.IsChecked == true) score++;

            if (score < 0) score = 0;

            quizResult.Append($"Вы набрали {score} из 4 возможных баллов.");

            if (score == 4)
                quizResult.Append("\nОтлично! Вы настоящий гурман.");
            else if (score >= 2)
                quizResult.Append("\nНеплохо, но есть куда расти.");
            else
                quizResult.Append("\nСтоит подтянуть знания в кулинарии.");

            quizResultTextBlock.Text = quizResult.ToString();
        }
    }
}