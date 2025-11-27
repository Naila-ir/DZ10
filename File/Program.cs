using System.Globalization;

namespace Files
{
    internal record Student(string Name, string Group);
    internal record EventRecord(DateTime Date, string Name, string Group, string StudentName)
    {
        public string EventKey
        {
            get { return $"{Date:dd.MM.yyyy}:{Name}"; }
        }
    }
    internal record Person(string Name, string Hobby, string Reaction);
    internal class Program
    {
        private static void RunEventsTask()
        {
            var dataDir = Path.Combine(AppContext.BaseDirectory, "data");
            Directory.CreateDirectory(dataDir);
            var studentsFile = Path.Combine(dataDir, "students.txt");
            var logFile = Path.Combine(dataDir, "events_log.txt");
            EnsureStudents(studentsFile);
            var students = LoadStudents(studentsFile);
            var distinctGroups = new HashSet<string>();
            foreach (var s in students)
            {
                distinctGroups.Add(s.Group);
            }
            if (distinctGroups.Count < 2)
            {
                Console.WriteLine("Нужно минимум две группы в файле студентов.");
                return;
            }
            Console.Write("Название мероприятия: ");
            var eventName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(eventName))
            {
                eventName = "Мероприятие";
            }
            Console.Write("Дата (дд.мм.гггг), пусто - сегодня: ");
            var dateText = Console.ReadLine();
            DateTime date;
            if (!DateTime.TryParseExact(dateText, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out date))
            {
                date = DateTime.Today;
            }
            Console.Write("Сколько участников нужно от каждой группы: ");
            var perGroupText = Console.ReadLine();
            if (!int.TryParse(perGroupText, out var perGroup) || perGroup <= 0)
            {
                perGroup = 1;
            }
            Console.Write("Добровольцы (через запятую, пусто если нет): ");
            var volunteersText = Console.ReadLine() ?? string.Empty;
            var volunteerNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(volunteersText))
            {
                var parts = volunteersText.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in parts)
                {
                    var name = part.Trim();
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        volunteerNames.Add(name);
                    }
                }
            }
            var log = LoadEvents(logFile);
            var chosen = ChooseParticipants(students, perGroup, volunteerNames, log);
            SaveEvent(logFile, dataDir, date, eventName, chosen, perGroup);
            Console.WriteLine("Выбранные участники:");
            foreach (var student in chosen)
            {
                Console.WriteLine($"{student.Name} ({student.Group})");
            }
        }

        private static void RunHobbyTask()
        {
            var people = new List<Person>
            {
                new("Энже", "концерт", "Пошли, я жду концерт весь год!"),
                new("Наиля", "сериал", "Наконец-то новая серия, бегу смотреть!"),
                new("Тимур", "хакатон", "Готов к кодингу всю ночь."),
                new("Арина", "обед", "Пойдем за пиццей)")
            };
            Console.WriteLine("Варианты событий: концерт, сериал, хакатон, обед");
            Console.Write("Введите событие: ");
            var evt = Console.ReadLine() ?? string.Empty;
            var found = new List<Person>();
            foreach (var person in people)
            {
                if (person.Hobby.Equals(evt, StringComparison.OrdinalIgnoreCase))
                {
                    found.Add(person);
                }
            }
            if (found.Count == 0)
            {
                Console.WriteLine("Никто не ждал такого события.");
            }
            else
            {
                foreach (var person in found)
                {
                    Console.WriteLine($"{person.Name}: {person.Reaction}");
                }
            }
        }

        private static void EnsureStudents(string path)
        {
            var sample = new[]
            {
                "Тимур;Группа 521",
                "Мадина;Группа 521",
                "Артур;Группа 521",
                "Лейсан;Группа 521",
                "Вероника;Группа 521",
                "Лиза;Группа 522",
                "Ваня;Группа 522",
                "Арсений;Группа 522",
                "Маша;Группа 522",
                "Наиля;Группа 522"
            };
            File.WriteAllLines(path, sample);
        }

        private static List<Student> LoadStudents(string path)
        {
            var list = new List<Student>();
            foreach (var line in File.ReadAllLines(path))
            {
                var parts = line.Split(';', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) continue;
                list.Add(new Student(parts[0].Trim(), parts[1].Trim()));
            }
            return list;
        }

        private static List<EventRecord> LoadEvents(string logFile)
        {
            var list = new List<EventRecord>();
            if (!File.Exists(logFile)) return list;
            foreach (var line in File.ReadAllLines(logFile))
            {
                var parts = line.Split(';');
                if (parts.Length < 4) continue;
                if (!DateTime.TryParseExact(parts[0], "dd.MM.yyyy", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out var date))
                    continue;
                list.Add(new EventRecord(date, parts[1], parts[2], parts[3]));
            }
            return list;
        }

        private static List<Student> ChooseParticipants(List<Student> students, int perGroup,
            HashSet<string> volunteerNames, List<EventRecord> log)
        {
            var chosen = new List<Student>();
            var recentKeys = new List<string>();
            var seenKeys = new HashSet<string>();
            foreach (var record in log)
            {
                if (seenKeys.Add(record.EventKey))
                {
                    recentKeys.Add(record.EventKey);
                }
            }
            while (recentKeys.Count > 3)
            {
                recentKeys.RemoveAt(0);
            }
            var recentKeySet = new HashSet<string>(recentKeys);
            var recentParticipants = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var record in log)
            {
                if (recentKeySet.Contains(record.EventKey))
                {
                    recentParticipants.Add(record.StudentName);
                }
            }
            var random = new Random();
            var groups = new Dictionary<string, List<Student>>();
            foreach (var s in students)
            {
                if (!groups.TryGetValue(s.Group, out var list))
                {
                    list = new List<Student>();
                    groups[s.Group] = list;
                }
                list.Add(s);
            }
            foreach (var group in groups.Values)
            {
                var groupStudents = new List<Student>(group);
                var volunteers = new List<Student>();
                foreach (var student in groupStudents)
                {
                    if (volunteerNames.Contains(student.Name) && !AlreadyChosen(chosen, student.Name))
                    {
                        volunteers.Add(student);
                        if (volunteers.Count >= perGroup) break;
                    }
                }
                chosen.AddRange(volunteers);
                var remaining = perGroup - volunteers.Count;
                var candidates = new List<Student>();
                foreach (var student in groupStudents)
                {
                    if (!AlreadyChosen(chosen, student.Name))
                    {
                        candidates.Add(student);
                    }
                }
                for (var i = 0; i < remaining && candidates.Count > 0; i++)
                {
                    var picked = PickWeighted(candidates, recentParticipants, random);
                    if (picked == null) break;
                    chosen.Add(picked);
                    for (var j = candidates.Count - 1; j >= 0; j--)
                    {
                        if (candidates[j].Name.Equals(picked.Name, StringComparison.OrdinalIgnoreCase))
                        {
                            candidates.RemoveAt(j);
                        }
                    }
                }
            }
            return chosen;
        }

        private static bool AlreadyChosen(List<Student> chosen, string name)
        {
            foreach (var student in chosen)
            {
                if (student.Name == name)
                {
                    return true;
                }
            }
            return false;
        }

        private static Student? PickWeighted(List<Student> candidates, HashSet<string> recentParticipants, Random random)
        {
            var weighted = new List<(Student student, int weight)>();
            foreach (var c in candidates)
            {
                var weight = recentParticipants.Contains(c.Name) ? 1 : 2;
                weighted.Add((c, weight));
            }
            var total = 0;
            foreach (var item in weighted)
            {
                total += item.weight;
            }
            if (total == 0)
            {
                return null;
            }

            var roll = random.Next(total);
            foreach (var item in weighted)
            {
                roll -= item.weight;
                if (roll < 0) return item.student;
            }
            return weighted[0].student;
        }

        private static void SaveEvent(string logFile, string dataDir, DateTime date, string eventName,
            List<Student> participants, int perGroup)
        {
            var lines = new List<string>();
            foreach (var p in participants)
            {
                lines.Add($"{date:dd.MM.yyyy};{eventName};{p.Group};{p.Name}");
            }
            File.AppendAllLines(logFile, lines);
            var safeName = string.Join("_", eventName.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
            if (string.IsNullOrWhiteSpace(safeName))
            {
                safeName = "event";
            }
            var eventFile = Path.Combine(dataDir, $"event_{date:yyyyMMdd}_{safeName}.txt");
            var allLines = new List<string>
            {
                $"{date:dd.MM.yyyy}; {eventName}; по {perGroup} участника на группу"
            };
            foreach (var p in participants)
            {
                allLines.Add($"{p.Group}: {p.Name}");
            }
            File.WriteAllLines(eventFile, allLines);
        }

        private static void Main()
        {
            //№1
            Console.WriteLine("Задача 1.");
            Console.WriteLine("Нужно ввести название, дату и требуемое число людей на группу.");
            RunEventsTask();

            //№2
            Console.WriteLine("\nЗадача 2.");
            RunHobbyTask();
        }
    }
}
