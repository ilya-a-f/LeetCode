public class Solution
{
    public ListNode ReverseEvenLengthGroups(ListNode head)
    {
        ref var node = ref head;

        for (var length = 1; node != null; length++)
        {
            var rest = Slice(node, length, out var actual);

            if (int.IsEvenInteger(actual))
                node = Reverse(node, null);          // FIX: reverse the cut group only; the tail is reattached below
            
            node = ref SetTail(node, rest);          // FIX: ref re-assignment, so node moves to the slot after the group
        }

        return head;

        ref ListNode SetTail(ListNode head, ListNode rest)   // FIX: return a ref to the tail's next slot
        {
            ref var node = ref head;

            while (node.next != null)
                node = ref node.next;

            node.next = rest;
            return ref node.next;                    // FIX: return the slot, not the value
        }

        ListNode Slice(ListNode head, int length, out int actual)
        {
            actual = 0;
            ref var node = ref head;

            while (node != null && length --> 0)
            {
                node = ref node.next;
                actual += 1;
            }

            var tail = node;
            node = null;
            return tail;
        }

        ListNode Reverse(ListNode head, ListNode tail)
        {
            var prev = tail;

            for (var node = head; node != null;)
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