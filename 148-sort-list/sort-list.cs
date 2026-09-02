public class Solution
{
    public ListNode SortList(ListNode head)
    {
        var blockSize = 1;
        while (TryBottomUpMergePass(ref head, blockSize))
            blockSize *= 2;

        return head;
    }

    bool TryBottomUpMergePass(ref ListNode head, int blockSize)
    {
        ref var curr = ref head;
        var needAtLeastOneMorePass = false;

        while (curr != null)
        {
            var next = SplitAfter(curr, blockSize);
            var rest = SplitAfter(next, blockSize);
            needAtLeastOneMorePass |= rest != null;
            curr = ref MergeSorted(ref curr, next);
            curr = rest;
        }

        return needAtLeastOneMorePass;
    }

    ref ListNode MergeSorted(ref ListNode merged, ListNode list2)
    {
        var list1 = merged;

        while (list1 != null && list2 != null)
        {
            if (list1.val <= list2.val)
                (merged, list1) = (list1, list1.next);
            else
                (merged, list2) = (list2, list2.next);

            merged = ref merged.next;
        }

        merged = list1 ?? list2;

        while (merged != null)
            merged = ref merged.next;

        return ref merged;
    }

    int GetLength(ListNode head)
    {
        var length = 0;

        for (var node = head; node != null; node = node.next)
            length++;

        return length;
    }

    ListNode SplitAfter(ListNode head, int size)
    {
        ref var node = ref head;

        while (node != null && size --> 0)
            node = ref node.next;

        (var remainder, node) = (node, null);
        return remainder;
    }
}