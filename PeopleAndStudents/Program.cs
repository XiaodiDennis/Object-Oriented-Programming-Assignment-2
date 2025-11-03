using System;

namespace PeopleAndStudents
{
    // Exercise 1: People and Students
    public class Person
    {
        public string Name { get; set; }
        protected int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void Introduce()
        {
            Console.WriteLine($"[Person.Introduce] Name: {Name}, Age: {Age}");
        }
    }

    public class Student : Person
    {
        public string Grade { get; set; }

        public Student(string name, int age, string grade) : base(name, age)
        {
            Grade = grade;
        }

        public void Study()
        {
            // Accessing protected Age from the base class inside derived class
            Console.WriteLine($"[Student.Study] {Name} is studying. Age: {GetAgeForDemo()}, Grade: {Grade}");
        }

        // Helper to show that we can use Age here
        private int GetAgeForDemo() => Age;

        public new void Introduce()
        {
            // Not required, but we can reuse base method to show inheritance
            base.Introduce();
        }
    }

    public static class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== Exercise 1: People and Students ===");
            var person = new Person("Alice", 30);
            person.Introduce();

            var student = new Student("Bob", 20, "A");
            student.Introduce();
            student.Study();

            Console.WriteLine("=== End of Exercise 1 ===");
        }
    }
}
