namespace Week2Prob2._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayAdd();
            LargestNum();
            XY();

        }

        static void ArrayAdd()
        {

            Console.WriteLine(" Enter the number of elements you want to add to the Array");
            int arraySize = int.Parse(Console.ReadLine());

            int[] uArray = new int[arraySize];

            for (int i = 0; i< uArray.Length; i++)
            {
                Console.WriteLine($" Enter a value for element {i}");
                int input = int.Parse(Console.ReadLine());
                uArray[i] = input;

            }


            int sum = uArray.Sum();

            Console.WriteLine($" The sum of the array is {sum} ");

        }

        static void LargestNum()
        {

            Console.WriteLine(" Enter 3 numbers");

            int num1 = int.Parse(Console.ReadLine());
            int num2 = int.Parse(Console.ReadLine());
            int num3 = int.Parse(Console.ReadLine());

            int[] numbers = [ num1, num2, num3 ];
            numbers.Sort();
            int largest = (numbers.ElementAtOrDefault(2));

            Console.WriteLine($" The largest number is {largest} ");

        }
        static void XY()
        {
            Console.WriteLine("Enter the x-coordinate value");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the y-coordinate value");
            int y = int.Parse(Console.ReadLine());


            if (x==0 && y==0)
            {
                Console.WriteLine($"Your coordinate ({x},{y}) is at the origin.");
            }
            else if (x > 0 && y > 0)
            { Console.WriteLine($"Your coordinate ({x},{y}) is in Quadrant 1"); }

            else if (x> 0 && y >0)
            {
                Console.WriteLine($"Your coordinate ({x},{y})  is in Quadrant 2");
            }

            else if (x<0 && y<0)
            {
                Console.WriteLine($"Your coordinate ({x},{y})  is in Quadrant 3");
            }

            else
            { Console.WriteLine($"Your coordinate ({x},{y})  is in Quadrant 4"); }
        }
    }
}
