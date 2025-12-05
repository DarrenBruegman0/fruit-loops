/*

Create a List<string> called Fruits and populate it with at least 5 different fruits.
Use a foreach loop to print all fruits in the list.
Add at least 2 more fruits to the list.
Remove at least 1 fruit from the list.
Use at least 3 different List methods (such as .Contains(), .IndexOf(), .Sort(), .Reverse(), .Count, etc.) on your list.
Print the list after each change so it’s clear what the current contents are.

*/
using System.Formats.Asn1;

List<string> Fruits = ["Apple", "Banana", "Cherry", "Date", "Elderberry"];
foreach (string fruit in Fruits)
{
    Console.WriteLine(fruit);
}
Fruits.Add("Fig");
foreach (string fruit in Fruits)
{
    Console.WriteLine(fruit);
}
Fruits.Add("Grape");
foreach (string fruit in Fruits)
{
    Console.WriteLine(fruit);
}
Fruits.Remove("Banana");
foreach (string fruit in Fruits)
{
    Console.WriteLine(fruit);
}

while (true)
{
    //print fruits
    foreach (string fruit in Fruits)
    {
        Console.WriteLine(fruit);
    }
    string input = null;
    // input validation
    while (input == null || input == "")
    {
        Console.Write("Add/remove/search/sort:  ");
        input = Console.ReadLine().ToLower();
    }
    if (input == "add")
    {
        Console.Write("Enter fruit to add: ");
        string newFruit = Console.ReadLine();
        // input validation
        if (newFruit == null || newFruit == "")
        {
            Console.WriteLine("Invalid input");
        }
        else if (!Fruits.Contains(newFruit))
        {
            Fruits.Add(newFruit);
        }
        else
        {
            Console.WriteLine("Fruit already exists");
        }
    }
    else if (input == "remove")
    {
        Console.Write("Enter fruit to remove: ");
        string removeFruit = Console.ReadLine();
        // input validation
        if (removeFruit == null || removeFruit == "")
        {
            Console.WriteLine("Invalid input");
        }
        else if (Fruits.Contains(removeFruit))
        {
            Fruits.Remove(removeFruit);
        }
        else
        {
            Console.WriteLine("Fruit does not exist");
        }
    }
    else if (input == "search")
    {
        Console.Write("Enter fruit to search: ");
        string searchFruit = Console.ReadLine();
        // input validation
        if (searchFruit == null || searchFruit == "")
        {
            Console.WriteLine("Invalid input");
        }
        else if (Fruits.Contains(searchFruit))
        {
            Console.WriteLine($"Fruit found at index {Fruits.IndexOf(searchFruit)}");
        }
        else
        {
            Console.WriteLine("Fruit does not exist");
        }
    }
    else if (input == "sort")
    {
        Fruits.Sort();
    }
}