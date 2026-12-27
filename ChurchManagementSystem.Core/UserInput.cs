using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ChurchManagementSystem.Core
{
    /// <summary>Turns typed text into values, with messages that are safe to show to users.</summary>
    public static class UserInput
    {
        private static readonly Regex PhonePattern = new Regex(@"^\+?[0-9]{5,15}$");

        /// <summary>Returns a phone number as text, so that a leading 0 or + is kept.</summary>
        public static string Phone(string text)
        {
            string number = (text ?? "").Replace(" ", "").Replace("-", "");
            if (PhonePattern.IsMatch(number)) return number;
            throw new FormatException("Please enter a valid phone number, for example 76123456 or +26876123456.");
        }

        /// <summary>True for keys that may be typed into a phone number box.</summary>
        public static bool IsPhoneKey(char key)
        {
            return char.IsControl(key) || (key >= '0' && key <= '9') || key == '+' || key == ' ';
        }

        /// <summary>Combines a month and a day number, refusing days that the month does not have.</summary>
        public static DateTime DayOfMonth(DateTime month, string day)
        {
            if (int.TryParse(day, out int number) && number >= 1 && number <= DateTime.DaysInMonth(month.Year, month.Month))
            {
                return new DateTime(month.Year, month.Month, number);
            }

            throw new FormatException("Please choose a day that exists in the selected month.");
        }

        /// <summary>Returns a date in the user's regional format, or null when the text is blank.</summary>
        public static DateTime? OptionalDate(string text, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime date))
            {
                return date.Date;
            }

            throw new FormatException("Please enter a valid " + fieldName + ".");
        }
    }
}
