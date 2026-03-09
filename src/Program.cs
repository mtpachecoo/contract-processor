using System;
using System.Globalization;

namespace ContractProcessor
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter contract data");
            Console.Write("Number: ");
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Invalid number");
                return;
            }
            Console.Write("Data (dd/MM/yyyy): ");
            string? dateInput = Console.ReadLine();
            if (string.IsNullOrEmpty(dateInput) || !DateTime.TryParseExact(dateInput, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime data))
            {
                Console.WriteLine("Invalid date");
                return;
            }
            Console.Write("Contract value: ");
            if (!double.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out double totalValue))
            {
                Console.WriteLine("Invalid value");
                return;
            }
            Console.Write("Enter number of installments: ");
            if (!int.TryParse(Console.ReadLine(), out int numberOfInstallments))
            {
                Console.WriteLine("Invalid number of installments");
                return;
            }

            Contract contract = new Contract(number, data, totalValue);
            ContractService contractService = new ContractService(new PaypalService());
            contractService.ProcessContract(contract, numberOfInstallments);

            Console.WriteLine("Installments:");
            foreach (Installment installment in contract.installments)
            {
                Console.WriteLine(installment);
            }
        
        }
    }
}
