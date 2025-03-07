public class Solution
{
    public bool CanChange(string start, string target)
    {
        //Console.WriteLine(string.Join(',', Sequence(start)));
        //Console.WriteLine(string.Join(',', Sequence(target)));
        if (Sequence(start).Count() != Sequence(target).Count())
            return false;

        return Sequence(start).Zip(Sequence(target)).All(p =>
        {
            //Console.WriteLine(p);
        
        return p switch
        {
            ({Index: var idx1, Item: 'L'}, {Index: var idx2, Item: 'L'}) => idx1 >= idx2,
            ({Index: var idx1, Item: 'R'}, {Index: var idx2, Item: 'R'}) => idx1 <= idx2,
            _ => false,
        };});

        IEnumerable<(int Index, char Item)> Sequence(string s) => s.Index().Where(p => p.Item != '_');
    }
}