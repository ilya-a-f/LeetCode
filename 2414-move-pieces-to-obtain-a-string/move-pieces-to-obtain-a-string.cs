public class Solution
{
    public bool CanChange(string start, string target)
    {
        return Pieces(start).Zip(Pieces(target)).All(p => (p.First.c, p.Second.c) switch
        {
            ('L', 'L') when p.First.i >= p.Second.i => true,
            ('R', 'R') when p.First.i <= p.Second.i => true,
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