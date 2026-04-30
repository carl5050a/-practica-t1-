using System;
class Program {
    static void Main() {
        double saldo = 1000;
        string opcion = "";
        while (opcion != "4") {
            Console.WriteLine("--- MI CAJERO ---");
            Console.WriteLine("1. Ver saldo\n2. Depositar\n3. Retirar\n4. Salir");
            Console.Write("Elige una opcion: ");
            opcion = Console.ReadLine() ?? "";
            if (opcion == "1") {
                Console.WriteLine("Tu saldo es: " + saldo);
            }
        }
    }
}