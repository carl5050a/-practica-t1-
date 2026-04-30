using System;
// Versión Final del Cajero
class Program {
    static void Main() {
        double saldo = 1000;
        string opcion = "";
        while (opcion != "4") {
            Console.Clear();
            Console.WriteLine("--- CAJERO AUTOMATICO ---");
            Console.WriteLine("1. Ver saldo\n2. Depositar\n3. Retirar\n4. Salir");
            Console.Write("Seleccione una opcion: ");
            opcion = Console.ReadLine() ?? "";

            if (opcion == "1") {
                Console.WriteLine("Tu saldo es: " + saldo);
            }
            else if (opcion == "2") {
                Console.Write("Monto a depositar: ");
                double dep = double.Parse(Console.ReadLine() ?? "0");
                saldo += dep;
                Console.WriteLine("Deposito exitoso.");
            }
            else if (opcion == "3") {
                Console.Write("Monto a retirar: ");
                double ret = double.Parse(Console.ReadLine() ?? "0");
                if (ret <= saldo) {
                    saldo -= ret;
                    Console.WriteLine("Retiro exitoso.");
                } else {
                    Console.WriteLine("Saldo insuficiente.");
                }
            }
            if (opcion != "4") {
                Console.WriteLine("Presiona Enter para continuar...");
                Console.ReadLine();
            }
        }
    }
}