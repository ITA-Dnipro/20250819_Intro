namespace _20250819_Intro
{
    internal class Program
    {
        static void Main(string[] args)    // Entry point
        {
            Console.WriteLine("Hello, World!");    // (1)
            Console.WriteLine("Hello, World!");    // (2)
            //Console.WriteLine("Hello, World!");    // (3)
            Console.WriteLine("Hello, World!");    // (4)

            // <DataType> <varibleName>[ = <value>];
            // byte - 0 .. 255
            byte k = 0;
            byte k2 = byte.MinValue;
            sbyte k3 = sbyte.MinValue;

            //Console.WriteLine(k3);
            Console.WriteLine("k3 = {0}", k3);    // форматуючі рядочки

            // оператор присвоєння
            // <varibleName> = <epression>;
            k3 = (sbyte)(k3 + 10);

            int a = 12;

            //Console.WriteLine("a? : ");
            Console.Write("a? : ");
            string s1 = Console.ReadLine();

            a = int.Parse(s1);

            int b = 15;

            int c = a + b;


            //Console.WriteLine(k3);
            Console.WriteLine($"k3 = {k3}");    // інтерполяція рядочків
        }
    }
}
