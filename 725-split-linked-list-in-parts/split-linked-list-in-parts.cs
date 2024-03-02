public class Solution
{
    public ListNode[] SplitListToParts(ListNode head, int k)
    {
        var result = new ListNode[k];
        var length = Enumerate(head).Count();

        for (var part = 0; part < k; part++)
        {
            result[part] = head;
            var size = (length / k) + (part < length % k ? 1 : 0);
            var last = Enumerate(head).Skip(size - 1).FirstOrDefault();

            if (last != null)
            {
                head = last.next;
                last.next = null;
            }
        }

        return result;
    }

    public IEnumerable<ListNode> Enumerate(ListNode head)
    {
        while (head is not null)
        {
            var next = head.next;
            yield return head;
            head = next;
        }
    }
}