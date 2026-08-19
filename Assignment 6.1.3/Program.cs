Console.Write("Enter integers separated by spaces or commas: ");

string input = Console.ReadLine() ?? "";
string[] values = input
    .Trim('[', ']')
    .Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);

int[] nums = new int[values.Length];

for (int i = 0; i < values.Length; i++)
{
    nums[i] = int.Parse(values[i]);
}

int nextPosition = 0;

for (int i = 0; i < nums.Length; i++)
{
    if (nums[i] != 0)
    {
        nums[nextPosition] = nums[i];
        nextPosition++;
    }
}

while (nextPosition < nums.Length)
{
    nums[nextPosition] = 0;
    nextPosition++;
}

Console.Write("[");

for (int i = 0; i < nums.Length; i++)
{
    Console.Write(nums[i]);

    if (i < nums.Length - 1)
    {
        Console.Write(",");
    }
}

Console.WriteLine("]");
