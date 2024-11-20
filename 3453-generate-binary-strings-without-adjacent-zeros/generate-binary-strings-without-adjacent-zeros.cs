public class Solution
{
    public IList<string> ValidStrings(int n)
    {
        var result = new List<string>();
        result.AddRange(["0", "1"]);

        for (var i = 1; i < n; i++)
        {
            var next = new List<string>();

            foreach (var str in result)
            {
                next.Add(str + '1');

                if (str[^1] != '0')
                    next.Add(str + '0');
            }

            result = next;
        }

        return result;
    }
}