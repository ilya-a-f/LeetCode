public class Solution
{
    public ListNode SortList(ListNode head)
    {
        var length = GetLength(head);

        for (var blockSize = 1; blockSize < length; blockSize *= 2)
            BottomUpMergePass(ref head, blockSize);

        return head;
    }

    void BottomUpMergePass(ref ListNode head, int blockSize)
    {
        ref var curr = ref head;

        while (curr != null)
        {
            var block1 = curr;
            var block2 = SplitAfter(curr, blockSize);
            var rest = SplitAfter(block2, blockSize);

            var (sortedHead, sortedTail) = MergeSortedLists(block1, block2);

            curr = sortedHead;
            curr = ref sortedTail.next;
            curr = rest;
        }
    }

    int GetLength(ListNode head)
    {
        var length = 0;

        for (var node = head; node != null; node = node.next)
            length++;
            
        return length;
    }

    ListNode SplitAfter(ListNode list, int count)
    {
        var node = new ListNode(next: list);

        while (count --> 0 && node != null)
            node = node.next;

        var remainder = node?.next;
        node?.next = null;
        return remainder;
    }

    (ListNode Head, ListNode Tail) MergeSortedLists(ListNode list1, ListNode list2)
    {
        var dummy = new ListNode();
        var tail = dummy;

        while (list1 != null && list2 != null)
        {
            if (list1.val <= list2.val)
                AppendNode(ref tail, ref list1);
            else
                AppendNode(ref tail, ref list2);
        }

        while (list1 != null)
            AppendNode(ref tail, ref list1);

        while (list2 != null)
            AppendNode(ref tail, ref list2);

        return (dummy.next, tail);

        void AppendNode(ref ListNode tail, ref ListNode node)
        {
            tail.next = node;
            tail = tail.next;
            node = node.next;
        }
    }
}