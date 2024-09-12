public class Solution
{
    public ListNode FrequenciesOfElements(ListNode head)
    {
        var result = null as ListNode;
        var dict = new Dictionary<int, ListNode>();

        for (var node = head; node != null; node = node.next)
        {
            if (!dict.TryGetValue(node.val, out var freq))
                result = dict[node.val] = freq = new(0, result);

            freq.val += 1;
        }            

        return result;
    }
}