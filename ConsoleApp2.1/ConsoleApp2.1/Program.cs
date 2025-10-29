using System;

namespace twoOne
{
    class Program
    {
        static void Main(string[] args)
        {
            int size;
            while (true)//проверка на вводнимые числа
            {
                Console.Write("Введите размер массива (рандом чисел от 0 до 99): ");
                if (int.TryParse(Console.ReadLine(), out size) && size > 0)
                {
                    break; // уходим если неправильно
                }
                else
                {
                    Console.WriteLine("Некорректный ввод. Пожалуйста, введите целое положительное число.");
                    Console.ReadKey();
                    Console.Clear();//мне так нравится чистить консоль...
                }
            }
                       
            int[] massiv = generran(size);

            Console.WriteLine("Исходный массив:");
            print(massiv);//выводим в целом ммасив чтобы пользователь видел


            int chislo;
            while (true)//та же история, только теперь ну ограничаем пользователя да
            {
                Console.Write("Введите число, которым хотите дополнить массив: ");
                if (int.TryParse(Console.ReadLine(), out chislo))
                {
                    break; // Выходим из цикла, если ввод корректный
                }
                else
                {

                    Console.WriteLine("Некорректный ввод. Пожалуйста, введите целое число.");
                    Console.ReadKey();
                    
                }
            }

                 massiv = inmassive(massiv, chislo);//вызываю функцию, в неё уходит массив и введеное число

            Console.WriteLine("Массив после вставки:");
            print(massiv);//выводит уже новый массив в свет
            Console.ReadLine();
            
        }
        static int[] generran(int size)
        {
            Random random = new Random();
            int[] array = new int[size];//создает массив размера который указвыал польщователь

            for (int i = 0; i < size; i++)
            {
                // генерируем случайное число от 0 до 99
                array[i] = random.Next(100);
            }

            Array.Sort(array);// сортирует по возрастанию
            
            return array;
        }

        static int[] inmassive(int[] array, int number)//функция создается для 
        {
            int[] newa = new int[array.Length + 1];//новый массив с размером на один больше от веденного дабы в него вошло веденное пользователем число
            int index = 0;

            // находим позицию для добавления числа в массив
            while (index < array.Length && array[index] < number)
            {
                newa[index] = array[index];//это кпориует из исходного в новый с соотвестувющей ему позицией
                index++;//переход к следующему числу
                          
            }

            // добаляем число
            newa[index] = number;
            index++;//переход на следующе

            // и дальше копируем оставшуюся часть массива на свое место
            while (index < newa.Length)
            {
                newa[index] = array[index - 1];
                index++;
            }

            return newa;
        }

        static void print(int[] array)//статическая функция создается
        {
            foreach (int num in array) //перебираю весь массив чтобы выводилось с пробелами (без него вообще ниче не выведет)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
        }
    }
}
