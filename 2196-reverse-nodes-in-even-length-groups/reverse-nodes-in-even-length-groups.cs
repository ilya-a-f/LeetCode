public class Solution
{
    public ListNode ReverseEvenLengthGroups(ListNode head)
    {
        ref var node = ref head;

        for (var group = 1;; group++)
        {
            var tail = Slice(node, group);
            var count = Count(node);

            if (int.IsEvenInteger(count))
                node = Reverse(node);

            if (tail == null)
                break;

            node = ref GetTail(node);
            node = tail;
        }

        return head;

        int Count(ListNode head)
        {
            var count = 0;

            for (var node = head; node != null; node = node.next)
                count += 1;

            return count;
        }

        ref ListNode GetTail(ListNode head)
        {
            ref var node = ref head;

            while (node.next != null)
                node = ref node.next;

            return ref node.next;
        }

        ListNode Slice(ListNode head, int count)
        {
            ref var node = ref head;

            while (node != null && count --> 0)
                node = ref node.next;

            var tail = node;
            node = null;
            return tail;
        }

        ListNode Reverse(ListNode head)
        {
            var prev = null as ListNode;
            var node = head;

            while (node != null)
            {
                var next = node.next;
                node.next = prev;
                prev = node;
                node = next;
            }

            return prev;
        }
    }
}