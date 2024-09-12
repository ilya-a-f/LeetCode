public class Solution
{
    public ListNode FrequenciesOfElements(ListNode head)
    {
        var result = null as ListNode;
        var dict = new Dictionary<int, ListNode>();

        for (var node = head; node != null; node = node.next)
        {
            if (!dict.ContainsKey(node.val))
                dict[node.val] = result = new(0, result);

            dict[node.val].val += 1;
        }

        return result;
    }
}