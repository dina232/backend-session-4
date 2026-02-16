using System.Text;

namespace Stundent_Grades_Tracker
{
    internal class Program
    {
        enum gradeLevel
        {
            Freshman, Sophomore, Junior, Senior
        }
        static gradeLevel GetLevel(double avarage)
        {
            if (avarage >= 0 & avarage < 20)
                return gradeLevel.Freshman;
            else if (avarage >= 20 & avarage < 40)
                return gradeLevel.Sophomore;
            else if(avarage >= 40 & avarage < 60)
                return gradeLevel.Junior;
            else 
                return gradeLevel.Senior;
        }

        static void Report(Dictionary<string, double[]> d)
        {
            Console.WriteLine("\n The Report");
            foreach(var student in d)
            {
                var studentReport = new StringBuilder("name: "+student.Key+" , Average: " + student.Value[1]+" Level: "+GetLevel(student.Value[1]));
                Console.WriteLine(studentReport);
            }
        }

        static void Main(string[] args)
        {
            Dictionary<string, double[]> students = new Dictionary<string, double[]>();
            // value is student's grades list index and his grades average
            List<List<double>> Grades = new List<List<double>>();

            Console.WriteLine("Hello, in student grades tracker system!");
            for (int i = 1; i < 4; i++)
            {
                Console.WriteLine();
                Console.Write("Enter student "+i+" name: ");
                string name = Console.ReadLine();
                List<double> studentGrades = new List<double>();
                double average = 0;
                for (int j = 1; j < 6; j++)
                {
                    
                    Console.Write("Enter student's course " + j + " grade: ");
                    double grade = double.Parse(Console.ReadLine());
                    studentGrades.Add(grade);
                    average += grade;
                }
                average /= 5;
                Grades.Add(studentGrades);
                students[name] = [i-1,average];
                
            }
            Report(students);
        }
    }
}
