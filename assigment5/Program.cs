namespace assigment5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region task1
            // passing by value type ---> changes inside method and do not affect the original value
            //Console.WriteLine( "enter number 1");
            //int x1 = int.Parse(Console.ReadLine());
            //Console.WriteLine("enter number 2");
            //int y1 = int.Parse(Console.ReadLine());
            //Console.Clear();
            //Console.WriteLine($"x = {x1}");
            //Console.WriteLine( $"y = {y1}");
            //sumation1(x1, y1);
            //Console.WriteLine($"x = {x1}");
            //Console.WriteLine($"y = {y1}");
            //-----------------------------

            // passing by reference type ---> changes inside method and affect the original value
            //Console.WriteLine("enter number 1");
            //int x11 = int.Parse(Console.ReadLine());
            //Console.WriteLine("enter number 2");
            //int y11 = int.Parse(Console.ReadLine());
            //Console.Clear();
            //Console.WriteLine($"x = {x11}");
            //Console.WriteLine($"y = {y11}");
            //sumation11(ref x11,ref y11);
            //Console.WriteLine($"x = {x11}");
            //Console.WriteLine($"y = {y11}");
            #endregion
            #region task2
            // passing by value type ---> changes inside method and do not affect the original value

            //int[] numbers2 = { 1, 2, 3, 4, 5 };
            //for (int i = 0; i < numbers2.Length; i++)
            //{
            //    Console.WriteLine(numbers2[i]);
            //}
            //Console.WriteLine("==============");

            //plus10(numbers2);
            //Console.WriteLine( "==============");
            //for (int i = 0; i < numbers2.Length; i++)
            //{
            //    Console.WriteLine(numbers2[i]);
            //}
            //---------------------
            // passing by reference type ---> changes inside method and affect the original value
            //int[] numbers22 = { 1, 2, 3, 4, 5 };
            //for (int i = 0; i < numbers22.Length; i++)
            //{
            //    Console.WriteLine(numbers22[i]);
            //}
            //Console.WriteLine("==============");

            //plus_10(ref numbers22);
            //Console.WriteLine("==============");
            //for (int i = 0; i < numbers22.Length; i++)
            //{
            //    Console.WriteLine(numbers22[i]);
            //}
            #endregion
            #region task3
            // Console.WriteLine( "enter number 1 and number 2 to summation");
            // int x3 = int.Parse(Console.ReadLine());
            // int y3 = int.Parse(Console.ReadLine());
            // Console.WriteLine("enter number 1 and number 2 to subtracting ");
            // int z3 = int.Parse(Console.ReadLine());
            // int b3 = int.Parse(Console.ReadLine());


            //var result=  sumandsub(x3, y3, z3, b3,out int sum33 ,out int sub33);
            // Console.WriteLine( $"the summation of {x3} + {y3} = {sum33}");
            // Console.WriteLine($"the subtracting  of {z3} - {b3} = {sub33}");

            #endregion
            #region task4
            //Console.WriteLine("enter number to calculate the sum of the individual digits");
            //int x4 = int.Parse(Console.ReadLine());
            //calsum(x4);
            #endregion
            #region task5
            //int x5 = int.Parse(Console.ReadLine());
            //Console.WriteLine(isprime (x5));
            #endregion
            #region task6
            //Console.WriteLine( "enter elements of array");
            //Console.WriteLine( "=================================================");
            //int[] numbers6 = new int[10];
            //for(int i = 0; i < numbers6.Length; i++)
            //{
            //    Console.WriteLine($"enter element{i+1} of array");
            //    numbers6[i] = int.Parse(Console.ReadLine());
            //}
            //MinMaxArray(ref numbers6 );
            #endregion
            #region task7
            //Console.WriteLine($"enter number to calculate the factorial ");
            //int x7 = int.Parse(Console.ReadLine());
            //facnumbers(x7);
            #endregion
            #region task8


            //Console.Write("\nEnter a string: ");
            //string str8 = Console.ReadLine();

            //Console.Write("Enter position (0-based): ");
            //int pos8 = Convert.ToInt32(Console.ReadLine());

            //Console.Write("Enter new character: ");
            //char ch8 = Console.ReadLine()[0]; 

            //string modified8 = ChangeChar(str8, pos8, ch8);
            //Console.WriteLine($"Modified string: {modified8}");
            #endregion
            #region task9
            //int[] numbers9 = new int[] { 10,20,30,40,50,60,70,80,90,100};
            //int sum = 0;
            //for(int i = 0; i < numbers9.Length; i++)
            //{
            //    sum += numbers9[i]; 
            //}
            //Console.WriteLine( sum );
            #endregion
            #region task10
            //Console.Write("Enter size of arrays: ");
            //int n10 = int.Parse(Console.ReadLine());

            //int[] arr10 = new int[n10];
            //int[] arr20= new int[n10];
            //int[] merged = new int[2 * n10];

            //Console.WriteLine("Enter elements of first array in ascending order:");
            //for (int i = 0; i < n10; i++)
            //    arr10[i] = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter elements of second array in ascending order:");
            //for (int i = 0; i < n10; i++)
            //    arr20[i] = int.Parse(Console.ReadLine());

            //int index1 = 0, index2 = 0, indexMerged = 0;

            //while (index1 < n10 && index2 < n10)
            //{
            //    if (arr10[index1] < arr20[index2])
            //        merged[indexMerged++] = arr10[index1++];
            //    else
            //        merged[indexMerged++] = arr20[index2++];
            //}

            //while (index1 < n10)
            //    merged[indexMerged++] = arr10[index1++];

            //while (index2 < n10)
            //    merged[indexMerged++] = arr20[index2++];

            //Console.WriteLine("Merged array in ascending order:");
            //foreach (int val in merged)
            //    Console.Write(val + " ");

            #endregion
            #region task11
            //Console.Write("Enter number of elements in the array: ");
            //int n11 = int.Parse(Console.ReadLine());

            //int[] arr11 = new int[n11];
            //int[] freq11 = new int[n11]; 
            //int visited = -1;


            //for (int i = 0; i < n11; i++)
            //{
            //    Console.Write($"Enter element {i + 1}: ");
            //    arr11[i] = int.Parse(Console.ReadLine());
            //    freq11[i] = 0; 
            //}


            //for (int i = 0; i < n11; i++)
            //{
            //    int count = 1;
            //    for (int j = i + 1; j < n11; j++)
            //    {
            //        if (arr11[i] == arr11[j])
            //        {
            //            count++;
            //            freq11[j] = visited; 
            //        }
            //    }
            //    if (freq11[i] != visited)
            //        freq11[i] = count;
            //}

            //Console.WriteLine("\nFrequency of each element:");
            //for (int i = 0; i < n11; i++)
            //{
            //    if (freq11[i] != visited)
            //        Console.WriteLine($"{arr11[i]} occurs {freq11[i]} time(s).");
            //}
            #endregion
            #region task12
            //int max = 0;
            //int min = int.MaxValue;

            //Console.Write("Enter number of elements in the array: ");
            //int n12 = int.Parse(Console.ReadLine());
            //int[] arr12 = new int[n12];

            //for (int i = 0; i < n12; i++)
            //{
            //    Console.Write($"Enter element {i + 1}: ");
            //    arr12[i] = int.Parse(Console.ReadLine());
            //}
            //for (int i = 0; i < n12; i++)
            //{
            //    if (arr12[i] > max)
            //    {
            //        max = arr12[i];
            //    }
            //    if (arr12[i] < min)
            //    {
            //        min = arr12[i];
            //    }

            //}
            //Console.WriteLine( max);
            //Console.WriteLine( min);

            #endregion
            #region task13
            //int max = 0;
            //int scondmax = 0;

            //Console.Write("Enter number of elements in the array: ");
            //int n13 = int.Parse(Console.ReadLine());
            //int[] arr13 = new int[n13];

            //for (int i = 0; i < n13; i++)
            //{
            //    Console.Write($"Enter element {i + 1}: ");
            //    arr13[i] = int.Parse(Console.ReadLine());
            //}
            //for (int i = 0; i < n13; i++)
            //{
            //    if (arr13[i] > max)
            //    {
            //        scondmax = max;
            //        max = arr13[i];
            //    }
            //}
            //Console.WriteLine( scondmax);
            #endregion
            #region task15
            //Console.Write("Enter a sentence: ");
            //string input = Console.ReadLine();


            //Console.WriteLine(string.Join(" ", input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Reverse()));

            #endregion


            #region task17
            //Console.Write("Enter number of elements in the array: ");
            //int n17 = int.Parse(Console.ReadLine());

            //int[] arr = new int[n17];

            //for (int i = 0; i < n17; i++)
            //{
            //    Console.Write($"Enter element {i + 1}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //}

            //Console.WriteLine("\nArray in reverse order:");
            //for (int i = n17 - 1; i >= 0; i--)
            //{
            //    Console.Write(arr[i] + " ");
            //}
            #endregion
        }
        #region task11
        //public static void sumation1(int n1,int m1)
        //{
        //    n1++;
        //    Console.WriteLine($"the number1 = {n1}");

        //    m1++;
        //    Console.WriteLine($"the number2 = {m1}");
        //}
        //public static void sumation11(ref int n11,ref int m11)
        //{
        //    n11++;
        //    Console.WriteLine($"the number1 = {n11}");

        //    m11++;
        //    Console.WriteLine($"the number2 = {m11}");
        //}
        #endregion
        #region task22

        //public static void plus10( int[] numbers2)
        //{
        //    for (int i = 0;i<numbers2.Length; i++) {
        //        numbers2[i] =  numbers2[i] + 10;
        //     }

        //    for (int i = 0; i < numbers2.Length; i++)
        //    {
        //        Console.WriteLine( numbers2[i]);
        //    }

        //}
        //public static void plus_10(ref int[] numbers22)
        //{
        //    for (int i = 0; i < numbers22.Length; i++)
        //    {
        //        numbers22[i] = numbers22[i] + 10;
        //    }

        //    for (int i = 0; i < numbers22.Length; i++)
        //    {
        //        Console.WriteLine(numbers22[i]);
        //    }

        //}
        #endregion
        #region task33
        //public static int sumandsub(int x33,int y33,int z33,int b33,out int sum33,out int sub33)
        //{
        //    sum33 = x33 + y33;
        //    sub33 = z33 - b33;
        //    return sum33;
        //    return sub33;

        //}
        #endregion
        #region task44
        //public static void calsum(int x44)
        //{
        //    int sum = 0;
        //    while (x44 != 0)
        //    {
        //        int digit44 = x44 % 10;
        //        sum = sum + digit44;
        //        x44 /= 10;
        //    }
        //    Console.WriteLine( sum);
        //}
        #endregion
        #region tas55
        //public static string isprime(int x55)
        //{
        //    int count = 0;
        //    for (int i = 1; i <= x55; i++)
        //    {   
        //        if(x55%i == 0) count++;   
        //    }

        //    if (count == 2)
        //        return $"the number {x55} is prime";

        //    else return $"the number {x55} is not prime";
        //}
        #endregion
        #region task66
        //public static void MinMaxArray(ref int[] numbers66)
        //{
        //    int max66 = 0;
        //    int min66 = int.MaxValue;
        //    for(int i = 0;i<numbers66.Length; i++)
        //    {
        //        if (numbers66[i] > max66)
        //        {
        //            max66 = numbers66[i];
        //        }
        //    }
        //    for (int i = 0; i < numbers66.Length; i++)
        //    {
        //        if (numbers66[i] < min66)
        //        {
        //            min66  = numbers66[i];
        //        }
        //    }
        //    Console.WriteLine( $"the maximum number is {max66}");
        //    Console.WriteLine( $"the minimum number is {min66}");
        //}
        #endregion
        #region task77
        //public static void facnumbers(int numbers77)
        //{
        //    int sum = 1;

        //    for(int i = 2; i <= numbers77; i++)
        //    {
        //        sum *= i;
        //    }
        //    Console.WriteLine( $"the factorial of number {numbers77} = {sum}");
        //}
        #endregion
        #region task88
        //public static string ChangeChar(string input88, int position88, char newChar88)
        //{
        //    if (position88 < 0 || position88 >= input88.Length)
        //    {
        //        return "Invalid position!";
        //    }

        //    char[] chars = input88.ToCharArray(); 
        //    chars[position88] = newChar88;          
        //    return new string(chars);           
        //}

        #endregion 



    }
}
