public class Solution
{
    public IList<IList<int>> LargeGroupPositions(string s)
    {
        var result = new List<IList<int>>();

        for (int start = 0, end = 0; end < s.Length; end++)
        {
            if (end == s.Length - 1 || s[start] != s[end + 1])
            {
                if (end - start + 1 >= 3)
                {
                    result.Add([start, end]);
                }

                start = end + 1;
            }
        }

        return result;
    }
}