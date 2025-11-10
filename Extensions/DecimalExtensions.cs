using System;

namespace ConsoleApp.Extensions
{
    public static class DecimalExtensions
    {
        // Метод расширения для decimal
        public static string ToCurrencyString(this decimal value, string currencySymbol = "₽")
        {
            return $"{value:N2}{currencySymbol}";
        }

        public static bool IsPositive(this decimal value)
        {
            return value > 0;
        }

        public static decimal ApplyTax(this decimal value, decimal taxRate)
        {
            return value * (1 - taxRate / 100);
        }
    }
}