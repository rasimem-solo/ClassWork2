using ClassWork2;
//    First Part
#region Task1
//Dog dog = new Dog();
//dog.MakeSound();
#endregion

#region Task2
//Car car = new Car();
//car.Start();
//car.Stop();
#endregion

#region Task3
//Student.SchoolName = "Школа №1";

//Student student1 = new Student { Name = "Ali" };
//Student student2 = new Student { Name = "Leyla" };

//Console.WriteLine($"{student1.Name}: {Student.SchoolName}");
//Console.WriteLine($"{student2.Name}: {Student.SchoolName}");

//Student.SchoolName = "Школа №2";

//Console.WriteLine($"{student1.Name}: {Student.SchoolName}");
//Console.WriteLine($"{student2.Name}: {Student.SchoolName}");
#endregion

#region Task4
//Circle circle = new Circle();
//circle.CalculateArea();
//Rectangle rectangle = new Rectangle();
//rectangle.CalculateArea();
#endregion

#region Task5
//User user1 = new User("Ali");
//User user2 = new User("Leyla");
//User user3 = new User("Murad");

//Console.WriteLine($"Всего пользователей: {User.TotalUsers}");
#endregion

//     Second Part

#region Task 1

//Console.Write("Enter day number (1-7): ");
//string dayInput = Console.ReadLine() ?? "";
//int dayNumber = dayInput.Length == 1 ? dayInput[0] - '0' : 0;

//if (dayNumber >= 1 && dayNumber <= 7)
//{
//    Console.WriteLine($"Day: {(DaysOfWeek)dayNumber}");
//}
//else
//{
//    Console.WriteLine("Invalid day number.");
//}

#endregion

#region Task 2

//Console.WriteLine();
//Console.WriteLine("1. Spring");
//Console.WriteLine("2. Summer");
//Console.WriteLine("3. Autumn");
//Console.WriteLine("4. Winter");
//Console.Write("Choose a season: ");
//string seasonInput = Console.ReadLine() ?? "";
//int seasonNumber = seasonInput.Length == 1 ? seasonInput[0] - '0' : 0;

//if (seasonNumber >= 1 && seasonNumber <= 4)
//{
//    Console.WriteLine($"Season: {(Season)seasonNumber}");
//}
//else
//{
//    Console.WriteLine("Invalid season.");
//}

#endregion

#region Task 3

//Console.WriteLine();
//Console.WriteLine("1. Red");
//Console.WriteLine("2. Yellow");
//Console.WriteLine("3. Green");
//Console.Write("Choose a light: ");
//string lightInput = Console.ReadLine() ?? "";
//int lightNumber = lightInput.Length == 1 ? lightInput[0] - '0' : 0;

//switch ((TrafficLight)lightNumber)
//{
//    case TrafficLight.Red:
//        Console.WriteLine("Stop!");
//        break;
//    case TrafficLight.Yellow:
//        Console.WriteLine("Get ready!");
//        break;
//    case TrafficLight.Green:
//        Console.WriteLine("Go!");
//        break;
//    default:
//        Console.WriteLine("Invalid light.");
//        break;
//}

#endregion

//     Third Part

#region Task1
//Console.Write("Enter day number (1-7): ");
//int dayNumber2 = Convert.ToInt32(Console.ReadLine());

//if (Enum.IsDefined(typeof(DaysOfWeek), dayNumber))
//{
//    Console.WriteLine($"Day: {(DaysOfWeek)dayNumber}");
//}
//else
//{
//    Console.WriteLine("Invalid day number!");
//}
#endregion

#region Task2
//Console.WriteLine("1. Spring\n2. Summer\n3. Autumn\n4. Winter");
//Console.Write("Choose a season: ");
//int seasonNumber2 = Convert.ToInt32(Console.ReadLine());

//if (Enum.IsDefined(typeof(Season), seasonNumber))
//{
//    Console.WriteLine($"Season: {(Season)seasonNumber}");
//}
//else
//{
//    Console.WriteLine("Invalid season!");
//}
#endregion

#region Task3
//Console.WriteLine("1. Red\n2. Yellow\n3. Green");
//Console.Write("Choose a color: ");
//TrafficLight light = (TrafficLight)Convert.ToInt32(Console.ReadLine());

//switch (light)
//{
//    case TrafficLight.Red:
//        Console.WriteLine("Stop!");
//        break;
//    case TrafficLight.Yellow:
//        Console.WriteLine("Get ready!");
//        break;
//    case TrafficLight.Green:
//        Console.WriteLine("Go!");
//        break;
//    default:
//        Console.WriteLine("Invalid color!");
//        break;
//}
#endregion

#region Task4
//OrderStatus status = OrderStatus.Shipped;
//Console.WriteLine($"Order status: {status}");
#endregion

#region Task5
//Console.WriteLine("1. Admin\n2. Moderator\n3. User");
//Console.Write("Choose a role: ");
//UserRole role = (UserRole)Convert.ToInt32(Console.ReadLine());

//switch (role)
//{
//    case UserRole.Admin:
//        Console.WriteLine("Welcome, Admin! You have full access.");
//        break;
//    case UserRole.Moderator:
//        Console.WriteLine("Welcome, Moderator! You can manage content.");
//        break;
//    case UserRole.User:
//        Console.WriteLine("Welcome, User! You can view content.");
//        break;
//    default:
//        Console.WriteLine("Invalid role!");
//        break;
//}
#endregion

#region Enums
//enum DaysOfWeek
//{
//    Monday = 1,
//    Tuesday,
//    Wednesday,
//    Thursday,
//    Friday,
//    Saturday,
//    Sunday
//}

//enum Season
//{
//    Spring = 1,
//    Summer,
//    Autumn,
//    Winter
//}

//enum TrafficLight
//{
//    Red = 1,
//    Yellow,
//    Green
//}

//enum OrderStatus
//{
//    Pending = 1,
//    Processing,
//    Shipped,
//    Delivered,
//    Cancelled
//}

//enum UserRole
//{
//    Admin = 1,
//    Moderator,
//    User
//}
#endregion

//    Forth Part

#region Task 1

try
{
    Console.Write("Enter first number: ");
    int first = int.Parse(Console.ReadLine() ?? "");
    Console.Write("Enter second number: ");
    int second = int.Parse(Console.ReadLine() ?? "");
    Console.WriteLine($"Result: {first / second}");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Cannot divide by zero.");
}
catch (Exception)
{
    Console.WriteLine("Invalid number.");
}

#endregion

#region Task 2

Console.WriteLine();
try
{
    Console.Write("Enter your age: ");
    int age = int.Parse(Console.ReadLine() ?? "");
    Console.WriteLine($"Your age: {age}");
}
catch (FormatException)
{
    Console.WriteLine("Age must be a number.");
}
catch (OverflowException)
{
    Console.WriteLine("Number is too big or too small.");
}

#endregion

#region Task 3

Console.WriteLine();
int[] numbers = { 10, 20, 30, 40, 50 };
try
{
    Console.Write("Enter index (0-4): ");
    int index = int.Parse(Console.ReadLine() ?? "");
    Console.WriteLine($"Element: {numbers[index]}");
}
catch (IndexOutOfRangeException)
{
    Console.WriteLine("Index is out of range.");
}
catch (Exception)
{
    Console.WriteLine("Invalid index.");
}

#endregion

#region Task 4

Console.WriteLine();
try
{
    Console.Write("Enter first number: ");
    int a = int.Parse(Console.ReadLine() ?? "");
    Console.Write("Enter second number: ");
    int b = int.Parse(Console.ReadLine() ?? "");
    Console.WriteLine($"Numbers: {a} and {b}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

#endregion

#region Task 5

Console.WriteLine();
try
{
    Console.WriteLine("Try block started.");
    Console.Write("Enter a number: ");
    int number = int.Parse(Console.ReadLine() ?? "");
    Console.WriteLine($"100 / {number} = {100 / number}");
    Console.WriteLine("Try block finished.");
}
catch (Exception ex)
{
    Console.WriteLine($"Catch block worked: {ex.Message}");
}
finally
{
    Console.WriteLine("Finally block always works.");
}

#endregion