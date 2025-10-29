using System;

namespace ConsoleApp22
{
    class Program
    {
        static void Main()
        {
            uint rows, cols;
            // Ввод количества строк с проверкой
            while (true)
            {
                
                Console.Write("Введите количество строк (в начале), а потом столбцов: ");
                if (uint.TryParse(Console.ReadLine(), out rows) &&
                    (uint.TryParse(Console.ReadLine(), out cols)))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Некорректный ввод. буквами размер задать нельзя сорри");
                    Console.ReadKey();
                    Console.Clear();

                }
                
            }

            // сздаем и заполняем двумерного массива
            int[,] arr = new int[rows, cols];
            Random rndm = new Random();//создаем объект рандом для рандомной генерации
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    arr[i, j] = rndm.Next(-10, 10); // заполнение значениями от -10 до 9
                }
            }


            // вывод массива с цветовым выделением
            for (int i = 0; i < rows; i++)
            {
                // проверка наличия нуля в строке
                bool containsZero = false;//хорни информацию о том что содержит ли текущая строка нули или нет
                for (int j = 0; j < cols; j++)
                {
                    if (arr[i, j] == 0)//проверка ровно ли знаечение массива нулю, если да, то записывает и прерывается
                    {
                        containsZero = true;
                        break;
                    }
                }

                
                if (!containsZero)//проверяет содержание нулей, если нет то выводит желтым
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;// желти добри свет pwgood3
                }

                for (int j = 0; j < cols; j++)
                {
                    Console.Write(arr[i, j] + " ");
                }

                Console.ResetColor(); // сброс цвета консоли
                Console.WriteLine(); // ереход на новую строку
            }

            Console.ReadKey(); 
        }
    }
}