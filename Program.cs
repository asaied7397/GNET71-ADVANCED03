namespace GNET71_ADV03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Exercise1StudentGradeManager();
            PrintSeparator();
            Exercise2Leaderboard();
            PrintSeparator();
            Exercise3PhoneBook();
            PrintSeparator();
            Exercise4UniqueEmailValidator();
            PrintSeparator();
            Exercise5PrintQueueSimulator();
            PrintSeparator();
            Exercise6BrowserHistory();
        }

        static void Exercise1StudentGradeManager()
        {
            Console.WriteLine("Exercise 1: Student Grade Manager");
            Console.WriteLine();

            List<int> grades = new List<int>
            {
                85,
                92,
                78,
                95,
                88,
                70,
                100,
                65
            };

            Console.WriteLine($"Grades: {string.Join(", ", grades)}");
            Console.WriteLine($"Count: {grades.Count}");
            Console.WriteLine($"First Grade: {grades.First()}");
            Console.WriteLine($"Last Grade: {grades.Last()}");
            grades.Sort();
            Console.WriteLine($"Sorted Grades: {string.Join(", ", grades)}");
            int firstAbove90 = grades.First(grade => grade > 90);
            Console.WriteLine($"First Grade Above 90: {firstAbove90}");
            List<int> failingGrades = grades.Where(grade => grade < 75).ToList();
            Console.WriteLine($"Failing Grades: {string.Join(", ", failingGrades)}");
            grades.RemoveAll(grade => grade < 75);
            Console.WriteLine($"After Removing Failing Grades: {string.Join(", ", grades)}");
            bool hasPerfectGrade = grades.Any(grade => grade == 100);
            Console.WriteLine($"Contains Grade 100: {hasPerfectGrade}");
            List<string> gradeStrings = grades.Select(grade => $"Grade: {grade}").ToList();
            Console.WriteLine("Grade Strings:");
            foreach (string grade in gradeStrings)
            {
                Console.WriteLine(grade);
            }
        }

        static void Exercise2Leaderboard()
        {
            Console.WriteLine("Exercise 2: Leaderboard");
            Console.WriteLine();
            SortedDictionary<int, string> leaderboard =
                new SortedDictionary<int, string>
                {
                    { 500, "Ahmed" },
                    { 200, "Sara" },
                    { 800, "Ali" },
                    { 350, "Mona" }
                };
            Console.WriteLine("Leaderboard:");
            foreach (KeyValuePair<int, string> player in leaderboard)
            {
                Console.WriteLine($"{player.Key} = {player.Value}");
            }
            Console.WriteLine($"First Key: {leaderboard.Keys.First()}");
            Console.WriteLine($"First Value: {leaderboard.Values.First()}");
            bool score500Exists = leaderboard.ContainsKey(500);
            Console.WriteLine($"Score 500 Exists: {score500Exists}");
            bool player999Found = leaderboard.TryGetValue(999, out string? player999);
            if (player999Found)
            {
                Console.WriteLine($"Player With Score 999: {player999}");
            }
            else
            {
                Console.WriteLine("Player With Score 999: Not Found");
            }
            leaderboard.Remove(200);
            Console.WriteLine();
            Console.WriteLine("Leaderboard After Removing Score 200:");
            foreach (KeyValuePair<int, string> player in leaderboard)
            {
                Console.WriteLine($"{player.Key} = {player.Value}");
            }
        }
        static void Exercise3PhoneBook()
        {
            Console.WriteLine("Exercise 3: Phone Book");
            Console.WriteLine();
            Dictionary<string, string> phoneBook =
                new Dictionary<string, string>
                {
                    { "Ahmed", "01011111111" },
                    { "Sara", "01022222222" },
                    { "Ali", "01033333333" },
                    { "Mona", "01044444444" }
                };

            phoneBook["Omar"] = "01055555555";
            Console.WriteLine($"Omar Added: {phoneBook["Omar"]}");
            try
            {
                phoneBook.Add("Ahmed", "01100000000");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Duplicate Add Error: {ex.Message}");
            }

            bool tryAddResult = phoneBook.TryAdd("Ahmed", "01100000000");
            Console.WriteLine($"TryAdd Duplicate Succeeded: {tryAddResult}");
            bool contactExists = phoneBook.TryGetValue("Youssef", out string? phoneNumber);
            Console.WriteLine($"Youssef Exists: {contactExists}");
            string fallback = phoneBook.GetValueOrDefault("Youssef", "Not Found");
            Console.WriteLine($"Youssef Phone: {fallback}");
            Console.WriteLine($"Keys: {string.Join(", ", phoneBook.Keys)}");
            Console.WriteLine($"Values: {string.Join(", ", phoneBook.Values)}");
        }

        static void Exercise4UniqueEmailValidator()
        {
            Console.WriteLine("Exercise 4: Unique Email Validator");
            Console.WriteLine();
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");
            Console.WriteLine($"Unique Email Count: {emails.Count}");
            Console.WriteLine("The count is 2 because the HashSet uses a case-insensitive comparer.");
            HashSet<int> setA =
                new HashSet<int>
                {
                    1,
                    2,
                    3,
                    4,
                    5
                };
            HashSet<int> setB =
                new HashSet<int>
                {
                    4,
                    5,
                    6,
                    7,
                    8
                };

            HashSet<int> union = new HashSet<int>(setA);
            union.UnionWith(setB);
            Console.WriteLine($"Union: {string.Join(", ", union)}");
            HashSet<int> intersection = new HashSet<int>(setA);
            intersection.IntersectWith(setB);
            Console.WriteLine($"Intersection: {string.Join(", ", intersection)}");
            HashSet<int> difference = new HashSet<int>(setA);
            difference.ExceptWith(setB);
            Console.WriteLine($"Except: {string.Join(", ", difference)}");
            HashSet<int> subset =
                new HashSet<int>
                {
                    1,
                    2
                };
            bool isSubset = subset.IsSubsetOf(setA);
            Console.WriteLine($"{{1, 2}} Is Subset Of Set A: {isSubset}");
        }

        static void Exercise5PrintQueueSimulator()
        {
            Console.WriteLine("Exercise 5: Print Queue Simulator");
            Console.WriteLine();
            Queue<string> printQueue = new Queue<string>();
            printQueue.Enqueue("Report.pdf");
            printQueue.Enqueue("Invoice.pdf");
            printQueue.Enqueue("Letter.docx");
            printQueue.Enqueue("Resume.pdf");
            printQueue.Enqueue("Photo.jpg");
            Console.WriteLine($"Queue: {string.Join(", ", printQueue)}");
            Console.WriteLine($"Count: {printQueue.Count}");
            Console.WriteLine($"Next Document: {printQueue.Peek()}");
            Console.WriteLine();
            Console.WriteLine("Processing Queue:");
            while (printQueue.Count > 0)
            {
                string document = printQueue.Dequeue();
                Console.WriteLine($"Printing: {document}");
            }
            bool dequeued = printQueue.TryDequeue(out string? documentName);
            Console.WriteLine();
            Console.WriteLine($"TryDequeue On Empty Queue: {dequeued}");
            Console.WriteLine("TryDequeue returns false instead of throwing an exception.");
        }

        static void Exercise6BrowserHistory()
        {
            Console.WriteLine("Exercise 6: Browser History");
            Console.WriteLine();
            Stack<string> browserHistory = new Stack<string>();
            browserHistory.Push("google.com");
            browserHistory.Push("github.com");
            browserHistory.Push("stackoverflow.com");
            browserHistory.Push("youtube.com");
            browserHistory.Push("claude.ai");
            Console.WriteLine($"Current Page: {browserHistory.Peek()}");
            Console.WriteLine();
            Console.WriteLine("Going Back 3 Times:");
            for (int i = 0; i < 3; i++)
            {
                string page = browserHistory.Pop();
                Console.WriteLine($"Leaving: {page}");
            }
            Console.WriteLine();
            Console.WriteLine($"Current Page After Going Back: {browserHistory.Peek()}");
            while (browserHistory.Count > 0)
            {
                browserHistory.Pop();
            }

            bool popped = browserHistory.TryPop(out string? poppedPage);
            Console.WriteLine();
            Console.WriteLine($"TryPop On Empty Stack: {popped}");
            Console.WriteLine("TryPop returns false instead of throwing an exception.");
        }

        static void PrintSeparator()
        {
            Console.WriteLine();
            Console.WriteLine("==================================================");
            Console.WriteLine();
        }
    }
}