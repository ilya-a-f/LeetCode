public class Solution
{
    public bool CanChange(string start, string target)
    {
        foreach (var (s, t) in Generate(start).Zip(Generate(target)))
        {
            switch (s.ch, t.ch)
            {
                case ('L', 'L') when s.index >= t.index:
                case ('R', 'R') when s.index <= t.index:
                    continue;
                
                case ('$', '$'):
                    return true;

                default:
                    return false;
            }
        }

        return false;

        IEnumerable<(char ch, int index)> Generate(string s)
        {
            for (var i = 0; i < s.Length; i++)
            {
                if (s[i] != '_')
                    yield return (s[i], i);
            }

            while (true)
                yield return ('$', int.MaxValue);
        }
    }
}