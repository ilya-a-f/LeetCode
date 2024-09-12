public class Solution
{
    public int[] ToArray(Node head)
    {
        var count = Values().Count();
        var result = new int[count];
        var index = 0;

        foreach (var val in Values())
            result[index++] = val;

        return result;

        IEnumerable<int> Values()
        {
            for (var node = head; node != null; node = node.next)
                yield return node.val;
        }
    }
}