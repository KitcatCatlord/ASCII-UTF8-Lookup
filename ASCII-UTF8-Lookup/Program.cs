namespace ASCII_UTF8_Lookup
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Input: ASCII/UTF-8 (a) binary (b)");
                Console.Write("> ");
                string optInput = Console.ReadLine();
                int opt = (optInput == "a") ? 1 : 2;
                Console.WriteLine("Input:");
                Console.Write("> ");
                var input = Console.ReadLine();
                if (opt == 1)
                {
                    AsciiToBinary(input);
                }
                else
                {
                    BinaryToAscii(input);
                }
                Console.WriteLine();
            }
        }
        static void AsciiToBinary(string input)
        {
            foreach (char c in input)
            {
                Console.Write(Convert.ToString(c, 2).PadLeft(8, '0') + " ");
            }
            Console.WriteLine();
        }
        static void BinaryToAscii(string input)
        {
            string[] binaries = input.Split(' ');
            foreach (string binary in binaries)
            {
                Console.Write((char)Convert.ToInt32(binary, 2));
            }
            Console.WriteLine();
        }
    }
}
