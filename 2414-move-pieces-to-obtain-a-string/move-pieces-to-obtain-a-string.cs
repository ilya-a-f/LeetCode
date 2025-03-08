public class Solution
{
    public bool CanChange(string start, string target)
    {
        return Pieces(start)
            .Zip(Pieces(target), (s, t) => (s, t))
            .All(p => (p.s.Item, p.t.Item) switch
            {
                ('L', 'L') => p.s.Index >= p.t.Index,
                ('R', 'R') => p.s.Index <= p.t.Index,
                ('$', '$') => true,
                _ => false,
            });
    }

    public IEnumerable<(int Index, char Item)> Pieces(string s) =>
        s.Index().Where(p => p.Item != '_').Append((s.Length, '$'));
}