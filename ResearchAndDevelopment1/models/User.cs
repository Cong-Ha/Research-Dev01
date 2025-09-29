
namespace ResearchAndDevelopment1.models;
public class User
{
    private string _name;
    private int _age;
    private string _hobby;

    public User(string name, int age, string hobby)
    {
        _name = name;
        _age = age;
        _hobby = hobby;
    }

    public static void DisplayInfo(User user){
        Console.WriteLine($"Name: {user._name}, Age: {user._age}");
    }
    public static void DisplayInfo(User user, string hobby){
        user._hobby = hobby;
        Console.WriteLine($"Name: {user._name}, Age: {user._age}, Hobby: {user._hobby}");

    }
    public static void DisplayInfo(User user, int age){
        var retirementAge = 65;
        var retirement = retirementAge - age;
        if (retirement > 0){
            Console.WriteLine($"Hello {user._name}, you are {user._age} years old and you will retire in {retirement} years");
        }else{
            Console.WriteLine($"Hello {user._name}, you are {user._age} years old and you have already retired");
        }
    }
}