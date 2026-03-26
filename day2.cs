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


//using System;
//class Program
//{
//	static bool TryDivide(int a, int b, out double result)
//	{
//		if (b == 0)
//		{
//			result = 0;
//			return false;
//		}

//	result = (double)a / b;
//	return true;
//}

//	static void Main()
//	{
//	int a = 0;
//	int b = 2;
//	double result;

//	bool sucess = TryDivide(a, b, out result);

//	if (sucess)
//	{
//		Console.WriteLine("Result :" + result);

//	}
//	else
//	{
//		Console.WriteLine("cant divde by zero");

//	}
//}


//using System;
//class Program
//{
//	static int Sum(params int[] numbers)
//	{
//		int total = 0;
//		foreach (int number in numbers)
//		{
//			total += number;

//		}
//		return total;
//	}

//	static void Main()
//		{

//			int result = Sum(1, 2, 3, 4, 5, 6);

//			Console.WriteLine(result);
//		}

//}


//using System;
//class Program {

//	static int Factorial(int n)

//	{

//		if (n <= 0)
//		{
//			return 0;
//		}
//		int fact = 1;
//		for (int i = 1; i <= n; i++) {
//			fact *= i;
//		}
//		return fact;
//	}
//		static void Main()

//		{
//		Console.Write("Enter value: ");
//		int n = int.Parse(Console.ReadLine());

//		int result = Factorial(n);

//		Console.WriteLine(result);
//		}


//}

//using System;
//class Program{

//	static void Prime(int n)

//	{

//		bool primeBool = true;
//		for (int i = 2; i <= n; i++)
//		{
//			if (n % i == 0)
//			{
//				primeBool = false;
//				break;
//			}

//		}

//		if (primeBool)
//		{
//			Console.WriteLine(n+" prime number");
//		}
//		else
//		{
//			Console.WriteLine(n+" Not prime number");
//		}
//	}
//	static void Main()
//	{
//		Prime(9);
//	}
//}


//using System;
//class Program
//{
//	static void FIb(int number) {

//		int a = 0;
//		int b = 1;
//		int c;

//		for (int i = 0; i < number; i++)
//		{
//			Console.WriteLine(a);

//			c = a + b;
//			a = b;
//			b = c;
		
//		}
//	}

//	static void Main() {


//		FIb(5);
//}
//}