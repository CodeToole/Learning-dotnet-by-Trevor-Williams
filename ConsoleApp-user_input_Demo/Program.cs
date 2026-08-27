// declare varibles
string name = string.Empty;
int age = 0;
int retirementAge = 65;

// prompt user for input
Console.Write("Enter your name: ");
// read user input
name = Console.ReadLine();

Console.Write("Enter your Age: ");
age = Convert.ToInt32(Console.ReadLine());
// prossess the input
int workYearsLeft = retirementAge - age;
// output the result
Console.WriteLine($"full name: {name}");
Console.WriteLine($"Age: {age}");
Console.WriteLine($"You have {workYearsLeft} years left until retirement.");