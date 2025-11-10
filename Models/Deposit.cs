using ConsoleApp.Models.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ConsoleApp.Models
{
    public partial class Deposit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal InterestRate { get; set; }
        public bool Capitalization { get; set; }
        public decimal MinAmount { get; set; }
        public DateTime OpenDate { get; set; }
        public DateTime? CloseDate { get; set; }
        public decimal CurrentBalance { get; set; }
        public bool IsActive { get; set; }

        private List<Transaction> _transactions;
        public ReadOnlyCollection<Transaction> Transactions => _transactions?.AsReadOnly();

        // Константы
        public const decimal MAX_DEPOSIT_AMOUNT = 1000000m;
        public static readonly TimeSpan MIN_DEPOSIT_PERIOD = TimeSpan.FromDays(30);

        // Статическое поле
        public static int TotalDepositsCreated = 0;

        public Deposit()
        {
            _transactions = new List<Transaction>();
            TotalDepositsCreated++;
        }

        public Deposit(int id, string name, decimal rate, bool capitalization, decimal minAmount)
            : this()
        {
            Id = id;
            Name = name;
            InterestRate = rate;
            Capitalization = capitalization;
            MinAmount = minAmount;
            IsActive = false;
        }
        // Виртуальный метод
        public virtual bool OpenAccount(decimal initialAmount, DateTime openDate)
        {
            if (initialAmount < MinAmount)
                throw new ArgumentException($"Минимальная сумма для открытия: {MinAmount:C}");

            if (initialAmount > MAX_DEPOSIT_AMOUNT)
                throw new ArgumentException($"Максимальная сумма депозита: {MAX_DEPOSIT_AMOUNT:C}");

            OpenDate = openDate;
            CurrentBalance = initialAmount;
            IsActive = true;

            AddTransaction(openDate, TransactionType.Open, initialAmount, CurrentBalance, "Открытие счета");
            return true;
        }

        // Виртуальный метод
        public virtual decimal CalculateInterest(DateTime targetDate)
        {
            if (!IsActive) return 0;

            var days = (targetDate - OpenDate).Days;
            if (days <= 0) return 0;

            var dailyRate = InterestRate / 365 / 100;
            return CurrentBalance * dailyRate * days;
        }

        // Перегруженный метод
        public decimal CalculateInterest(DateTime fromDate, DateTime toDate)
        {
            if (!IsActive) return 0;

            var days = (toDate - fromDate).Days;
            if (days <= 0) return 0;

            var dailyRate = InterestRate / 365 / 100;
            return CurrentBalance * dailyRate * days;
        }

        public void AddFunds(decimal amount, DateTime date)
        {
            if (!IsActive) throw new InvalidOperationException("Счет не активен");
            if (amount <= 0) throw new ArgumentException("Сумма пополнения должна быть положительной");

            CurrentBalance += amount;
            AddTransaction(date, TransactionType.Deposit, amount, CurrentBalance, "Пополнение счета");
        }

        public decimal WithdrawInterest(DateTime date)
        {
            if (!IsActive) throw new InvalidOperationException("Счет не активен");

            var interest = CalculateInterest(date);
            if (interest > 0)
            {
                AddTransaction(date, TransactionType.Withdraw, interest, CurrentBalance, "Снятие процентов");
                return interest;
            }
            return 0;
        }

        public void ApplyCapitalization(DateTime date)
        {
            if (!IsActive || !Capitalization) return;

            var interest = CalculateInterest(date);
            if (interest > 0)
            {
                CurrentBalance += interest;
                AddTransaction(date, TransactionType.Interest, interest, CurrentBalance, "Капитализация процентов");
            }
        }

        // Виртуальный метод
        public virtual bool CloseAccount(DateTime closeDate)
        {
            if (!IsActive) throw new InvalidOperationException("Счет уже закрыт");
            if (closeDate < OpenDate) throw new ArgumentException("Дата закрытия не может быть раньше даты открытия");

            // Применяем последнюю капитализацию
            if (Capitalization)
            {
                ApplyCapitalization(closeDate);
            }

            CloseDate = closeDate;
            IsActive = false;

            AddTransaction(closeDate, TransactionType.Close, 0, CurrentBalance, "Закрытие счета");
            return true;
        }

        public decimal GetTotalIncome()
        {
            return Transactions
                .Where(t => t.Type == TransactionType.Interest)
                .Sum(t => t.Amount);
        }

        private void AddTransaction(DateTime date, TransactionType type, decimal amount, decimal balance, string description)
        {
            _transactions.Add(new Transaction(date, type, amount, balance, description));
        }

        public override string ToString()
        {
            return $"{Id}: {Name} | {InterestRate}% | Баланс: {CurrentBalance:C} | {(IsActive ? "Активен" : "Закрыт")}";
        }
    }
}
