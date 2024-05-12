public class Solution
{
    public int[] FindEvenNumbers(int[] digits)
    {
        var freq = new int[10];
        var result = new List<int>();

        foreach (var digit in digits)
            freq[digit] += 1;

        for (var i = 100; i <= 999; i += 2)
        {
            var str = i.ToString();
            if (str.All(chr => str.Count(c => c == chr) <= freq[chr - '0']))
                result.Add(i);
        }

        return result.ToArray();
    }
}