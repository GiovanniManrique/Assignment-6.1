LinkedList<string> houseTypes = new LinkedList<string>();

houseTypes.AddLast("Ranch");
houseTypes.AddLast("Colonial");
houseTypes.AddFirst("Cottage");

LinkedListNode<string>? colonialNode = houseTypes.Find("Colonial");

if (colonialNode != null)
{
    houseTypes.AddBefore(colonialNode, "Townhouse");
}

Console.WriteLine("Items in the linked list:");

foreach (string houseType in houseTypes)
{
    Console.WriteLine(houseType);
}

Console.WriteLine();
Console.WriteLine($"First item: {houseTypes.First!.Value}");
Console.WriteLine($"Last item: {houseTypes.Last!.Value}");

bool containsRanch = houseTypes.Contains("Ranch");
Console.WriteLine($"Does the list contain Ranch? {containsRanch}");

houseTypes.Remove("Ranch");

Console.WriteLine();
Console.WriteLine("Linked list after removing Ranch:");

foreach (string houseType in houseTypes)
{
    Console.WriteLine(houseType);
}
