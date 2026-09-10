using System;

namespace NamesInheritanceClassAct
{
    public class Person
    {
        public string Name { get; set; }

        // Parameterized constructor
        public Person(string name)
        {
            Name = name;
        }

        // Destructor
        ~Person()
        {
            Name = null;
        }

        // Override ToString method
        public override string ToString()
        {
            return $"Person Name: {Name}";
        }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            int no_ppl = 3;
            Person[] persons = new Person[no_ppl];

            for (int i = 0; i < no_ppl; i++)
            {
                Console.Write($"Enter name for person {i + 1}: ");
                string name = Console.ReadLine();
                persons[i] = new Person(name);
            }

            foreach (var person in persons)
            {
                Console.WriteLine(person.ToString());
            }
        }
    }
}
