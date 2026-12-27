using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ChurchManagementSystem.Core
{
    /// <summary>The grades of the preschool report. Every subject counts 50 marks.</summary>
    public static class MarkSheet
    {
        public const int Most = 50;
        public static readonly string[] Subjects = { "Siswati Language", "English Language", "Maths", "Religious Study", "Shapes" };

        /// <summary>Reads a mark from 0 to 50. Returns null for anything else.</summary>
        public static int? Mark(string text)
        {
            return int.TryParse((text ?? "").Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int mark) && mark <= Most ? mark : (int?)null;
        }

        /// <summary>Religious Study needs 45 for an A and 40 for a B, the other subjects 40 and 35.</summary>
        public static string Grade(string subject, int mark)
        {
            int more = subject == "Religious Study" ? 5 : 0;
            return mark >= 40 + more ? "A" : mark >= 35 + more ? "B" : mark >= 30 ? "C" : mark >= 25 ? "D" : "F";
        }

        public static string TotalGrade(int total)
        {
            return total >= 220 ? "A" : total >= 190 ? "B" : total >= 160 ? "C" : total >= 130 ? "D" : "Fail";
        }

        public static string Percent(int marks, int most)
        {
            return (100m * marks / most).ToString("0.#", CultureInfo.InvariantCulture) + "%";
        }

        /// <summary>The lines of the printed report, for one mark in each subject.</summary>
        public static IEnumerable<KeyValuePair<string, string>> Lines(IReadOnlyList<int> marks)
        {
            for (int i = 0; i < Subjects.Length; i++)
                yield return new KeyValuePair<string, string>(Subjects[i], marks[i] + " of " + Most + "     " + Percent(marks[i], Most) + "     Grade " + Grade(Subjects[i], marks[i]));
            int total = marks.Sum(), most = Most * Subjects.Length;
            yield return new KeyValuePair<string, string>("Total", total + " of " + most + "     " + Percent(total, most) + "     Grade " + TotalGrade(total));
        }
    }
}
