using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практическая_работа__4
{
    /// <summary>
    /// Разработать класс Triad (тройка чисел). Определить методы сложения триады с числом,
    /// умножения каждого элемента триады на число, проверки каждого элемента триады на равенство с числом.
    /// Создать перегруженный метод для сложения элементов одной триады с другой триадой.
    /// </summary>
    class Triad
    {
        public int First { get; set; }
        public int Second { get; set; }
        public int Third { get; set; }
        /// <summary>
        /// Параметризированный конструктор для класса Triad
        /// </summary>
        /// <param name="initFirst">Значение первого числа триады</param>
        /// <param name="initSecond">Значение второго числа триады</param>
        /// <param name="initThird">Значение третьего числа триады</param>
        public Triad(int initFirst, int initSecond, int initThird)
        {
            First = initFirst;
            Second = initSecond;
            Third = initThird;
        }
        /// <summary>
        /// Сложение каждого элемента триады с числом
        /// </summary>
        /// <param name="value">Заданное число</param>
        /// <param name="firstSum">Сумма первого элемента триады с числом</param>
        /// <param name="secondSum">Сумма второго элемента триады с числом</param>
        /// <param name="thirdSum">Сумма третьего элемента триады с числом</param>
        public void Sumary(int value, out int firstSum, out int secondSum, out int thirdSum)
        {
            firstSum = 0; secondSum = 0; thirdSum = 0;
            firstSum = First + value;
            secondSum = Second + value;
            thirdSum = Third + value;
        }
        /// <summary>
        /// Произведение каждого элемента триады и числа
        /// </summary>
        /// <param name="value">Заданное число</param>
        /// <param name="firstMultipl">Произведение первого элемента и заданного числа</param>
        /// <param name="secondMultipl">Произведение второго элемента и заданного числа</param>
        /// <param name="thirdMultipl">Произведение третьего элемента и заданного числа</param>
        public void Multiplication(int value, out int firstMultipl, out int secondMultipl, out int thirdMultipl)
        {
            firstMultipl = 0; secondMultipl = 0; thirdMultipl = 0;
            firstMultipl = First * value;
            secondMultipl = Second * value;
            thirdMultipl = Third * value;
        }
        /// <summary>
        /// Сравнение каждого элемента триады с числом
        /// </summary>
        /// <param name="value">Заданное число</param>
        /// <param name="firstComp">Результат сравнения первого элемента триады и заданного числа</param>
        /// <param name="secondComp">Результат сравнения второго элемента триады и заданного числа</param>
        /// <param name="thirdComp">Результат сравнения третьего элемента триады и заданного числа</param>
        public void Compare(int value, out bool firstComp, out bool secondComp, out bool thirdComp)
        {
            if (First == value) firstComp = true;
            else firstComp = false;
            if (Second == value) secondComp = true;
            else secondComp = false;
            if (Third == value) thirdComp = true;
            else thirdComp = false;
        }
        /// <summary>
        /// Перегрузка метода Sumary для сложения каждого элемента первой триады с каждым числом второй триады
        /// </summary>
        /// <param name="fvalue">Первый элемент второй триады</param>
        /// <param name="svalue">Второй элемент второй триады</param>
        /// <param name="tvalue">Третий элемент второй триады</param>
        /// <param name="firstSum">Сумма первых элементов триад</param>
        /// <param name="secondSum">Сумма вторых элементов триад</param>
        /// <param name="thirdSum">Сумма третьих элементов триад</param>
        public void Sumary(Triad tr, out int firstSum, out int secondSum, out int thirdSum)
        {
            firstSum = 0; secondSum = 0; thirdSum = 0;
            firstSum = First + Convert.ToInt32(tr.First);
            secondSum = Second + Convert.ToInt32(tr.Second);
            thirdSum = Third + Convert.ToInt32(tr.Third);
        }
    }
}
