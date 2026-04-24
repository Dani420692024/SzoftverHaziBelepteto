using System.Text;

namespace Belepteto
{
    enum StudentAction
    {
        BELEPETT = 1,
        TAVOZOTT = 2,
        EBEDEL = 3,
        KOLCSONOZ = 4
    }
    
    struct StudentLog
    {
        public string StudentID;
        public TimeOnly ActionTime;
        public StudentAction StudentAction;

        public StudentLog(string rawLineOFData)
        {
            string[] dataArray = rawLineOFData.Split(" ");

            StudentID = dataArray[0];
            ActionTime = TimeOnly.Parse(dataArray[1]);
            StudentAction = (StudentAction)int.Parse(dataArray[2]);
        }   
    }

    class IDK
    {
        private static List<StudentLog> studentLogs = new();
        private static int lunchGiven;
        private static int booksGiven;

        public static void Main()
        {
            ReadData();
            DayStat();
            CreateFileForLateArrivals();
            CountLunch();
            CountBooks();
            CheckBooksandLunch();
            CheckBackdoorLeaves();
            SearchForStudent();
        }

        private static void SearchForStudent()
        {
            Console.WriteLine("7. feladat");
            Console.Write("Egy tanuló azonosítója=");

            var input = Console.ReadLine();

            var entered = studentLogs.Where(s => s.StudentID == input && s.StudentAction == StudentAction.BELEPETT).OrderBy(s => s.ActionTime).ToList();
            var left = studentLogs.Where(s => s.StudentID == input && s.StudentAction == StudentAction.TAVOZOTT).OrderBy(s => s.ActionTime).ToList();

            if (entered.Count == 0)
            {
                Console.WriteLine("Ilyen azonosítójú tanuló aznap nem volt az iskolában.");
                return;
            }

            var timeSpent = left[left.Count-1].ActionTime - entered[0].ActionTime;

            Console.WriteLine($"A tanuló érkezése és távozása között {timeSpent.Hours} óra {timeSpent.Minutes} perc telt el.");
        }

        private static void CheckBackdoorLeaves()
        {
            Console.WriteLine("6. feladat");

            var leftThroughBack = studentLogs.Where(s => s.StudentAction == StudentAction.TAVOZOTT && s.ActionTime >= new TimeOnly(10, 45) && s.ActionTime <  new TimeOnly(10, 50)).Select(s => s.StudentID).ToHashSet();
            var enteredThroughMain = studentLogs.Where(s => s.StudentAction == StudentAction.BELEPETT && s.ActionTime >= new TimeOnly(10, 50) && s.ActionTime <= new TimeOnly(11, 00)).Select(s => s.StudentID).ToHashSet();
            var affected = leftThroughBack.Intersect(enteredThroughMain).ToList();

            Console.WriteLine("Az érintett tanulók:");
            Console.WriteLine(string.Join(" ", affected));
        }

        private static void CheckBooksandLunch()
        {
            if (lunchGiven > booksGiven)
            {
                Console.WriteLine("Nem voltak többen, mint a menzán.");
            } else if (lunchGiven < booksGiven)
            {
                Console.WriteLine("Többen voltak, mint a menzán.");
            } else
            {
                Console.WriteLine("Ugyan annyian kölcsönöztek, mint ebédeltek.");
            }
        }
        
        private static void CountBooks()
        {
            booksGiven = studentLogs.Count(s => s.StudentAction == StudentAction.KOLCSONOZ);

            Console.WriteLine("5. feladat");
            Console.WriteLine($"Aznap {booksGiven} tanuló kölcsönzött a könyvtárban.");
        }

        private static void CountLunch()
        {
            lunchGiven = studentLogs.Count(s => s.StudentAction == StudentAction.EBEDEL);

            Console.WriteLine("4. feladat");
            Console.WriteLine($"A menzán aznap {lunchGiven} tanuló ebédelt.");
        }

        private static void DayStat()
        {
            var orderedList = studentLogs.OrderBy(s => s.ActionTime);
            TimeOnly start = orderedList.First().ActionTime;
            TimeOnly end = orderedList.Last().ActionTime;

            Console.WriteLine("2. feladat");
            Console.WriteLine($"Az első tanuló {FormatTime(start.Hour)}:{FormatTime(start.Minute)}-kor lépett be a főkapun.\nAz utolsó tanuló {FormatTime(end.Hour)}:{FormatTime(end.Minute)}-kor lépett ki a főkapun.");
        }

        private static void CreateFileForLateArrivals()
        {
            StreamWriter streamWriter = new("kesok.txt");

            var students = studentLogs.Where(s => s.StudentAction == StudentAction.BELEPETT).Where(s => new TimeOnly(7, 50) < s.ActionTime && s.ActionTime <= new TimeOnly(8, 15));

            foreach (var item in students)
            {
                streamWriter.WriteLine($"{item.ActionTime} {item.StudentID}");
            }

            streamWriter.Close();
        }

        private static void ReadData()
        {
            StreamReader StreamReader = new("./bedat.txt", Encoding.UTF8);

            while(!StreamReader.EndOfStream)
            {
                var line = StreamReader.ReadLine();

                if (string.IsNullOrEmpty(line)) continue;

                studentLogs.Add(new StudentLog(line));
            }

            StreamReader.Close();
        }

        private static string FormatTime(int time)
        {
            return time < 10 ? "0" + time : time.ToString();
        }
    }
}