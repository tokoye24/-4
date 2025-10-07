using System.Security.Cryptography.X509Certificates;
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

namespace Практическая_работа__4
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
        

        private void About_click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Разработать класс Triad (тройка чисел). Определить методы сложения триады с числом,\r\n умножения каждого элемента триады на число, проверки каждого элемента триады на равенство с числом.\r\n Создать перегруженный метод для сложения элементов одной триады с другой триадой.\r\n Бадайкин Артём ИСП-31 1.10.2025");
        }

        private void Exit_click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Generic1_click(object sender, RoutedEventArgs e)
        {
            Random rand = new Random();
            int value1, value2, value3;
            value1 = rand.Next(0,100);
            value2 = rand.Next(0,100);
            value3 = rand.Next(0,100);
            first_tb.Text = Convert.ToString(value1);
            second_tb.Text = Convert.ToString(value2);
            third_tb.Text = Convert.ToString(value3);
        }

        private void Generic2_click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            int value1, value2, value3;
            value1 = random.Next(0,100);
            value2 = random.Next(0,100);
            value3 = random.Next(0,100);
            fvalue_tb.Text = Convert.ToString(value1);
            svalue_tb.Text = Convert.ToString(value2);
            tvalue_tb.Text = Convert.ToString(value3);
        }

        private void GenericNumber_click(object sender, RoutedEventArgs e)
        {
            Random randomValue = new Random();
            int value = randomValue.Next(0,100);
            value_tb.Text = Convert.ToString(value);
        }

        private void Sum_click(object sender, RoutedEventArgs e)
        {
            bool f1, f2, f3, fV;
            int firstNumber, secondNumber, thirdNumber, Number;
            f1 = Int32.TryParse(first_tb.Text, out firstNumber);
            f2 = Int32.TryParse(second_tb.Text,out secondNumber);
            f3 = Int32.TryParse(third_tb.Text, out thirdNumber);
            fV = Int32.TryParse(value_tb.Text, out Number);
            if (f1 == true && f2 == true && f3 == true && fV == true)
            {
                Triad triad = new Triad(firstNumber, secondNumber, thirdNumber);
                triad.Sumary(Number, out int fSum, out int sSum, out int tSum);
                fRez_tb.Text = fSum.ToString();
                sRez_tb.Text = sSum.ToString();
                tRez_tb.Text = tSum.ToString();
            }
            else MessageBox.Show("Некорректные значения");
        }

        private void Clear_click(object sender, RoutedEventArgs e)
        {
            first_tb.Clear(); second_tb.Clear(); third_tb.Clear();
            value_tb.Clear();
            fvalue_tb.Clear(); svalue_tb.Clear(); tvalue_tb.Clear();
            fRez_tb.Clear(); sRez_tb.Clear(); tRez_tb.Clear();
        }

        private void Multipl_click(object sender, RoutedEventArgs e)
        {
            bool f1, f2, f3, fV;
            int firstNumber, secondNumber, thirdNumber, Number;
            f1 = Int32.TryParse(first_tb.Text, out firstNumber);
            f2 = Int32.TryParse(second_tb.Text, out secondNumber);
            f3 = Int32.TryParse(third_tb.Text, out thirdNumber);
            fV = Int32.TryParse(value_tb.Text, out Number);
            if (f1 == true && f2 == true && f3 == true && fV == true)
            {
                Triad triad = new Triad(firstNumber, secondNumber, thirdNumber);
                triad.Multiplication(Number, out int firstMultipl, out int secondMultipl, out int thirdMultipl);
                fRez_tb.Text = firstMultipl.ToString();
                sRez_tb.Text = secondMultipl.ToString();
                tRez_tb.Text = thirdMultipl.ToString();
            }
            else MessageBox.Show("Некорректные значения");
        }

        private void Compare_click(object sender, RoutedEventArgs e)
        {
            bool f1, f2, f3, fV;
            int firstNumber, secondNumber, thirdNumber, Number;
            f1 = Int32.TryParse(first_tb.Text, out firstNumber);
            f2 = Int32.TryParse(second_tb.Text, out secondNumber);
            f3 = Int32.TryParse(third_tb.Text, out thirdNumber);
            fV = Int32.TryParse(value_tb.Text, out Number);
            if (f1 == true && f2 == true && f3 == true && fV == true)
            {
                Triad triad = new Triad(firstNumber, secondNumber, thirdNumber);
                triad.Compare(Number, out bool firstBool, out bool secondBool, out bool thirdBool);
                fRez_tb.Text = firstBool.ToString();
                sRez_tb.Text = secondBool.ToString();
                tRez_tb.Text = thirdBool.ToString();
            }
            else MessageBox.Show("Введены неверные значения сравнения");
        }

        private void TriadSum_click(object sender, RoutedEventArgs e)
        {
            bool f1, f2, f3, func1, func2, func3;
            int firstNumber, secondNumber, thirdNumber, firstValue, secondValue, thirdValue;
            f1 = Int32.TryParse(first_tb.Text, out firstNumber);
            f2 = Int32.TryParse(second_tb.Text, out secondNumber);
            f3 = Int32.TryParse(third_tb.Text, out thirdNumber);
            func1 = Int32.TryParse(fvalue_tb.Text, out firstValue);
            func2 = Int32.TryParse(svalue_tb.Text, out secondValue);
            func3 = Int32.TryParse(tvalue_tb.Text, out thirdValue);
            if (f1 == true && f2 == true && f3 == true && func1 == true && func2 == true && func3 == true)
            {
                Triad triad1 = new Triad(firstNumber, secondNumber, thirdNumber);
                Triad triad2 = new Triad(firstValue, secondValue, thirdValue);
                triad1.Sumary(triad2, out int Sum1, out int Sum2, out int Sum3);
                fRez_tb.Text = Sum1.ToString();
                sRez_tb.Text = Sum2.ToString();
                tRez_tb.Text = Sum3.ToString();
            }
            else MessageBox.Show("Некорректные значения одной из триад");
        }
    }
}