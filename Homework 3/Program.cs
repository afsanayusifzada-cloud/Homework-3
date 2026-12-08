#region Task 1
int[] numbers = { 4, 8, 15, 16, 23, 42 };
int sum = 0;
for (int i = 0; i < numbers.Length; i++)

{
    sum += numbers[i];
}
Console.WriteLine(sum);
sum = 0;
foreach (int number in numbers)
{
    sum += number;
}
Console.WriteLine(sum);
#endregion
#region Task 2 
int[] array2 = { 3, 7, 9, 25, 4 };
int max = array2[0];
foreach (int number in array2)
{
    if (number > max)
    {
        max = number;
    }
}
Console.WriteLine(max);
#endregion
#region Task 3
int[] array3 = { 3, 7, 9, 25, 4 };
int first = array3[0];
int last = array3[array3.Length - 1];
int result = first + last;
Console.WriteLine(result);
#endregion
#region Task 4 
int n = 16;
while (n % 2 == 0)
{
    n = n / 2;
}
if (n == 1)
{
    Console.WriteLine("beli");
}
else
{
    Console.WriteLine("xeyr");
}
#endregion
#region Task 5
int num = 23452;
    int count = 0;
    while (num > 0)
    {
        num = num / 10;
        count++;
    }
    Console.WriteLine(count);
    #endregion
    #region Task 6
    int[] sortedArray6 = { 3, 8, 12, 20, 31, 45, 60 };
    int searchNumber = 3;
    int foundIndex = -1;
    int start = 0;
    int end = sortedArray6.Length - 1;
    while (start <= end)
    {
        int middle = (start + end) / 2;
        if (sortedArray6[middle] == searchNumber)

        {
            foundIndex = middle;
            break;
        }
        else if (sortedArray6[middle] < searchNumber)
        {
            start = middle + 1;

        }
        else
        {
            end = middle - 1;
        }
    }
    Console.WriteLine(foundIndex);

    //Task 6b.)
    int[] array6b = { 5, -3, 0, 8, -1 };
    for (int i = 0; i < array6b.Length; i++)
    {
        if (array6b[i] >= 0)
        {
            array6b[i] += 2;
        }
    }
    foreach (int number in array6b)
    {
        Console.Write(number + " ");
    }
    Console.WriteLine();
    #endregion
    #region Task 7
    int[] array7 = { 1, 2, 3, 2, 4, 2 };
    int searchValue = 2;
    int repeatCount = 0;
    foreach (int number in array7)
    {
        if (number == searchValue)
        {
            repeatCount++;
        }
    }
    Console.WriteLine(repeatCount);
    #endregion
    #region Task 8
    int[] array8 = { 1, 2, 3, 4 };
    for (int i = array8.Length - 1; i >= 0; i--)
    {
        Console.Write(array8[i] + " ");
    }
    Console.WriteLine();
    #endregion
    #region Task 9
    int[] array9 = { 5, 3, 8, 1, 9 };
    int smallest = array9[0];
    foreach (int number in array9)
    {
        if (number < smallest)
        {
            smallest = number;
        }
    }
    Console.WriteLine(smallest);

    #endregion