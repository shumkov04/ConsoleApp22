using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("минимальная длина: ");
            int minLength = int.Parse(Console.ReadLine());

            Console.Write("максимальная длина: ");
            int maxLength = int.Parse(Console.ReadLine());

            Console.Write("колво спец символов: ");
            int specialMin = int.Parse(Console.ReadLine());

            Console.Write("колво заглавных букв: ");
            int upperMin = int.Parse(Console.ReadLine());

            Console.Write("колво цифр: ");
            int digitMin = int.Parse(Console.ReadLine());

            Console.Write("колво ген паролей: ");
            int count = int.Parse(Console.ReadLine());

            if (specialMin + digitMin + upperMin > maxLength)
            {
                Console.WriteLine("ОШИБКА СЛИШКОМ МНОГО ОБЯЗАТЕЛЬНЫХ СИМВОЛОВ");
                Console.ReadKey();
                return;
            }
            Random rand = new Random();

            for (int i = 0; i < count; i++)
            {
                int length = rand.Next(minLength, maxLength +1);
                Console.WriteLine($"{i + 1} {GeneratePassword(length, specialMin, upperMin, digitMin)}");

            }
            Console.ReadKey();

        }
        static string GeneratePassword(int length, int specialMin, int upperMin, int digitMin)
        {
            string specials = "!@#$%^&*";
            string uppers = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string digits = "0123456789";
            string all = specials + uppers + digits;

            Random rand = new Random(Guid.NewGuid().GetHashCode());
            StringBuilder password = new StringBuilder();

            for (int i = 0;i < specialMin;i++)
                password.Append(specials[rand.Next(specials.Length)]);

            for(int i = 0; i < upperMin; i++)
                password.Append(uppers[rand.Next(uppers.Length)]);

            for(int i = 0; i < digitMin; i++)
                password.Append(digits[rand.Next(digits.Length)]);

            while (password.Length > length)
                password.Append(all[rand.Next(all.Length)]);

            return new string(password.ToString().OrderBy(x => rand.Next()).ToArray());
        }
    }
}
