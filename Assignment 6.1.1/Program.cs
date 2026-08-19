Console.Write("How many houses would you like to add? ");

int numberOfHouses = int.Parse(Console.ReadLine()!);
HouseNode? firstHouse = null;
HouseNode? lastHouse = null;

for (int i = 0; i < numberOfHouses; i++)
{
    HouseNode newHouse = new HouseNode();

    Console.WriteLine($"Enter information for house {i + 1}:");

    Console.Write("House number: ");
    newHouse.HouseNumber = int.Parse(Console.ReadLine()!);

    Console.Write("Address: ");
    newHouse.Address = Console.ReadLine() ?? "";

    Console.Write("Type of house: ");
    newHouse.HouseType = Console.ReadLine() ?? "";

    if (firstHouse == null)
    {
        firstHouse = newHouse;
        lastHouse = newHouse;
    }
    else
    {
        lastHouse!.Next = newHouse;
        lastHouse = newHouse;
    }

    Console.WriteLine();
}

Console.Write("Enter a house number to search for: ");
int searchNumber = int.Parse(Console.ReadLine()!);

HouseNode? currentHouse = firstHouse;
bool houseWasFound = false;

while (currentHouse != null)
{
    if (currentHouse.HouseNumber == searchNumber)
    {
        Console.WriteLine("House found:");
        Console.WriteLine($"House number: {currentHouse.HouseNumber}");
        Console.WriteLine($"Address: {currentHouse.Address}");
        Console.WriteLine($"Type of house: {currentHouse.HouseType}");
        houseWasFound = true;
        break;
    }

    currentHouse = currentHouse.Next;
}

if (houseWasFound == false)
{
    Console.WriteLine("The house was not found.");
}

class HouseNode
{
    public int HouseNumber;
    public string Address = "";
    public string HouseType = "";
    public HouseNode? Next;
}
