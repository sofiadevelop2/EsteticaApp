using System;
using CapaDeNegocio;
using CapaDeNegocio.Services;

namespace GenerateAdminHash
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Escribí la nueva contraseña del admin: ");
            var pwd = ReadPassword();
            var hash = BCrypt.Net.BCrypt.HashPassword(pwd);

            Console.WriteLine();
            Console.WriteLine("Copia este hash y pegalo en el seed SQL reemplazando '<REEMPLAZAR_HASH>':");
            Console.WriteLine(hash);
            Console.WriteLine();
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }

        // Lee password ocultando la entrada (compatible con C# 7.3)
        private static string ReadPassword()
        {
            var pwd = string.Empty;
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Backspace && pwd.Length > 0)
                {
                    // <-- aquí sustituimos el operador de intervalo
                    pwd = pwd.Substring(0, pwd.Length - 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    pwd += key.KeyChar;
                    Console.Write("*");
                }
            } while (key.Key != ConsoleKey.Enter);

            return pwd;
        }
    }
}
