public class Solution
{
    public int[] FindEvenNumbers(int[] digits)
    {
        var result = new List<int>();
        var dict = digits.GroupBy(d => d)
            .ToDictionary(gr => gr.Key, gr => gr.Count());

        for (var i = 100; i <= 999; i++)
        {
            var str = i.ToString();
            
            if (int.IsEvenInteger(i) &&
                str.All(chr => str.Count(c => c == chr) <= dict.GetValueOrDefault(chr - '0')))
                result.Add(i);
        }        

        return result.ToArray();
    }
}