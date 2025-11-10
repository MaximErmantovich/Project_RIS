using System;

namespace ConsoleApp.Models
{
    public partial class BankAccount : Deposit
    {
        public string AccountNumber { get; set; }
        public string OwnerName { get; set; }

        // Статическое readonly поле
        public static readonly string BankName = "Universal Bank";

        public BankAccount() : base() { }

        public BankAccount(int id, string name, decimal rate, bool capitalization, decimal minAmount, string accountNumber, string ownerName)
            : base(id, name, rate, capitalization, minAmount)
        {
            AccountNumber = accountNumber;
            OwnerName = ownerName;
        }

        // Переопределение виртуального метода
        public override bool OpenAccount(decimal initialAmount, DateTime openDate)
        {
            if (initialAmount < MinAmount * 0.5m)
                throw new ArgumentException($"Для банковского счета минимальная сумма: {MinAmount * 0.5m:C}");

            return base.OpenAccount(initialAmount, openDate);
        }

        // Переопределение виртуального метода
        public override decimal CalculateInterest(DateTime targetDate)
        {
            if (!IsActive) return 0;

            // Для банковского счета минимальный период для начисления процентов - 1 день
            var days = (targetDate - OpenDate).Days;
            if (days < 1) return 0;

            var dailyRate = InterestRate / 365 / 100;
            return CurrentBalance * dailyRate * days;
        }

        public new string ToString()
        {
            return $"{base.ToString()} | Владелец: {OwnerName} | Номер: {AccountNumber}";
        }
    }
}
