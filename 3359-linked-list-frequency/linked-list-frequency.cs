public class Solution
{
    public ListNode FrequenciesOfElements(ListNode head)
    {
        var freq = Values(head).GroupBy(val => val).Select(gr => gr.Count());
        
        ListNode result = null;
        ref var current = ref result;

        foreach (var f in freq)
        {
            current = new(f);
            current = ref current.next;
        }

        return result;

        IEnumerable<int> Values(ListNode head)
        {
            for (var node = head; node != null; node = node.next)
                yield return node.val;
        }
    }
}