public class Solution
{
    const int modulo = 1_000_000_007;

    Dictionary<int, int> memo = new();

    public int NumSubseq(int[] nums, int target)
    {
        Array.Sort(nums);

        int[] powers = new int[nums.Length];
        powers[0] = 1;

        for (int i = 1; i < nums.Length; i++)
        {
            powers[i] = (powers[i - 1] * 2) % modulo;
        }


        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            var j = BinarySearch(nums, num => nums[i] + num > target);
            result += powers.ElementAtOrDefault(j - i - 1);
            result %= modulo;
        }

        return result;
    }

    int Power2(int n) => n switch
    {
          0 => 1,
        < 0 => 0,
        _ when memo.ContainsKey(n) => memo[n],
        _ => memo[n] = Power2(n - 1) * 2 % modulo,
    };

    int BinarySearch<T>(IList<T> list, Predicate<T> predicate)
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