
                            //   Home Tasks \\





                                // TASK 1 \\


// int EvenCount (ref int a) {
//     int cnt =0;
//     for(int i = a; i > 0; i /= 10) {
//         int n = i % 10;
//         if(n % 2 == 0) {
//             cnt ++;
//         }
//     }
//     return cnt;
// }
// int OddCount (ref int a) {
//     int cnt =0;
//     for(int i = a; i > 0; i /= 10) {
//         int n = i % 10;
//         if(n % 2 != 0) {
//             cnt ++;
//         }
//     }
//     return cnt;
// }
// int DigitCount (ref int a) {
//     int cnt = 0;
//     for(int i = a; i > 0; i /= 10) {
//         int n = i % 10;
//             cnt ++;
//     }
//     return cnt;
// }
// int SumCount (ref int a) {
//     int sum =0;
//     for(int i = a; i > 0; i /= 10) {
//         int n = i % 10;
//             sum += n;
//     }
//     return sum;
// }
// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Even: " + EvenCount(ref a));
// System.Console.WriteLine("Odd: " + OddCount(ref a));
// System.Console.WriteLine("Digit: " + DigitCount(ref a));
// System.Console.WriteLine("Sum: " + SumCount(ref a));


                                // TASK 2 \\


// int Add (int a, int b)
// {
//     int sum = 0;
//     sum = a + b;
//     return sum;
// }
// int Substract (int a, int b)
// {
//     int sum = 0;
//     sum = a - b;
//     return sum;
// }
// int Multiply (int a, int b)
// {
//     int sum = 0;
//     sum = a * b;
//     return sum;
// }
// int Division (int a, int b)
// {
//     int sum = 0;
//     sum = a / b;
//     return sum;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Add: " + Add( a,  b));
// System.Console.WriteLine("Substract: " + Substract( a,  b));
// System.Console.WriteLine("Multiply: " + Multiply( a,  b));
// System.Console.WriteLine("Division: " + Division( a,  b));


                                // TASK 3 \\


// int SumOfMinAndMaxDigits (int a)
// {
//     int min = int.MaxValue;
//     int max = int.MinValue;
//     int n = 0;
//     for(int i = a;i > 0; i /=10)
//     {
//         n = i % 10;
//         if( n > max)
//         {
//             max = n;
//         }
//         if( n < min)
//         {
//             min = n;
//         }
//     }
//     return min+max;
//     Console.WriteLine($"{min} + {max} = {min + max}");
// }

// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine ("sum: " + SumOfMinAndMaxDigits(a));



                                // TASK 4 \\



// int Pow(int x, int y)
// {
//     int pow = x;
//     for(int i = 1; i < y; i ++)
//     {
//         pow = pow * x;
//     }
//     return pow;
// }


// Console.Write("x = ");
// int x = Convert.ToInt32(Console.ReadLine());
// Console.Write("y = ");
// int y = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(Pow(x, y));


                                // TASK 5 \\


// void Swap (ref int a, ref int b)
// {
//     int t = a;
//     a = b;
//     b = t;
// }
// Console.Write("x = ");
// int x = Convert.ToInt32(Console.ReadLine());
// Console.Write("y = ");
// int y = Convert.ToInt32(Console.ReadLine());
// Swap(ref x, ref y);
// Console.WriteLine();
// System.Console.WriteLine("x = " + x);
// System.Console.WriteLine("y = " + y);


                                // TASK 6 \\
// void Divisors (int a)
// {
//     for(int i = 1; i <= a;i ++ )
//     {
//         if(a % i == 0)
//         {
//             System.Console.Write(i + " ");
//         }
//     }
// }
// int a = Convert.ToInt32(Console.ReadLine());
// Divisors(a);


                                // TASK 7 \\



// void IncrementArrayElements (int[] arr1, ref int a)
// {   
//     for(int i = 0; i < a;i ++)
//     {
//        arr1[i] += a;
//     }
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];

// for(int i = 0; i < a; i ++)
//     {
//         arr[i] = Convert.ToInt32(Console.ReadLine());
//     }
// IncrementArrayElements(arr, ref a);
// for(int i = 0; i < a; i ++)
//     {
//         System.Console.Write(arr[i] + " ");
//     }



                                // TASK 8 \\


// int MinNumberOfFour( int[] arr)
// {
//     int min = int.MaxValue;
//     for(int i = 0; i < 4; i ++)
//     {
//         if(arr[i] < min)
//         {
//             min = arr[i];
//         }
//     }
//     return min;
// }
// int[] arr = new int[4];

// for(int i = 0; i < 4; i ++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// int min = MinNumberOfFour(arr);
// System.Console.WriteLine(min);


                                // TASK 9 \\


// int MinNumberOfTwo (int a, int b)
// {
//     if(a < b)
//     {
//         return a;
//     }
//     else
//     {
//         return b;
//     }
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int min = MinNumberOfTwo(a, b);
// Console.WriteLine();
// System.Console.WriteLine(min);


                                // TASK 10 \\

// int MaxNumberOfTwo (int a, int b)
// {
//     if(a > b)
//     {
//         return a;
//     }
//     else
//     {
//         return b;
//     }
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int max = MaxNumberOfTwo(a, b);
// Console.WriteLine();
// System.Console.WriteLine(max);








                            //   Class Tasks \\




                                // TASK 1 \\


// void PrintFromNumberToOne(int number)
// {
//     for(int i = number; i > 0; i --)
//     {
//         System.Console.Write(i + " ");
//     }
// }

// int a = Convert.ToInt32(Console.ReadLine());
// PrintFromNumberToOne(a);




                                // TASK 2 \\



// int Sum(int a, int b, int c, int d)
// {
//     int sum = a + b + c + d;
//     return sum;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());
// int d = Convert.ToInt32(Console.ReadLine());
// int sum = Sum(a, b, c, d);
// System.Console.WriteLine();
// System.Console.WriteLine(sum);


                                // TASK 3 \\


// int Reverse(int n)
// {
//     int a = 0;
//     for(int i = n; i > 0; i /= 10)
//     {
//         a = a * 10 + i % 10;
//     }
//     return a;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine();
// System.Console.WriteLine(Reverse(a));


                                // TASK 4 \\




// string PrintStars(int n)
// {
//     for(int i = 0; i < n; i ++)
//     {
//         Console.Write("*");
//     }
//     return "";
// }

// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(PrintStars(a));


                                // TASK 5 \\


// string PrintSquare(int a)
// {
//     for (int i = 0; i  < a; i ++)
//     {
//         System.Console.WriteLine();
//         for(int j = 0; j < a;  ++)
//         {
//             System.Console.Write("*");
//         }
//     }
//     return "";
// }

// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(PrintSquare(a));



                                // TASK 6 \\


// string PrintRectangle(int a, int b)
// {
//     for (int i = 0; i  < b; i ++)
//     {
//         System.Console.WriteLine();
//         for(int j = 0; j < a;  j++)
//         {
//             System.Console.Write("*");
//         }
//     }
//     return "";
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(PrintRectangle(a, b));



                                // TASK 7 \\



// string PrintSpases(int n)
// {
//     for(int i = 0; i < n; i ++)
//     {
//         Console.Write(" _");
//     }
//     return "";
// }

// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(PrintSpases(a));
