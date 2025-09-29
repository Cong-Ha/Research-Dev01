using ResearchAndDevelopment1.models;

Console.WriteLine("Hello, please enter your name");
var name = Console.ReadLine();
Console.WriteLine("Please enter your age");
var age = Console.ReadLine();
var ageInt = int.Parse(age);
Console.WriteLine("Please enter your hobby");
var hobby = Console.ReadLine();

User user = new User(name, ageInt, hobby);

User.DisplayInfo(user);
User.DisplayInfo(user, hobby);
User.DisplayInfo(user, ageInt);
