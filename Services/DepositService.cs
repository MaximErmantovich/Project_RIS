using ConsoleApp.Extensions;
using ConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace ConsoleApp.Services
{
    public class DepositService
    {
        private List<Deposit> _deposits;

        // Делегат
        public delegate void DepositEventHandler(string message);

        // Событие
        public event DepositEventHandler OnDepositOperation;

        public DepositService()
        {
            _deposits = new List<Deposit>();
        }

        public void LoadDepositsFromXml(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    throw new FileNotFoundException($"XML файл не найден: {filePath}");

                var doc = XDocument.Load(filePath);
                _deposits.Clear();

                foreach (var element in doc.Root.Elements("Deposit"))
                {
                    var deposit = new Deposit(
                        id: (int)element.Element("Id"),
                        name: (string)element.Element("Name"),
                        rate: (decimal)element.Element("Rate"),
                        capitalization: (bool)element.Element("Capitalization"),
                        minAmount: (decimal)element.Element("MinAmount")
                    );

                    _deposits.Add(deposit);
                }

                OnDepositOperation?.Invoke($"Загружено {_deposits.Count} депозитов из XML");
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки XML: {ex.Message}");
            }
        }

        public Deposit GetDeposit(int id)
        {
            return _deposits.FirstOrDefault(d => d.Id == id);
        }

        public IEnumerable<Deposit> GetActiveDeposits()
        {
            return _deposits.Where(d => d.IsActive);
        }

        public IEnumerable<Deposit> GetDepositsWithHighRate(decimal minRate = 5.0m)
        {
            return _deposits.Where(d => d.InterestRate >= minRate);
        }

        public void GenerateReports()
        {
            // Отчет 1: Выписка по операциям
            GenerateStatementReport();

            // Отчет 2: Сводка по доходам
            GenerateSummaryReport();

            // Отчет 3: XML отчет
            GenerateXmlReport();
        }

        private void GenerateStatementReport()
        {
            var transactions = _deposits
                .Where(d => d.Transactions != null)
                .SelectMany(d => d.Transactions.Select(t => new { Deposit = d, Transaction = t }))
                .OrderBy(x => x.Transaction.Date)
                .ThenBy(x => x.Deposit.Id);

            using (var writer = new StreamWriter("statement.txt"))
            {
                writer.WriteLine("ВЫПИСКА ПО ОПЕРАЦИЯМ");
                writer.WriteLine("====================");
                writer.WriteLine();

                foreach (var item in transactions)
                {
                    writer.WriteLine($"Депозит: {item.Deposit.Name} ({item.Deposit.Id})");
                    writer.WriteLine(item.Transaction.ToString());
                    writer.WriteLine();
                }
            }

            OnDepositOperation?.Invoke("Сгенерирована выписка по операциям: statement.txt");
        }

        private void GenerateSummaryReport()
        {
            var summary = _deposits
                .Select(d => new
                {
                    DepositId = d.Id,
                    DepositName = d.Name,
                    TotalIncome = d.GetTotalIncome(),
                    IsActive = d.IsActive,
                    CurrentBalance = d.CurrentBalance
                })
                .OrderByDescending(x => x.TotalIncome);

            using (var writer = new StreamWriter("summary.csv"))
            {
                writer.WriteLine("DepositId;DepositName;TotalIncome;IsActive;CurrentBalance");

                foreach (var item in summary)
                {
                    writer.WriteLine($"{item.DepositId};{item.DepositName};{item.TotalIncome};{item.IsActive};{item.CurrentBalance}");
                }
            }

            OnDepositOperation?.Invoke("Сгенерирована сводка по доходам: summary.csv");
        }

        private void GenerateXmlReport()
        {
            var report = new XElement("DepositsReport",
                from deposit in _deposits
                select new XElement("Deposit",
                    new XElement("Id", deposit.Id),
                    new XElement("Name", deposit.Name),
                    new XElement("InterestRate", deposit.InterestRate),
                    new XElement("CurrentBalance", deposit.CurrentBalance),
                    new XElement("TotalIncome", deposit.GetTotalIncome()),
                    new XElement("IsActive", deposit.IsActive),
                    new XElement("TransactionCount", deposit.Transactions?.Count ?? 0)
                )
            );

            report.Save("deposits_report.xml");
            OnDepositOperation?.Invoke("Сгенерирован XML отчет: deposits_report.xml");
        }

        // LINQ операции
        public void DemonstrateLinqOperations()
        {
            Console.WriteLine("\n=== ДЕМОНСТРАЦИЯ LINQ ОПЕРАЦИЙ ===");

            // Группировка
            var depositsByActivity = _deposits
                .GroupBy(d => d.IsActive ? "Активные" : "Неактивные")
                .Select(g => new { Status = g.Key, Count = g.Count(), Total = g.Sum(d => d.CurrentBalance) });

            Console.WriteLine("Группировка по активности:");
            foreach (var group in depositsByActivity)
            {
                Console.WriteLine($" {group.Status}: {group.Count} счетов, общая сумма: {group.Total.ToCurrencyString()}");
            }

            // Агрегация
            var stats = _deposits
                .Where(d => d.IsActive)
                .Aggregate(
                    new { Count = 0, Total = 0m, Max = 0m, Min = decimal.MaxValue },
                    (acc, d) => new
                    {
                        Count = acc.Count + 1,
                        Total = acc.Total + d.CurrentBalance,
                        Max = Math.Max(acc.Max, d.CurrentBalance),
                        Min = Math.Min(acc.Min, d.CurrentBalance)
                    });

            Console.WriteLine($"\nСтатистика по активным счетам:");
            Console.WriteLine($" Количество: {stats.Count}");
            Console.WriteLine($" Общий баланс: {stats.Total.ToCurrencyString()}");
            Console.WriteLine($" Максимальный: {stats.Max.ToCurrencyString()}");
            Console.WriteLine($" Минимальный: {stats.Min.ToCurrencyString()}");

            // Проекция
            var depositInfo = _deposits
                .Select(d => new
                {
                    d.Name,
                    MonthlyIncome = d.CalculateInterest(DateTime.Now.AddDays(30)),
                    d.CurrentBalance
                })
                .OrderByDescending(x => x.MonthlyIncome);

            Console.WriteLine("\nПроекция (доход за 30 дней):");
            foreach (var info in depositInfo)
            {
                Console.WriteLine($" {info.Name}: {info.MonthlyIncome.ToCurrencyString()} (баланс: {info.CurrentBalance.ToCurrencyString()})");
            }
        }
    }
}
