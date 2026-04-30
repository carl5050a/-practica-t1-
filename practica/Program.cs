using System;
class Program {
    static void Main() {
        double saldo = 1000;
        string opcion = "";
        while (opcion != "4") {
            Console.WriteLine("1. Saldo | 2. Deposito | 3. Retiro | 4. Salir");
            opcion = Console.ReadLine() ?? "";
            if (opcion == "1") { Console.WriteLine("Saldo: " + saldo); }
            else if (opcion == "2") {
                Console.Write("Monto: ");
                saldo += double.Parse(Console.ReadLine() ?? "1");
            }
        }
    }
}