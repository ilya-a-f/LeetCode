public class Solution
{
    public bool IsDecomposable(string s)
    {
        var found2 = false;

        foreach (var sub in Decompose(s))
        {
            switch (sub?.Length)
            {
                case 1: return false;
                case 2 when found2: return false;
                case 2 when !found2: found2 = true; break;
                case 3: continue;
                default: throw new Exception("Sorry");
            }
        }

        return found2;

        IEnumerable<string> Decompose(string s)
        {
            var sub = "";

            foreach (var c in s)
            {
                if (sub.Length == 3 || sub.Length > 0 && sub[^1] != c)
                {
                    yield return sub;
                    sub = "";
                }

                sub += c;
            }

            yield return sub;
        }
    }
}