string[] fishArray = {"goldfish", "pufferfish", "clownfish", "bass", "flounder", "salmon"};

Console.WriteLine("Fish and their index are as follows");
printArray(fishArray);
Console.WriteLine();
selectFish();

void printArray(string[] array)
{
    for (int i = 0; i < array.Length; i++)
    {
        Console.WriteLine($"{i}: {array[i]}");
    }
}

void selectFish()
{
    bool validInput = false;
    string? userInputString;
    int userInputInt = -1;

    while (!validInput)
    {
        Console.Write("Please select a fish by index: ");
        userInputString = Console.ReadLine();
        validInput = int.TryParse(userInputString, out userInputInt);
    }

    try
    {
        Console.WriteLine($"Selected {fishArray[userInputInt]}");
    }
    catch (System.IndexOutOfRangeException)
    {
        Console.WriteLine("Fish index was out of range, please try again.");
    }
}