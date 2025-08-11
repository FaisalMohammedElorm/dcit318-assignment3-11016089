// Q4_StudentGrading.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Assignment3_Q4
{
    // Student class
    public class Student
    {
        public int Id { get; }
        public string FullName { get; }
        public int Score { get; }

        public Student(int id, string fullName, int score)
        {
            Id = id;
            FullName = fullName;
            Score = score;
        }

        public string GetGrade()
        {
            if (Score >= 80 && Score <= 100) return "A";
            if (Score >= 70 && Score <= 79) return "B";
            if (Score >= 60 && Score <= 69) return "C";
            if (Score >= 50 && Score <= 59) return "D";
            return "F";
        }
    }

    // Custom exceptions
    public class InvalidScoreFormatException : Exception
    {
        public InvalidScoreFormatException(string message) : base(message) { }
    }

    public class MissingFieldException : Exception
    {
        public MissingFieldException(string message) : base(message) { }
    }

    // Processor class
    public class StudentResultProcessor
    {
        // Reads students from file, validates fields and score parsing
        public List<Student> ReadStudentsFromFile(string inputFilePath)
        {
            var students = new List<Student>();

            using (var sr = new StreamReader(inputFilePath))
            {
                string? line;
                int lineNo = 0;
                while ((line = sr.ReadLine()) != null)
                {
                    lineNo++;
                    line = line.Trim();
                    if (string.IsNullOrEmpty(line)) continue;

                    var parts = line.Split(',');
                    if (parts.Length < 3)
                        throw new MissingFieldException($"Line {lineNo}: Missing fields (expected 3, found {parts.Length}).");

                    // parse ID
                    if (!int.TryParse(parts[0].Trim(), out int id))
                    {
                        throw new Exception($"Line {lineNo}: Invalid ID format ('{parts[0].Trim()}').");
                    }

                    string fullName = parts[1].Trim();

                    // parse Score; on failure, throw InvalidScoreFormatException
                    if (!int.TryParse(parts[2].Trim(), out int score))
                    {
                        throw new InvalidScoreFormatException($"Line {lineNo}: Score '{parts[2].Trim()}' is not a valid integer.");
                    }

                    students.Add(new Student(id, fullName, score));
                }
            }

            return students;
        }

        // Writes a readable report to output file
        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using (var sw = new StreamWriter(outputFilePath, false, Encoding.UTF8))
            {
                foreach (var s in students)
                {
                    string line = $"{s.FullName} (ID: {s.Id}): Score = {s.Score}, Grade = {s.GetGrade()}";
                    sw.WriteLine(line);
                }
            }
        }
    }

    // Example Main
    public class Program
    {
        public static void Main()
        {
            // change these paths as needed
            string inputPath = @"C:\Users\Hp\Desktop\318 - 3\students_input.txt";

            string outputPath = "students_report.txt";

            var processor = new StudentResultProcessor();

            try
            {
                var students = processor.ReadStudentsFromFile(inputPath);
                processor.WriteReportToFile(students, outputPath);
                Console.WriteLine($"Report written to: {Path.GetFullPath(outputPath)}");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Input file not found: {ex.Message}");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Invalid score format: {ex.Message}");
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine($"Missing data: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }
    }
}
