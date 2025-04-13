public class Solution
{
    public int MinimumPairRemoval(int[] nums)
    {
        var result = 0;
        var list = nums.ToList();

        while (!ScanList(list, out var i))
        {
            Console.WriteLine(string.Join(",", list) + $" i={i}");
            list[i + 1] += list[i];
            list.RemoveAt(i);
            result += 1;
        }

        return result;
    }

    public bool ScanList(List<int> list, out int minSumIndex)
    {
        minSumIndex = int.MinValue;
        var isNonDecreasing = true;
        var min = int.MaxValue;

        for (var i = 1; i < list.Count; i++)
        {
            isNonDecreasing &= list[i] >= list[i - 1];
            var sum = list[i - 1] + list[i];

            if (sum < min)
            {
                minSumIndex = i - 1;
                min = sum;
            }
        }

        return isNonDecreasing;
    }
}