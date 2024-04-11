public class Solution
{
    public IList<IList<int>> LargeGroupPositions(string s)
    {
        var end = 0;
        var start = 0;
        var result = new List<IList<int>>();

        while (end < s.Length)
        {
            if (end + 1 == s.Length || s[start] != s[end + 1])
            {
                if (end - start + 1 >= 3)
                {
                    result.Add([start, end]);
                }

                start = end + 1;
            }

            end += 1;
        }

        return result;
    }
}