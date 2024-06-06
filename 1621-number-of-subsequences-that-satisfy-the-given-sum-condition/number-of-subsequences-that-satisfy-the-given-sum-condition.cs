public class Solution
{
    const int modulo = 1_000_000_007;

    Dictionary<int, int> memo = new();

    public int NumSubseq(int[] nums, int target)
    {
        Array.Sort(nums);

        //Console.WriteLine(string.Join(",", nums));

        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            var j = nums.BinarySearch(num => nums[i] + num > target);            
            //Console.WriteLine($"i={i} j={j} len={j - i - 1}");

            if (j - i - 1 >= 0)
            {
                var p = power(j - i - 1);
                //Console.WriteLine($"p={p}");;
                result += p;
                result %= modulo;
            }
        }

        return result;

        int power(int n)
        {
            if (memo.ContainsKey(n))
                return memo[n];

            if (n == 0)
                return 1;

            return memo[n] = power(n - 1) * 2 % modulo;
        }
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(this IList<T> list, Predicate<T> predicate)
    {
        var left = 0;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(list[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}