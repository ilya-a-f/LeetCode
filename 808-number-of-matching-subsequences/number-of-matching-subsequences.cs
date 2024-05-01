public class Solution
{
    public int NumMatchingSubseq(string s, string[] words)
    {
        var dict = Enumerable.Range(0, s.Length)
            .GroupBy(i => s[i])
            .ToDictionary(g => g.Key, g => g.ToArray());

/*
        foreach (var (key, indexes) in dict)
        {
            Console.WriteLine($"Key={key}:");
            Console.WriteLine(string.Join(", ", indexes));
        }
        */

        return words.Count(word =>
        {
            var position = -1;
            //Console.WriteLine("Checking word " + word);

            var result = word.All(c =>
            {
                //Console.WriteLine("Checking char " + c);
                var result = dict.ContainsKey(c) &&
                    (position = BinarySearch(dict[c], index => index > position)) != -1;
                //Console.WriteLine("Result = " + result + " position = " + position);
                return result;
            });
            //Console.WriteLine($"word={word} result={result}");
            return result;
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