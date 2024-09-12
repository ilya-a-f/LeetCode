public class Solution
{
    public ListNode FrequenciesOfElements(ListNode head)
    {
        var freq = new Dictionary<int, int>();        
        for (var node = head; node != null; node = node.next)
            freq[node.val] = freq.GetValueOrDefault(node.val) + 1;
        
        ListNode result = null;
        ref var current = ref result;

        foreach (var (v, f) in freq)
        {
            current = new(f);
            current = ref current.next;
        }

        return result;
    }
}