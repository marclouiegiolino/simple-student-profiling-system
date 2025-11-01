using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.AccessControl;

namespace Finals
{
    class Program
    {
        static string studentFolder = "Students";
        static string subjectFile = "subjects.txt";
        static string deansFile = "Deans List";
        static string deansFolder = "Deans Lister";

        static List<Student> students = new List<Student>();
        static List<Subject> subjects = new List<Subject>();

        public class Student
        {
            public int id;
            public string name;
            public int age;
            public string course;
            public List<SubjectGrade> subjectGrades = new List<SubjectGrade>();
            public ContactInfo contact;
            public Performance performance;
        }

        public class Subject
        {
            public int id;
            public string subjectName;
            public string teacher;
        }

        public class SubjectGrade
        {
            public string subjectName;
            public double grade;
            public string teacher;
            public string performanceLevel;
        }

        public class ContactInfo
        {
            public string phoneNumber;
            public string email;
            public string emergencyName;
            public string relation;
            public string emergencyContact;
        }

        public class Performance
        {
            public double averageGrade;
            public string PerformanceLevel;
        }

        static void InitializeFiles()
        {
            if (!Directory.Exists(studentFolder))
                Directory.CreateDirectory(studentFolder);

            if (!File.Exists(subjectFile))
            {
                using (StreamWriter writer = new StreamWriter(subjectFile))
                {
                    writer.WriteLine("---------------------------------------------------------------");
                    writer.WriteLine(String.Format("| {0,-10} | {1,-25} | {2,-20} |", "ID", "Subject Name", "Teacher"));
                    writer.WriteLine("---------------------------------------------------------------");
                }
            }
        }

        static string GetPerformanceLevel(double grade)
        {
            if (grade >= 90)
                return "Excellent";
            else if (grade >= 80)
                return "Very Good";
            else if (grade >= 75)
                return "Fair";
            else
                return "Failed";
        }

        static void TopAverage()
        {
            Directory.CreateDirectory(deansFolder);

            var studentfiles = Directory.GetFiles(studentFolder, "*.txt");
            List<(string Name, double Average, string Filepath)> allStudents = new List<(string, double, string)>();

            foreach (var file in studentfiles)
            {
                string name = Path.GetFileNameWithoutExtension(file);
                string[] lines = File.ReadAllLines(file);
                double average = 0;

                foreach (string line in lines)
                {
                    if (line.TrimStart().StartsWith("Average Grade"))
                    {
                        string[] parts = line.Split(':');
                        if (parts.Length > 1 && double.TryParse(parts[1].Trim(), out double value))
                        {
                            average = value;
                            break;
                        }
                    }
                }

                if (average > 0)

                    allStudents.Add((name, average, file));

            }
            if (allStudents.Count == 0)
                return;

            var top5 = allStudents.OrderByDescending(s => s.Average).Take(5).ToList();

            foreach (var file in Directory.GetFiles(deansFolder, "*.txt"))
            {
                File.Delete(file);

            }

            foreach (var s in top5)
            {
                string newPath = Path.Combine(deansFolder, $"{s.Name}.txt");
                File.Copy(s.Filepath, newPath, true);
            }

            string summaryFile = Path.Combine(deansFolder, "Top5_DeansLiter.txt");
            using (StreamWriter writer = new StreamWriter(summaryFile))
            {
                writer.WriteLine("\n==Top 5 Deans Lister===");
                writer.WriteLine(new string('-', 50));

                int rank = 1;
                foreach (var s in top5)
                {
                    writer.WriteLine($"{rank}. {s.Name} Average: {s.Average:F2}");
                    rank++;
                }
            }

            Console.WriteLine(new string('=', 50));
            Console.WriteLine("===Deans List LeaderBoard===");
            Console.WriteLine(new string('=', 50));
            int rankDisplay = 1;

            foreach (var s in top5)
            {
                Console.WriteLine($"{rankDisplay}. {s.Name,-20}  Average: {s.Average:F2}");
                rankDisplay++;
            }
            Console.WriteLine(new string('=', 50));
        }

        static void AddStudent()
        {
            Student s = new Student();
            s.contact = new ContactInfo();
            s.performance = new Performance();

            Console.Write("Enter Student ID: ");
            s.id = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Name: ");
            s.name = Console.ReadLine();
            Console.Write("Enter Age: ");
            s.age = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Course: ");
            s.course = Console.ReadLine();

            Console.WriteLine("\nEnter subjects for this student (type 'done' when finished):");
            while (true)
            {
                Console.Write("Enter Subject Name (or 'done'): ");
                string subjectName = Console.ReadLine();
                if (subjectName.ToLower() == "done") break;

                if (!SubjectExists(subjectName))
                {
                    Console.Write("Enter Teacher for this subject: ");
                    string teacher = Console.ReadLine();
                    AddNewSubjectAutomatically(subjectName, teacher);
                    Console.WriteLine($"Subject '{subjectName}' added to subjects file.\n");
                }

                Console.Write("Enter Grade: ");
                double grade = Convert.ToDouble(Console.ReadLine());
                string performanceLevel = GetPerformanceLevel(grade);

                string teacherName = FindTeacherForSubject(subjectName);

                s.subjectGrades.Add(new SubjectGrade
                {
                    subjectName = subjectName,
                    grade = grade,
                    performanceLevel = performanceLevel,
                    teacher = teacherName
                });
            }

            if (s.subjectGrades.Count > 0)
            {
                s.performance.averageGrade = s.subjectGrades.Average(g => g.grade);
                s.performance.PerformanceLevel = GetPerformanceLevel(s.performance.averageGrade);
            }

            Console.WriteLine($"\nOverall Academic Performance: {s.performance.PerformanceLevel}");

            Console.WriteLine("\n--- Contact Information ---");
            Console.Write("Enter Phone Number: ");
            s.contact.phoneNumber = Console.ReadLine();
            Console.Write("Enter Email Address: ");
            s.contact.email = Console.ReadLine();

            Console.WriteLine("\n--- Emergency Contact ---");
            Console.Write("Enter Contact Person Name: ");
            s.contact.emergencyName = Console.ReadLine();
            Console.Write("Enter Relation: ");
            s.contact.relation = Console.ReadLine();
            Console.Write("Enter Contact Number: ");
            s.contact.emergencyContact = Console.ReadLine();

            students.Add(s);

            string fileName = Path.Combine(studentFolder, $"{s.name}.txt");
            SaveStudentToFile(s, fileName);

            Console.WriteLine($"\nStudent record saved as: {fileName}");
        }

        static void SaveStudentToFile(Student s, string fileName)
        {
            using (StreamWriter writer = new StreamWriter(fileName))
            {
              
                writer.WriteLine(String.Format("| {0,-25} | {1,-20} | {2,-5} | {3,-25} |", "ID", "Name", "Age", "Course"));
                writer.WriteLine(new string('=', 87));
                writer.WriteLine(String.Format("| {0,-25} | {1,-20} | {2,-5} | {3,-25} |", s.id, s.name, s.age, s.course));

                writer.WriteLine("\n\nSUBJECT GRADES");
                writer.WriteLine(new string('-', 87));
                writer.WriteLine(String.Format("| {0,-20} | {1,-10} | {2,-20} | {3,-25} |", "Subject", "Grade", "Teacher", "Performance Level"));
                writer.WriteLine(new string('-', 87));
                foreach (var subj in s.subjectGrades)
                {
                    writer.WriteLine(String.Format("| {0,-20} | {1,-10:F2} | {2,-20} | {3,-25} |",
                        subj.subjectName, subj.grade, subj.teacher, subj.performanceLevel));
                }
                writer.WriteLine(new string('-', 87));

                writer.WriteLine("\n\nOVERALL ACADEMIC PERFORMANCE");
                writer.WriteLine(new string('-', 87));
                writer.WriteLine($"Average Grade      : {s.performance.averageGrade:F2}");
                writer.WriteLine($"Performance Level  : {s.performance.PerformanceLevel}");
                writer.WriteLine(new string('-', 87));

                writer.WriteLine("\n\nCONTACT INFORMATION");
                writer.WriteLine(new string('-', 87));
                writer.WriteLine($"Phone Number      : {s.contact.phoneNumber}");
                writer.WriteLine($"Email Address     : {s.contact.email}");
                writer.WriteLine(new string('-', 87));

                writer.WriteLine("\n\nEMERGENCY CONTACT");
                writer.WriteLine(new string('-' , 87));
                writer.WriteLine($"Contact Person    : {s.contact.emergencyName}");
                writer.WriteLine($"Relation          : {s.contact.relation}");
                writer.WriteLine($"Contact Number    : {s.contact.emergencyContact}");
                writer.WriteLine(new string('-', 87));
            }
        }

        static bool SubjectExists(string subjectName)
        {
            if (!File.Exists(subjectFile))
                return false;

            string[] lines = File.ReadAllLines(subjectFile);
            foreach (string line in lines)
            {
                if (line.Contains("Subject Name") || line.StartsWith("-") || string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');
                if (parts.Length >= 3)
                {
                    string existingName = parts[2].Trim();
                    if (existingName.Equals(subjectName, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            return false;
        }

        static string FindTeacherForSubject(string subjectName)
        {
            if (!File.Exists(subjectFile))
                return "N/A";

            string[] lines = File.ReadAllLines(subjectFile);
            foreach (string line in lines)
            {
                if (line.Contains("Subject Name") || line.StartsWith("-") || string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');
                if (parts.Length >= 4)
                {
                    string name = parts[2].Trim();
                    string teacher = parts[3].Trim();
                    if (name.Equals(subjectName, StringComparison.OrdinalIgnoreCase))
                        return teacher;
                }
            }
            return "N/A";
        }

        static void AddNewSubjectAutomatically(string subjectName, string teacher)
        {
            int newId = GenerateNextSubjectID();
            using (StreamWriter writer = new StreamWriter(subjectFile, true))
            {
                writer.WriteLine(String.Format("| {0,-10} | {1,-25} | {2,-20} |", newId, subjectName, teacher));
            }
        }

        static int GenerateNextSubjectID()
        {
            if (!File.Exists(subjectFile))
                return 1;

            string[] lines = File.ReadAllLines(subjectFile);
            int lastId = 0;
            foreach (string line in lines)
            {
                if (line.Contains("ID") || line.StartsWith("-") || string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');
                if (parts.Length >= 2 && int.TryParse(parts[1].Trim(), out int id))
                    lastId = Math.Max(lastId, id);
            }
            return lastId + 1;
        }

        static void ViewStudentByID()
        {
            Console.Write("\nEnter Student ID to view: ");
            string searchId = Console.ReadLine();

            var files = Directory.GetFiles(studentFolder, "*.txt");
            var foundFile = files.FirstOrDefault(f => File.ReadAllText(f).Contains($"| {searchId} "));

            if (foundFile != null)
            {
                Console.WriteLine($"\n== Viewing Student Record (ID: {searchId}) ==");
                Console.WriteLine(File.ReadAllText(foundFile));
            }
            else
            {
                Console.WriteLine(" Student record not found.");
            }
        }

        static void ViewSubjectByID()
        {
            if (!File.Exists(subjectFile))
            {
                Console.WriteLine(" No subject file found.");
                return;
            }

            Console.Write("\nEnter Subject ID to view: ");
            string searchId = Console.ReadLine();

            string[] lines = File.ReadAllLines(subjectFile);
            bool found = false;

            Console.WriteLine(new string('-', 63));
            Console.WriteLine("== Subject Record ==");
            foreach (string line in lines)
            {
                if (line.Contains("ID") || line.StartsWith("-")) continue;

                string[] parts = line.Split('|');
                if (parts.Length >= 3)
                {
                    string id = parts[1].Trim();
                    if (id == searchId)
                    {
                        Console.WriteLine(lines[0]);
                        Console.WriteLine(lines[1]);
                        Console.WriteLine(line);
                        found = true;
                        break;
                    }
                }
            }
            Console.WriteLine(new string('-', 63));

            if (!found)
                Console.WriteLine("Subject ID not found.");
        }

        static void UpdateStudent()
        {
            Console.WriteLine("\n== Update Student Record ==");
            Console.Write("Enter Student ID to update: ");
            string searchId = Console.ReadLine();

            var files = Directory.GetFiles(studentFolder, "*.txt");
            var foundFile = files.FirstOrDefault(f => File.ReadAllText(f).Contains($"| {searchId} "));

            if (foundFile == null)
        {
                Console.WriteLine("Student record not found.");
                return;
        }

   
            Student s = students.FirstOrDefault(st => st.id.ToString() == searchId);
                if (s == null)
        {
        s = new Student { subjectGrades = new List<SubjectGrade>(), performance = new Performance() };
        string[] lines = File.ReadAllLines(foundFile);

        foreach (string line in lines)
        {
            if (line.Contains("|") && line.Contains(searchId))
            {
                string[] parts = line.Split('|');
                if (parts.Length >= 5)
                {
                    s.id = int.Parse(parts[1].Trim());
                    s.name = parts[2].Trim();
                    s.age = int.Parse(parts[3].Trim());
                    s.course = parts[4].Trim();
                }
            }
        }

    
        bool inSubjects = false;
        foreach (string line in lines)
        {
            if (line.Contains("SUBJECT GRADES"))
            {
                inSubjects = true;
                continue;
            }
            if (inSubjects)
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("-") || line.Contains("OVERALL"))
                    continue;

                if (line.Contains("|"))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 5)
                    {
                        s.subjectGrades.Add(new SubjectGrade
                        {
                            subjectName = parts[1].Trim(),
                            grade = double.TryParse(parts[2].Trim(), out double g) ? g : 0,
                            teacher = parts[3].Trim(),
                            performanceLevel = parts[4].Trim()
                        });
                    }
                }
            }
        }
    }

    Console.WriteLine($"\nUpdating record for: {s.name}");
    Console.WriteLine(new string('=', 87));
    Console.WriteLine(String.Format("| {0,-20} | {1,-10} | {2,-20} | {3,-25} |", 
        "Subject", "Grade", "Teacher", "Performance Level"));
    Console.WriteLine(new string('-', 87));
    foreach (var subj in s.subjectGrades)
    {
        Console.WriteLine(String.Format("| {0,-20} | {1,-10:F2} | {2,-20} | {3,-25} |",
            subj.subjectName, subj.grade, subj.teacher, subj.performanceLevel));
    }
    Console.WriteLine(new string('-', 87));

    Console.WriteLine("\n1. Add a new subject");
    Console.WriteLine("2. Update an existing subject grade");
    Console.Write("Choose option: ");
    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Invalid input.");
        return;
    }

    if (choice == 1)
    {
        Console.Write("\nEnter new subject name: ");
        string subjectName = Console.ReadLine();

        if (s.subjectGrades.Any(sub => sub.subjectName.Equals(subjectName, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("This subject already exists. Please choose to update instead.");
            return;
        }

        if (!SubjectExists(subjectName))
        {
            Console.Write("Enter Teacher for this subject: ");
            string teacher = Console.ReadLine();
            AddNewSubjectAutomatically(subjectName, teacher);
            Console.WriteLine($"Subject '{subjectName}' added to subjects file.\n");
        }

        Console.Write("Enter Grade: ");
        double grade = Convert.ToDouble(Console.ReadLine());
        string performanceLevel = GetPerformanceLevel(grade);
        string teacherName = FindTeacherForSubject(subjectName);

        s.subjectGrades.Add(new SubjectGrade
        {
            subjectName = subjectName,
            grade = grade,
            teacher = teacherName,
            performanceLevel = performanceLevel
        });

        Console.WriteLine($"Added new subject '{subjectName}' successfully!");
    }
    else if (choice == 2)
    {
        Console.Write("\nEnter subject name to update: ");
        string subjectToUpdate = Console.ReadLine();

        var subject = s.subjectGrades.FirstOrDefault(sub =>
            sub.subjectName.Equals(subjectToUpdate, StringComparison.OrdinalIgnoreCase));

        if (subject != null)
        {
            Console.WriteLine($"Current grade: {subject.grade:F2}");
            Console.Write("Enter new grade: ");
            double newGrade = Convert.ToDouble(Console.ReadLine());
            subject.grade = newGrade;
            subject.performanceLevel = GetPerformanceLevel(newGrade);
            Console.WriteLine("Subject grade updated successfully!");
        }
        else
        {
            Console.WriteLine("Subject not found in this student's record.");
            return;
        }
    }
    else
    {
        Console.WriteLine("Invalid choice.");
        return;
    }

    if (s.subjectGrades.Count > 0)
    {
        s.performance.averageGrade = s.subjectGrades.Average(g => g.grade);
        s.performance.PerformanceLevel = GetPerformanceLevel(s.performance.averageGrade);
    }

    SaveStudentToFile(s, foundFile);

    Console.WriteLine("\nUpdated Subject List:");
    Console.WriteLine(new string('-', 87));
    foreach (var subj in s.subjectGrades)
    {
        Console.WriteLine(String.Format("| {0,-20} | {1,-10:F2} | {2,-20} | {3,-25} |",
            subj.subjectName, subj.grade, subj.teacher, subj.performanceLevel));
    }
    Console.WriteLine(new string('-', 87));
    Console.WriteLine($"New Average Grade: {s.performance.averageGrade:F2}");
    Console.WriteLine($"Overall Performance: {s.performance.PerformanceLevel}");
    Console.WriteLine("Student record updated successfully!");
}

        static void Main(string[] args)
        {
            InitializeFiles();
            int choice;

            do{
             
            Console.WriteLine("\n== Main Menu ==");
            Console.WriteLine("1. Add Student (multiple subjects supported)");
            Console.WriteLine("2. View Student by ID");
            Console.WriteLine("3. View Subject by ID");
            Console.WriteLine("4. Update Student");
            Console.WriteLine("5. View Deans List");
            Console.WriteLine("6. Exit");
            Console.Write("Enter your choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddStudent();
                        break;

                    case 2:
                        ViewStudentByID();
                        break;

                    case 3:
                        ViewSubjectByID();
                        break;

                    case 4:
                        UpdateStudent();
                        break;

                    case 5:
                        TopAverage();
                        break;

                    case 6:
                        Console.WriteLine("Exiting program........");
                        Console.WriteLine("Goodbye and have a great day!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        break;
                }

            } while (choice != 6);
        }
    }
}
