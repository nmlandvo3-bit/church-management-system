using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ChurchManagementSystem.Core
{
    /// <summary>
    /// Fills a new, empty database with made-up records for trying the program. Every person, number and amount is invented.
    /// The records are saved with the same code as those typed by hand, so they follow the same rules. Dates count back from today.
    /// </summary>
    internal sealed class ExampleData
    {
        private const string FinanceScript = "ChurchManagementSystem.Core.example_finance.sql";
        private static readonly string[] Streets = { "Maple Street", "River Road", "Hill Avenue", "Station Road", "Garden Lane", "Lake View" };
        private readonly string connectionString;
        private readonly DateTime today = DateTime.Today;
        private int phone = 5550100;

        public ExampleData(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public void Add()
        {
            if ((int)Value("SELECT (SELECT COUNT(*) FROM dbo.NewMembers) + (SELECT COUNT(*) FROM dbo.FinanceTransactions) + (SELECT COUNT(*) FROM dbo.NewAdmissions)") > 0)
                throw new InvalidOperationException("Example records can only be added to an empty database.");
            Members();
            Ministries();
            Staff();
            Assets();
            Preschool();
            DatabaseSetup.RunScript(connectionString, FinanceScript);
        }

        private void Members()
        {
            var store = new MemberStore(connectionString);
            // Name, gender, age, group, marital status, months since joining
            string[] people =
            {
                "Daniel Brooks|Male|52|Father|Married|118", "Grace Brooks|Female|49|Mother|Married|118", "Samuel Carter|Male|44|Father|Married|96", "Ruth Carter|Female|41|Mother|Married|96",
                "Naomi Okoro|Female|37|Mother|Married|71", "Peter Okoro|Male|39|Father|Married|71", "Esther Lin|Female|33|Mother|Married|52", "Jonathan Lin|Male|35|Father|Married|52",
                "Margaret Hale|Female|71|GrandMother|Widowed|210", "Walter Hale|Male|74|GrandFather|Married|215", "Rosa Mendes|Female|68|GrandMother|Married|160", "Hannah Reed|Female|24|Youth|Single|38",
                "Caleb Reed|Male|21|Youth|Single|38", "Lydia Mendes|Female|19|Youth|Single|29", "Isaac Osei|Male|23|Youth|Single|17", "Miriam Osei|Female|20|Youth|Single|17",
                "Joel Carter|Male|16|Youth|Single|40", "Abigail Lin|Female|11|Junior|Single|24", "Noah Okoro|Male|10|Junior|Single|22", "Leah Brooks|Female|12|Junior|Single|45",
                "Thomas Ward|Male|58|Father|Married|9", "Eunice Ward|Female|55|Mother|Married|9", "Aaron Pike|Male|29|Youth|Single|4", "Clara Nunez|Female|27|Youth|Single|2"
            };
            for (int i = 0; i < people.Length; i++)
            {
                string[] p = people[i].Split('|');
                store.Add(new Member
                {
                    Name = p[0], Gender = p[1], BirthDate = Born(Number(p[2]), i), Group = p[3], Marital = p[4], Joined = today.AddMonths(-Number(p[5])).AddDays(-i % 20),
                    Mobile = Phone(), Email = Email(p[0]), Address = Address(i), Photo = Portrait(p[0], i)
                });
            }
        }

        private void Ministries()
        {
            var store = new MinistryStore(connectionString);
            string[] texts = { "Psalm 23", "John 3:16-21", "Romans 8:28-39", "Matthew 5:1-12", "Isaiah 40:28-31", "Luke 15:11-32", "Philippians 4:4-9", "James 1:2-8" };
            string[] preachers = { "Pastor Daniel Brooks", "Samuel Carter", "Pastor Daniel Brooks", "Peter Okoro" };
            DateTime sunday = today.AddDays(-(int)today.DayOfWeek);
            for (int week = -16; week <= 4; week++)
            {
                DateTime day = sunday.AddDays(7 * week);
                int n = week + 16;
                Service("Sunday service", preachers[n % 4], texts[n % 8], day, "09:00", "11:30");
                if (n % 2 == 0) Service("Bible study", "Ruth Carter", texts[(n + 3) % 8], day.AddDays(3), "18:00", "19:30");
                if (n % 4 == 1) Service("Youth evening", "Hannah Reed", texts[(n + 5) % 8], day.AddDays(5), "17:30", "19:30");
            }

            string[] absences = { "Isaac Osei|1|Travelling", "Rosa Mendes|1|Not well", "Joel Carter|2|School trip", "Jonathan Lin|3|At work", "Margaret Hale|4|Not well", "Aaron Pike|6|Travelling", "Lydia Mendes|7|Examinations", "Thomas Ward|9|Visiting family" };
            foreach (string[] a in absences.Select(x => x.Split('|')))
            {
                Member member = store.FindMember(a[0]);
                store.Add(MinistryView.Absences, new MinistryRecord { Name = a[0], Date = sunday.AddDays(-7 * Number(a[1])), Mobile = member.Mobile, Address = member.Address, Reason = a[2] });
            }

            string[] baptisms = { "Hannah Reed|24|9", "Caleb Reed|21|9", "Isaac Osei|23|5", "Miriam Osei|20|5", "Lydia Mendes|19|1", "Aaron Pike|29|1" };
            foreach (string[] b in baptisms.Select(x => x.Split('|')))
                store.Add(MinistryView.Baptisms, new MinistryRecord { Name = b[0], Age = b[1], Date = sunday.AddMonths(-Number(b[2])), Pastor = "Daniel Brooks", Venue = "Lake View" });

            string[] converts = { "Aaron Pike|29|4", "Clara Nunez|27|2", "Victor Stone|34|2", "Julia Fern|31|1", "Oscar Bell|45|0" };
            int number = 0;
            foreach (string[] c in converts.Select(x => x.Split('|')))
                store.Add(MinistryView.Converts, new MinistryRecord { Name = c[0], Age = c[1], Date = sunday.AddMonths(-Number(c[2])), Pastor = "Daniel Brooks", Scripture = texts[number], Address = Address(number++) });

            store.Add(MinistryView.Deaths, new MinistryRecord { Name = "Edith Marlow", Age = "86", BirthDate = today.AddMonths(-7).AddYears(-86).AddDays(-40), Joined = today.AddYears(-31), Date = today.AddMonths(-7), Address = "4 Garden Lane, Example Town", CertificateId = "100200" });
            store.Add(MinistryView.Deaths, new MinistryRecord { Name = "Henry Colt", Age = "79", BirthDate = today.AddMonths(-2).AddYears(-79).AddDays(-90), Joined = today.AddYears(-18), Date = today.AddMonths(-2), Address = "19 Hill Avenue, Example Town", CertificateId = "100201" });

            string[] teachers = { "Grace Brooks|Female|49|Junior Teacher", "Esther Lin|Female|33|Junior Teacher", "Hannah Reed|Female|24|Youth Teacher", "Samuel Carter|Male|44|Bible Study Teacher", "Ruth Carter|Female|41|Bible Study Teacher" };
            foreach (string[] t in teachers.Select(x => x.Split('|')))
            {
                Member member = store.FindMember(t[0]);
                store.Add(MinistryView.Teachers, new MinistryRecord { Name = t[0], Gender = t[1], BirthDate = member.BirthDate, Mobile = member.Mobile, Email = member.Email, Class = t[3], Address = member.Address });
            }
        }

        /// <summary>Services of earlier months cannot be added by hand, so these are written directly.</summary>
        private void Service(string name, string preacher, string scripture, DateTime day, string start, string end)
        {
            Run("INSERT INTO dbo.AECChurchServices (Service_Name, Preacher, Scripture, Service_Date, StartTime, EndTime) VALUES (@p0, @p1, @p2, @p3, @p4, @p5)", name, preacher, scripture, day, start, end);
        }

        private void Staff()
        {
            var store = new StaffStore(connectionString);
            foreach (string[] s in new[] { "Daniel Brooks|Pastor", "Thomas Ward|Usher", "Eunice Ward|Usher", "Caleb Reed|Drummer", "Miriam Osei|Singer", "Isaac Osei|Keyboard Player" }.Select(x => x.Split('|')))
            {
                StaffMember person = store.FromMember(s[0]);
                person.Role = s[1];
                store.Add(person);
            }

            int i = 0;
            foreach (string[] s in new[] { "Olivia Grant|Female|46|Cleaner", "Martin Frost|Male|51|Groundsman", "Priya Nair|Female|34|Pre-School Teacher" }.Select(x => x.Split('|')))
                store.Add(new StaffMember { Name = s[0], Gender = s[1], BirthDate = Born(Number(s[2]), 40 + i), Role = s[3], Mobile = Phone(), Email = Email(s[0]), Address = Address(i + 2), Photo = Portrait(s[0], i++) });
        }

        private void Assets()
        {
            var store = new AssetStore(connectionString);
            foreach (string[] a in new[]
            {
                "1|Plastic chairs|180", "1|Folding tables|24", "1|Wooden benches|16", "1|Pulpit|1", "2|Keyboard|2", "2|Drum kit|1", "2|Microphones|10", "2|Loudspeakers|4", "2|Acoustic guitar|3",
                "3|Large pots|8", "3|Plates|150", "3|Tea urns|3", "3|Gas stove|2", "4|Lawn mower|1", "4|Ladders|3", "4|Garden spades|6", "4|Electric drill|2"
            }.Select(x => x.Split('|'))) store.AddItem(Number(a[0]), a[1], Number(a[2]), today.AddDays(-400 + a[1].Length * 9));

            // Item, borrower, quantity, days ago, returned, days ago, serial numbers
            foreach (string[] l in new[]
            {
                "Plastic chairs|Samuel Carter|40|75|40|72|CH001-CH040", "Plastic chairs|Peter Okoro|30|9|0|0|CH041-CH070", "Folding tables|Naomi Okoro|6|33|4|30|TB01-TB06", "Microphones|Hannah Reed|2|20|2|18|MC03, MC04",
                "Loudspeakers|Caleb Reed|1|5|0|0|LS02", "Large pots|Eunice Ward|3|14|0|0|PT01-PT03", "Plates|Grace Brooks|60|48|60|46|None", "Ladders|Thomas Ward|1|3|0|0|LD02", "Garden spades|Walter Hale|2|27|2|21|GS01, GS02"
            }.Select(x => x.Split('|')))
            {
                int asset = Asset(l[0]);
                store.Lend(new AssetLoan { AssetId = asset, BorrowedTo = l[1], Quantity = Number(l[2]), Date = today.AddDays(-Number(l[3])), Mobile = Phone(), Address = Address(l[1].Length), SerialNumbers = l[6] });
                if (l[4] != "0") store.Return((int)Value("SELECT LoanID FROM dbo.AssetLoans WHERE AssetID = @p0 AND BorrowedTo = @p1", asset, l[1]), Number(l[4]), today.AddDays(-Number(l[5])), "None");
            }

            store.RecordDamage(Asset("Plastic chairs"), 5, today.AddDays(-60), "CH101-CH105");
            store.RecordDamage(Asset("Microphones"), 1, today.AddDays(-25), "MC07");
            store.RecordDamage(Asset("Plates"), 12, today.AddDays(-46), "None");
        }

        private int Asset(string name) => (int)Value("SELECT AssetID FROM dbo.Assets WHERE Name = @p0", name);

        private void Preschool()
        {
            var teachers = new PreschoolTeacherStore(connectionString);
            int i = 0;
            foreach (string[] t in new[] { "Priya Nair|Female|34|Reading and writing", "Helen Moss|Female|42|Numbers and nature", "Victor Lane|Male|29|Music and sport" }.Select(x => x.Split('|')))
                teachers.Add(new PreschoolTeacher { Name = t[0], Gender = t[1], BirthDate = Born(Number(t[2]), 60 + i), Subjects = t[3], Mobile = Phone(), Email = Email(t[0]), Address = Address(i), NationalId = "000000000" + ++i });

            var learners = new LearnerStore(connectionString);
            // Child, gender, age in months, medical information, first names of the parents
            string[] children =
            {
                "Ella Lin|Female|50|None|Esther|Jonathan", "Micah Okoro|Male|47|Peanut allergy|Naomi|Peter", "Sofia Mendes|Female|44|None|Carmen|Luis", "Ethan Frost|Male|49|None|Dana|Martin",
                "Zoe Grant|Female|42|Asthma, has an inhaler|Olivia|", "Lucas Vale|Male|46|None|Irene|Paul", "Maya Stone|Female|51|None|Tina|Victor", "Owen Bell|Male|43|None|Sara|Oscar",
                "Amelia Cross|Female|63|None|Joan|Mark", "Benjamin Shaw|Male|66|None|Kate|Alan", "Chloe Rivers|Female|61|Wears glasses|Nina|", "David Park|Male|68|None|Mina|John",
                "Freya Holt|Female|64|None|Elsa|Simon", "George Amari|Male|70|Milk allergy|Leila|Karim", "Ivy Fern|Female|62|None|Julia|Robert"
            };
            for (i = 0; i < children.Length; i++)
            {
                string[] c = children[i].Split('|');
                string family = c[0].Substring(c[0].IndexOf(' ')), home = Address(i);
                var learner = new Learner
                {
                    Name = c[0], Gender = c[1], BirthDate = today.AddMonths(-Number(c[2])).AddDays(-i), Medical = c[3], Nationality = "Example country", Admitted = today.AddDays(-250 + i * 9), Town = "Example Town",
                    BirthCertificate = "EX-" + (1001 + i), Photo = Portrait(c[0], i + 3), Mother = new LearnerContact { Name = c[4] + family, Mobile = Phone(), Address = home }
                };
                if (c[5] != "") learner.Father = new LearnerContact { Name = c[5] + family, Mobile = Phone(), Address = home };
                else learner.Guardian = new LearnerContact { Name = "Agnes" + family, Mobile = Phone(), Address = home };
                if (i % 4 == 0) learner.Collector = new LearnerContact { Name = "Robin" + family, Mobile = Phone() };
                learners.Add(learner);
            }

            Classes(children.Select(c => c.Split('|')[0]).ToArray());
        }

        private void Classes(string[] children)
        {
            var store = new ClassStore(connectionString);
            string[] subjects = { "Reading", "Numbers", "Drawing", "Music", "Nature", "Bible stories", "Sport" };
            foreach (string subject in subjects) store.AddSubject(subject);
            string[] names = { "A", "B" };
            for (int k = 0; k < 2; k++)
            {
                string name = names[k], teacher = k == 0 ? "Priya Nair" : "Helen Moss";
                string[] group = k == 0 ? children.Take(8).ToArray() : children.Skip(8).ToArray();
                foreach (string child in group) store.AddLearner(name, child);
                store.AddClassTeacher(name, teacher);
                var timetable = new Timetable { Teacher = teacher };
                for (int day = 0; day < Timetable.Days; day++)
                    for (int lesson = 0; lesson < Timetable.Lessons; lesson++) timetable.Subjects[day, lesson] = subjects[(day * 3 + lesson * 2 + k) % subjects.Length];
                store.SaveTimetable(name, timetable);

                DateTime monday = ClassStore.MondayOf(today);
                for (int week = 5; week >= 0; week--)
                {
                    DateTime start = monday.AddDays(-7 * week);
                    RegisterLine[] lines = store.Week(name, start);
                    for (int child = 0; child < lines.Length; child++)
                        for (int day = 0; day < 5; day++)
                            if (start.AddDays(day) <= today) lines[child].Days[day] = (child * 5 + day * 3 + week * 7 + k) % 13 == 0 ? "A" : "P";
                    store.SaveWeek(name, start, lines);
                }
            }
        }

        private DateTime Born(int age, int number) => today.AddYears(-age).AddDays(-(number * 37 + 11) % 360);
        private static string Address(int number) => (3 + number * 7) + " " + Streets[number % Streets.Length] + ", Example Town";
        private static string Email(string name) => name.ToLowerInvariant().Replace(' ', '.') + "@example.org";
        private string Phone() => (phone++).ToString(CultureInfo.InvariantCulture);
        private static int Number(string text) => int.Parse(text, CultureInfo.InvariantCulture);

        /// <summary>A drawn picture with the initials, instead of a photo of a real person.</summary>
        internal static byte[] Portrait(string name, int number)
        {
            Color[] colours = { Color.FromArgb(0, 118, 106), Color.FromArgb(62, 88, 140), Color.FromArgb(140, 84, 52), Color.FromArgb(110, 72, 130), Color.FromArgb(70, 110, 60), Color.FromArgb(150, 60, 80) };
            string initials = string.Concat(name.Split(' ').Select(w => w[0]));
            using (var picture = new Bitmap(240, 280))
            using (Graphics g = Graphics.FromImage(picture))
            using (var back = new SolidBrush(colours[number % colours.Length]))
            using (var light = new SolidBrush(Color.FromArgb(60, Color.White)))
            using (var font = new Font("Segoe UI", 64, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var centre = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var stream = new MemoryStream())
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillRectangle(back, 0, 0, 240, 280);
                g.FillEllipse(light, 60, 40, 120, 120);
                g.FillEllipse(light, 10, 180, 220, 220);
                g.DrawString(initials, font, Brushes.White, new RectangleF(0, 0, 240, 280), centre);
                picture.Save(stream, ImageFormat.Png);
                return stream.ToArray();
            }
        }

        private void Run(string sql, params object[] values)
        {
            using (var connection = new SqlConnection(connectionString))
            using (SqlCommand command = Db.Command(connection, sql, values))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private object Value(string sql, params object[] values)
        {
            using (var connection = new SqlConnection(connectionString))
            using (SqlCommand command = Db.Command(connection, sql, values))
            {
                connection.Open();
                return command.ExecuteScalar();
            }
        }
    }
}
