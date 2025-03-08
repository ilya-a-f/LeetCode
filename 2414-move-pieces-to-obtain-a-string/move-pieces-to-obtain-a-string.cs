public class Solution
{
    public bool CanChange(string start, string target)
    {
        foreach (var (s, t) in Pieces(start).Zip(Pieces(target)))
        {
            switch (s.c, t.c)
            {
                case ('L', 'L') when s.i >= t.i: continue;
                case ('R', 'R') when s.i <= t.i: continue;
                case ('$', '$') : return true;
                default: return false;
            }
        }

        throw new Exception("Unreachanble code");

        IEnumerable<(char c, int i)> Pieces(string s)
        {
            for (var i = 0; i < s.Length; i++)
                if (s[i] != '_')
                    yield return (s[i], i);

            while (true)
                yield return ('$', int.MaxValue);
        }
    }
}