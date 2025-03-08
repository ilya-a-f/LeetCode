public class Solution
{
    public bool CanChange(string start, string target)
    {
        return Pieces(start)
            .Zip(Pieces(target), (s, t) => (s, t))
            .All(p => (p.s.chr, p.t.chr, p.s.idx, p.t.idx) switch
            {
                ('L', 'L', var i, var j) when i >= j => true,
                ('R', 'R', var i, var j) when i <= j => true,
                ('$', '$', var i, var j) when i == j => true,
                _ => false,
            });

        IEnumerable<(char chr, int idx)> Pieces(string s)
        {
            for (var i = 0; i < s.Length; i++)
            {
                if (s[i] != '_')
                    yield return (s[i], i);
            }

            yield return ('$', s.Length);
        }
    }
}