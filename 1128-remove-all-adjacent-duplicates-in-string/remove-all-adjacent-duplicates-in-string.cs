public class Solution
{
    public string RemoveDuplicates(string s)
    {
        var list = new LinkedList<char>();

        foreach (var c in s)
        {
            if (list.Last?.Value == c)
            {
                list.RemoveLast();
            }
            else
            {
                list.AddLast(c);
            }
        }

        return string.Concat(list);
    }
}