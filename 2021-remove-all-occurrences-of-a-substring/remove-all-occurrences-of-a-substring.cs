public class Solution
{
    public string RemoveOccurrences(string s, string part)
    {
        var result = new StringBuilder();

        foreach (var c in s)
        {
            result.Append(c);

            while (CheckContains())
                result.Length -= part.Length;
        }

        return result.ToString();

        bool CheckContains()
        {
            var start = result.Length - part.Length;
            if (start < 0)
                return false;            

            for (var i = 0; i < part.Length; i++)
            {
                if (result[start + i] != part[i])
                    return false;
            }
            
            return true;
        }
    }
}