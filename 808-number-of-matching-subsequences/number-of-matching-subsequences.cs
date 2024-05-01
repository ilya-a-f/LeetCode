public class Solution
{
    public int NumMatchingSubseq(string s, string[] words)
    {
        var indexes = Enumerable.Range(0, s.Length)
            .GroupBy(i => s[i])
            .ToDictionary(g => g.Key, g => g.ToArray());

        return words.Count(word =>
        {
            var position = -1;
            return word.All(c => indexes.ContainsKey(c) &&
                (position = BinarySearch(indexes[c], index => index > position)) != -1);
        });
    }

    public int BinarySearch(int[] nums, Predicate<int> predicate)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            if (predicate(nums[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left != nums.Length ? nums[left] : -1;
    }
}