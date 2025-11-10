using ConsoleApp.Models.Enums;
using System;

namespace ConsoleApp.Models
{
    public class Transaction
    {
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public decimal Balance { get; set; }
        public string Description { get; set; }

        public Transaction(DateTime date, TransactionType type, decimal amount, decimal balance, string description = "")
        {
            Date = date;
            Type = type;
            Amount = amount;
            Balance = balance;
            Description = description;
        }

        public override string ToString()
        {
            return $"{Date:yyyy-MM-dd} | {Type,-10} | {Amount,10:C2} | {Balance,10:C2} | {Description}";
        }
    }
}
