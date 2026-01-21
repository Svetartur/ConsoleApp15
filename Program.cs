namespace ConsoleApp15
{
    class Point
    {
        public int x;
        public int y;

        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }

    internal class Program
    {
        static void ChangeValue(int number)
        {
            number++;
        }

        static void ChangeValue(int[] arr)
        {
            arr[0]++;
        }

        static void ChangeReference(int[] arr)
        {
            arr = new int[] { 12, 13, 14 };
        }

        static void Main(string[] args)
        {
            string str = null; p
            DateTime? birthDate = null;


            // Point p = new Point();

            int number = 10;
            ChangeValue(number);
            Console.WriteLine(number);


            int[] ints = { 1, 2, 3 };
            ChangeReference(ints);
            Console.WriteLine(ints[0]);

            ChangeValue(ints);
            Console.WriteLine(ints[0]);



            //Thread.Sleep(2000);
        }
    }
}
