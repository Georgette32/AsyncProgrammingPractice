using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsyncProgrammingPractice
{
    class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public int id { get; set; }
    }
    internal class Program
    {
        public static async Task<Student> GetStudentAsync()
        {
            await Task.Delay(3000);

            return new Student
            {
                Name = "John Doe",
                Age = 20,
                id = 1
            };
        }
        public static void Swap<T>(ref T a, ref T b) {
            T temp = a;
            a = b;
            b = temp;
                
                }
        public static int Divide(int a, int b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Denominator cannot be zero.");

            }

            return a / b;

        }
        static async Task Main(string[] args)

        {
            

            List<Student> students = new List<Student>
            {
                new Student { Name = "Alice", Age = 20,id=22 },
                new Student { Name = "Bob", Age = 22,id=33 },
                new Student { Name = "Charlie", Age = 21,id=44 },
                new Student { Name = "David", Age = 23,id=55 },
                new Student { Name = "Eve", Age = 20,id=66 }
            };
            Student student = students.FirstOrDefault(s => s.Age > 20);
            if (student != null)
            {
                Console.WriteLine($"First student with age greater than 20: {student.Name}, Age: {student.Age}, ID: {student.id}");
            }
            else
            {
                Console.WriteLine("No student found with age greater than 20.");
            }
            

            Student student1 = await GetStudentAsync();
            Console.WriteLine($"Student Name: {student1.Name}, Age: {student1.Age}, ID: {student1.id}");
            try
            {
                int result = Divide(10, 2);
                Console.WriteLine($"Result of division: {result}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            int a = 10;
            int b = 20;
            Swap(ref a, ref b);
            Console.WriteLine(a); // Output: 20
            Console.WriteLine(b);

            string str1 = "Alice";
            string str2 = "Bob";
            Swap(ref str1, ref str2);
            Console.WriteLine(str1); // Output: Bob
            Console.WriteLine(str2); // Output: Alice

            
        }
    }
}
    

