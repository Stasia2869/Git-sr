//version 1.0.0
using System;
   class App {
       static void Main() {
         Console.WriteLine("Калькулятор v2.0-GITHUB"); 

           int result=Subtract(40, 12);
           Console.WriteLine("Разность: " + result);
       }
       static int Subtract(int a, int b)
    {
        return a - b;
    }
   }
