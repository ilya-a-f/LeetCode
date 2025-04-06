public class Solution
{
    public IList<int> LargestDivisibleSubset(int[] nums)
    {
        var next = new int[nums.Length];
        var lens = new int[nums.Length];

        Array.Fill(next, int.MinValue);
        Array.Fill(lens, 1);
        Array.Sort(nums);

        for (var i = nums.Length - 1; i >= 0; i--)
        for (var j = i + 1; j < nums.Length; j++)
        {
            if (nums[j] % nums[i] == 0 && lens[j] + 1 > lens[i])
            {
                lens[i] = lens[j] + 1;
                next[i] = j;
            }
        }

/*
        Console.WriteLine("nums="+string.Join(",", nums.Select(l => $"{l,3:d}")));
        Console.WriteLine("     "+string.Join(",", Enumerable.Range(0, nums.Length).Select(l => $"{l,3:d}")));
        Console.WriteLine("lens="+string.Join(",", lens.Select(l => $"{l,3:d}")));
        Console.WriteLine("next="+string.Join(",", next.Select(l => $"{l,3:d}")));
        */



        var index = 0;
        for (var i = 0; i < lens.Length; i++)
            if (lens[index] < lens[i])
                index = i;

        var result = new List<int>();

        while (index != int.MinValue)
        {
            result.Add(nums[index]);
            index = next[index];
        }

        return result;
    }
}