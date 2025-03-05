public class Solution
{
    public bool IsDecomposable(string s)
    {
        var found2 = false;

        foreach (var len in Decompose(s))
        {
            switch (len.Length % 3)
            {
                case 0: continue;
                case 1: return false;
                case 2 when found2: return false;
                case 2 when !found2: found2 = true; break;
                default: throw new InvalidOperationException("Error");
            }
        }

        return found2;

        IEnumerable<string> Decompose(string s)
        {
            var subs = "";

            foreach (var c in s)
            {
                if (string.IsNullOrEmpty(subs) || subs[0] == c)
                    subs += c;
                else
                {
                    yield return subs;
                    subs = "" + c;
                }

                if (subs.Length == 3)
                {
                    yield return subs;
                    subs = "";
                }
            }

            if (!string.IsNullOrEmpty(subs))
                yield return subs;
        }
    }
}