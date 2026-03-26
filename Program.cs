//using System;


//    class Calculator
//{
//    static void Main()
//    {
//        Console.WriteLine("Enter first number: ");
//        double num1 = Convert.ToDouble(Console.ReadLine());

//        Console.WriteLine("Enter second number: ");
//        double num2 = Convert.ToDouble(Console.ReadLine());

//        Console.Write("Enter an operator (+,-,*,/):");

//        double result=0;


//        char op = Convert.ToChar(Console.ReadLine());

//        switch (op)
//        {
//            case '+':
//                Console.WriteLine("Result: " + (num1 + num2));
//                break;

//          case '-':
//                Console.WriteLine("Result: " + (num1 - num2));
//                break;

//            case '*':
//                Console.WriteLine("Result: " + (num1 * num2));
//                break;

//            case '/':
//                Console.WriteLine("Result: " + (num1 / num2));
//                break;


//            default:
//                Console.WriteLine("Invalid operator");
//                break;

//        }
//    }
//}
//
//using System;
//    class div
//    {
//        static void Main() {
//        Console.WriteLine("enter the number 1");
//        int num1 = Convert.ToInt32(Console.ReadLine());

//        Console.WriteLine("enter the number 2");
//   int num2 = Convert.ToInt32(Console.ReadLine());


//        if (num2 == 0)
//            {
//                Console.WriteLine("Error: Cannot divide by zero!");
//            }
//            else
//            {
//                int result = num1 / num2;
//            Console.WriteLine("Result: " + result);
//        }
//        }
//    }

//using System;

//class Calculator
//{
//    static void Main()


//    {
//        do
//        {
//            Console.WriteLine("Enter first number: ");
//            double num1 = Convert.ToDouble(Console.ReadLine());

//            Console.WriteLine("Enter second number: ");
//            double num2 = Convert.ToDouble(Console.ReadLine());

//            Console.Write("Enter an operator (+,-,*,/):");




//            char op = Convert.ToChar(Console.ReadLine());

//            switch (op)
//            {
//                case '+':
//                    Console.WriteLine("Result: " + (num1 + num2));
//                    break;

//                case '-':
//                    Console.WriteLine("Result: " + (num1 - num2));
//                    break;

//                case '*':
//                    Console.WriteLine("Result: " + (num1 * num2));
//                    break;

//                case '/':
//                    Console.WriteLine("Result: " + (num1 / num2));
//                    break;


//                default:
//                    Console.WriteLine("Invalid operator");
//                    break;

//            }

//            Console.Write("turn of calculator? (yes/no): ");
//            string choice = Console.ReadLine().ToLower();
//            if (choice == "no")
//            {
//                break;
//            }


//        } while (true);

//    }
//}

///METHODS



//using System;
//class Program
//{
//    static void Main()
//    {
//        static  int Add(int a,int b)
//        {
//            return a + b;
//        }
//        int sum = add(5, 3);
//        Console.WriteLine(sum);
//    }
//}

//using System;
//class Program
//{
//    static void Main()
//    {
//        static int Multiply(int a, int b) => a * b;

//        int sum = Multiply(5, 3);

//        Console.WriteLine(sum);
//    }
//}

//ref out params

//using System;
//class Program
//{
//    static void DoubleValue(ref int number)
//    {
//        number *= 2;
//    }
//    static void Main()
//    {

//        int val = 5;
//        DoubleValue(ref val);
//        Console.WriteLine(val);
//    }
//}








/////ARRAY




//using System;
//class Program
//{
//    static void Main()
//    {
//        //int[] marks = { 75, 76, 75, 78, 80 };
//        //Console.WriteLine("Marks:");
//        //foreach (int mark in marks)
//        //{
//        //    Console.WriteLine(mark);
//        //}


//        //int[] scores = new int[5];

//        int[] marks = { 75, 76, 75, 78, 80 };

//        Console.WriteLine("marks");
//        for (int i = 0; i< marks.Length; i++)
//        {
//            Console.Write(marks[i]+ ",");
//        }
//    }
//}


//using System;
//using System.Collections.Generic;

//class Program
//{
//    static void Main()
//    {
//        List<string> names = new List<string>();
//        names.Add("hashim");
//        names.Insert(0, "zara");
//        bool has = names.Contains("Alice");

//        foreach (string name in names)
//        {
//            Console.WriteLine(name);
//        }
//        //Console.WriteLine(has);


//        Dictionary<string, int> ages = new()
//        {
//            ["alice"] = 30,
//            ["bob"] = 25
//        };

 
//        if (ages.TryGetValue("alice", out int a))
//        {
//            Console.WriteLine(a);
//        }

//    }
//}