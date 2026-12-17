using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace summary
{
    internal class Program
    {
        static void Main(string[] args)
        {//ЧАСТЬ 1
            Box<int> numberBox = new Box<int>();
            numberBox.Put(4656);
            Box<string> stringBox = new Box<string>();
            stringBox.Put("Hello, World!");

            Console.WriteLine("число из коробки: " + numberBox.Get());
            Console.WriteLine("строка из коробки: " + stringBox.Get());

            Console.WriteLine("________________________________________________________");
            //ЧАСТЬ 2
            int num1 = 10;
            int num2 = 20;

            Utils.Swap(ref num1, ref num2);
            Console.WriteLine($"числа после Swap: {num1}, {num2}");

            string str1 = "Hello";
            string str2 = "World";

            Utils.Swap(ref str1, ref str2);
            Console.WriteLine($"строки после Swap: {str1}, {str2}");

            Console.WriteLine("________________________________________________________");
            //ЧАСТЬ 3
            Pair<int, string> pair = new Pair<int, string>(678, "hello");
            Console.WriteLine($"первое значение: {pair.First}, второе значение: {pair.Second}");
        }
    }

}

    class Box<T>  //ЧАСТЬ 1
{
        private T item;

        public void Put(T item)
        {
            this.item = item;
        }

        public T Get()
        {
            return item;
        }
    }

    class Utils  //ЧАСТЬ 2
{
        public static void Swap<T>(ref T a, ref T b)
        {
        T temp = a;
        a = b;
        b = temp;
        }
    }

    class Pair<T1, T2> //ЧАСТЬ 3
{
        public T1 First;
        public T2 Second;

        public Pair(T1 first, T2 second)
        {
            First = first;
            Second = second;
        }
    }

