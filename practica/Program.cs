using System;
class Program {
    static void Main() {
        double saldo = 1000;
        string opcion = "";
        while (opcion != "4") {
            Console.WriteLine("1. Saldo | 2. Deposito | 3. Retiro | 4. Salir");
            opcion = Console.ReadLine() ?? "";
            if (opcion == "1") { Console.WriteLine("Saldo: " + saldo); }
            else if (opcion == "2") { saldo += 10; }
            else if (opcion == "3") {
                Console.Write("Monto a retirar: ");
                double r = double.Parse(Console.ReadLine() ?? "0");
                if (r <= saldo) {
                    saldo -= r;
                    Console.WriteLine("Retiro exitoso.");
                } else {
                    Console.WriteLine("Saldo insuficiente.");
                }
            }
        }
    }
}