using System;

class Program
{
    static void Main()
    {
        
        double saldo = 1000;
        string opcion = "";

     
        while (opcion != "4")
        {
            Console.WriteLine("===============================");
            Console.WriteLine("       CAJERO AUTOMATICO       ");
            Console.WriteLine("===============================");
            Console.WriteLine("1. Ver saldo");
            Console.WriteLine("2. Depositar");
            Console.WriteLine("3. Retirar");
            Console.WriteLine("4. Salir");
            Console.Write("Elige una opcion: ");
            
            
            opcion = Console.ReadLine() ?? "";

            if (opcion == "1")
            {
               
                Console.WriteLine("\nTu saldo actual es: " + saldo);
            }
            else if (opcion == "2")
            {
          
                Console.Write("\nCuanto vas a depositar: ");
                string entrada = Console.ReadLine() ?? "0";
                double deposito = double.Parse(entrada);
                saldo = saldo + deposito;
                Console.WriteLine("¡Deposito exitoso!");
            }
            else if (opcion == "3")
            {
               
                Console.Write("\nCuanto vas a retirar: ");
                string entrada = Console.ReadLine() ?? "0";
                double retiro = double.Parse(entrada);
                
                if (retiro <= saldo)
                {
                    saldo = saldo - retiro;
                    Console.WriteLine("¡Retiro exitoso!");
                }
                else
                {
                    Console.WriteLine("Error: No tienes suficiente dinero.");
                }
            }
            else if (opcion == "4")
            {
                // Mensaje de Salida (Commit 5)
                Console.WriteLine("\nGracias por usar el cajero. ¡Chau!");
            }
            else
            {
                Console.WriteLine("\nEsa opcion no es valida.");
            }

            // Pausa y limpieza (lo que preguntaste)
            Console.WriteLine("\nPresiona ENTER para volver al menu...");
        }
    } 
}