// Write a program in C# Sharp to count the frequency of each element of an array

int[] arr = { 1, 2, 2, 3, 4, 4, 4, 5 };
var frequency = new Dictionary<int, int>();

foreach (int num in arr)
{
    if (frequency.ContainsKey(num))
    {
        frequency[num]++;
    }
    else
    {
        frequency[num] = 1;
    }
}
foreach (var keyValuePair in frequency)
{
    Console.WriteLine($"{keyValuePair.Key} occurs {keyValuePair.Value} times");
}
