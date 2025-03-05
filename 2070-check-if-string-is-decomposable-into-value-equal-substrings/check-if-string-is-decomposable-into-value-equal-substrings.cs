public class Solution
{
    public bool IsDecomposable(string s)
    {
        var found2 = false;

        foreach (var sub in Decompose(s))
        {
            switch (sub.Length)
            {
                case 1: return false;
                case 2 when found2: return false;
                case 2 when !found2: found2 = true; break;
                case 3: continue;
                default: throw new Exception("Error");
            }
        }

        return found2;
    }

    public IEnumerable<string> Decompose(string s)
    {
        var sub = "";

        foreach (var c in s)
        {
            if (sub != "" && sub[0] != c || sub.Length == 3)
            {
                yield return sub;
                sub = "";
            }

            sub += c;
        }

        yield return sub;
    }
}