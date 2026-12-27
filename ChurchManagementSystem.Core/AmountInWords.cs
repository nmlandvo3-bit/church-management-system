using System;

namespace ChurchManagementSystem.Core
{
    /// <summary>Writes an amount in words for receipts, so that it cannot be changed with a pen.</summary>
    public static class AmountInWords
    {
        private static readonly string[] Small =
        {
            "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"
        };

        private static readonly string[] Tens = { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };
        private static readonly string[] Groups = { "", " thousand", " million", " billion", " trillion", " quadrillion" };

        public static string Of(decimal amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            var whole = (long)decimal.Truncate(amount);
            var cents = (int)((amount - whole) * 100);
            string words = whole == 0 ? Small[0] : "";
            for (int group = 0; whole > 0; group++, whole /= 1000)
            {
                var part = (int)(whole % 1000);
                if (part > 0) words = Hundreds(part) + Groups[group] + (words == "" ? "" : " " + words);
            }

            return char.ToUpperInvariant(words[0]) + words.Substring(1) + " Emalangeni" + (cents == 0 ? " only" : " and " + Hundreds(cents) + (cents == 1 ? " cent" : " cents"));
        }

        private static string Hundreds(int n)
        {
            string words = n >= 100 ? Small[n / 100] + " hundred" : "";
            n %= 100;
            if (n == 0) return words;
            string rest = n < 20 ? Small[n] : Tens[n / 10] + (n % 10 == 0 ? "" : "-" + Small[n % 10]);
            return words == "" ? rest : words + " and " + rest;
        }
    }
}
