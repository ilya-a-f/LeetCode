public class Solution
{
    public IList<bool> CamelMatch(string[] queries, string pattern)
    {
        return Array.ConvertAll(queries, GetAnswer);

        bool GetAnswer(string query)
        {
            var index = 0;

            foreach (var c in query)
            {
                if (index < pattern.Length && pattern[index] == c)
                    index++;
                else if (!char.IsLower(c))
                    return false;
            }

            return index == pattern.Length;
        }
    }
}