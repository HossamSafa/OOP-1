namespace OOP_Assignment_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Console.WriteLine("Days of the Week:");

            //foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
            //{
            //    Console.WriteLine(day);
            //} 
            #endregion

            #region Q2
            //Person[] people = new Person[3];

            //people[0] = new Person("Hossam", 24);
            //people[1] = new Person("Ahmed", 23);
            //people[2] = new Person("Omar", 25);

            //Console.WriteLine("List of Persons:");

            //foreach (Person person in people)
            //{
            //    Console.WriteLine($"Name: {person.Name} Age: {person.Age}");
            //}

            #endregion

            #region Q3
            //Console.WriteLine("Enter a season (Spring, Summer, Autumn, Winter):");
            //string? input = Console.ReadLine();

            //try
            //{
            //    Season chosenSeason = (Season)Enum.Parse(typeof(Season), input, true);

            //    switch (chosenSeason)
            //    {
            //        case Season.Spring:
            //            Console.WriteLine("Spring: March to May");
            //            break;
            //        case Season.Summer:
            //            Console.WriteLine("Summer: June to August");
            //            break;
            //        case Season.Autumn:
            //            Console.WriteLine("Autumn: September to November");
            //            break;
            //        case Season.Winter:
            //            Console.WriteLine("Winter: December to February");
            //            break;
            //    }
            //}
            //catch
            //{
            //    Console.WriteLine("Invalid season entered. Please enter one of: Spring, Summer, Autumn, Winter.");
            //} 
            #endregion

            #region Q5
            //Console.WriteLine("Enter a color (Red, Green, Blue):");
            //string? input = Console.ReadLine();

            //if (Enum.TryParse(input, true, out Colors chosenColor))
            //{
            //    Console.WriteLine($"{chosenColor} is a Primary Color.");
            //}
            //else
            //{
            //    Console.WriteLine($"{input} is NOT a Primary Color.");
            //} 
            #endregion

            #region Q6
            //Console.WriteLine("Enter coordinates for Point 1:");
            //Console.Write("X1: ");
            //double x1 = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Y1: ");
            //double y1 = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Enter coordinates for Point 2:");
            //Console.Write("X2: ");
            //double x2 = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Y2: ");
            //double y2 = Convert.ToDouble(Console.ReadLine());

            //Point p1 = new Point(x1, y1);
            //Point p2 = new Point(x2, y2);

            //double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));

            //Console.WriteLine($"\nDistance between the two points = {distance:F2}");

            #endregion

            #region Q7
            //Person[] people = new Person[3];

            //for (int i = 0; i < people.Length; i++)
            //{
            //    Console.WriteLine($"Enter details for Person {i + 1}:");

            //    Console.Write("Name: ");
            //    string? name = Console.ReadLine();

            //    Console.Write("Age: ");
            //    int age = Convert.ToInt32(Console.ReadLine());

            //    people[i] = new Person(name, age);
            //}

            //Person oldest = people[0];
            //for (int i = 1; i < people.Length; i++)
            //{
            //    if (people[i].Age > oldest.Age)
            //    {
            //        oldest = people[i];
            //    }
            //}

            //Console.WriteLine($"\nThe oldest person is {oldest.Name}, Age: {oldest.Age}"); 
            #endregion
        }
    }
}
