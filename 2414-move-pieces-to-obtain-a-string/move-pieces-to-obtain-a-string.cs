public class Solution
{
    public bool CanChange(string start, string target)
    {
        return Pieces(start)
            .Zip(Pieces(target), (s, t) => (s, t))
            .All(p => (p.s.c, p.t.c) switch
            {
                ('L', 'L') when p.s.i >= p.t.i => true,
                ('R', 'R') when p.s.i <= p.t.i => true,
                ('$', '$') => true,
                _ => false,
            });

        IEnumerable<(char c, int i)> Pieces(string s)
        {
            for (var i = 0; i < s.Length; i++)
                if (s[i] != '_')
                    yield return (s[i], i);

            yield return ('$', int.MaxValue);
        }
    }
}