using Assignment3.classes;

Console.WriteLine("please enter the input");
String input=Console.ReadLine();

Assignment assignment=new Assignment();
Dictionary<char, int> result = assignment.CalculateRepeatedChar(input);
foreach(var item in result)
{
    Console.WriteLine($"{item.Key}:{item.Value}");
}