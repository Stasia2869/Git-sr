//version 1.0.0
using System;
   class App {
       static void Main() {
         Console.WriteLine("Калькулятор v2.0-FINAL"); 
          Console.Write("Введите первое число: "); 
          double a = double.Parse(Console.ReadLine());
          Console.Write("Введите операцию (=б - *): "); 
          string op = Console.ReadLine();
          Console.Write("Введите второе число: "); 
          double b = double.Parse(Console.ReadLine());

          double result = 0;
          if (op == "+") result = a + b;
          else if (op == "-") result = a - b;
          else if (op == "*") result = a * b;
          else
        {
            Console.WriteLine("Неизвестная операция");
            return;
        }
        Console.WriteLine("Результат: " + result);


    
   }
   }