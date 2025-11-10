// See https://aka.ms/new-console-template for more information
using ConsoleApp.Models;
using ConsoleApp.Services;
using ConsoleApp.Extensions;
using System;
using System.Linq;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Обработка ошибок
            try
            {
                var depositService = new DepositService();
                var fileService = new FileService();

                // Подписка на событие
                depositService.OnDepositOperation += message => Console.WriteLine($"[СОБЫТИЕ] {message}");

                Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ ДЕПОЗИТАМИ ===\n");

                // Загрузка депозитов из XML
                depositService.LoadDepositsFromXml("C:\\Users\\Master-Chi\\source\\repos\\ConsoleApp\\Data\\deposits.xml");

                // Демонстрация работы с депозитами
                DemonstrateDepositOperations(depositService);

                // Генерация отчетов
                depositService.GenerateReports();

                // Демонстрация LINQ операций
                depositService.DemonstrateLinqOperations();

                // Демонстрация методов расширения
                DemonstrateExtensionMethods();

                Console.WriteLine("\nПрограмма завершена успешно!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
                new FileService().LogError(ex.ToString());
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void DemonstrateDepositOperations(DepositService service)
        {
            Console.WriteLine("=== ДЕМОНСТРАЦИЯ ОПЕРАЦИЙ С ДЕПОЗИТАМИ ===\n");

            // Открытие счетов
            var deposit1 = service.GetDeposit(1);
            if (deposit1 != null && !deposit1.IsActive)
            {
                deposit1.OpenAccount(50000m, new DateTime(2024, 1, 1));
                Console.WriteLine($"Открыт депозит: {deposit1.Name} с суммой {50000m.ToCurrencyString()}");
            }

            var deposit2 = service.GetDeposit(2);
            if (deposit2 != null && !deposit2.IsActive)
            {
                deposit2.OpenAccount(100000m, new DateTime(2024, 1, 15));
                Console.WriteLine($"Открыт депозит: {deposit2.Name} с суммой {100000m.ToCurrencyString()}");
            }

            // Создание банковского счета
            var bankAccount = new BankAccount(100, "Премиум счет", 8.5m, true, 50000m, "ACC123456", "Иван Иванов");
            bankAccount.OpenAccount(75000m, new DateTime(2024, 2, 1));
            Console.WriteLine($"Открыт банковский счет: {bankAccount.OwnerName}");

            // Пополнение
            deposit1?.AddFunds(20000m, new DateTime(2024, 3, 1));
            Console.WriteLine($"Пополнен депозит {deposit1?.Name} на {20000m.ToCurrencyString()}");

            // Начисление процентов с капитализацией
            deposit1?.ApplyCapitalization(new DateTime(2024, 4, 1));
            Console.WriteLine($"Применена капитализация для {deposit1?.Name}");

            // Снятие процентов
            var interest = deposit2?.WithdrawInterest(new DateTime(2024, 4, 1));
            Console.WriteLine($"Сняты проценты с {deposit2?.Name}: {interest?.ToCurrencyString()}");

            // Закрытие счета
            deposit2?.CloseAccount(new DateTime(2024, 6, 1));
            Console.WriteLine($"Закрыт депозит: {deposit2?.Name}");

            Console.WriteLine();
        }

        static void DemonstrateExtensionMethods()
        {
            Console.WriteLine("=== ДЕМОНСТРАЦИЯ МЕТОДОВ РАСШИРЕНИЯ ===\n");

            decimal amount = 1234.56m;

            Console.WriteLine($"Сумма: {amount.ToCurrencyString()}");
            Console.WriteLine($"Сумма в USD: {amount.ToCurrencyString("$")}");
            Console.WriteLine($"Положительная ли сумма: {amount.IsPositive()}");
            Console.WriteLine($"Сумма после налога (13%): {amount.ApplyTax(13).ToCurrencyString()}");

            Console.WriteLine();
        }
    }
}
