public class Solution
{
    public ListNode MergeInBetween(ListNode list1, int a, int b, ListNode list2)
    {
        ref var start = ref list1;

        while (--a > 0)
            start = ref start.next;

        ref var end = ref list1;

        while (--b >= -1)
            end = ref end.next;

        ref var node = ref list2;

        while (node != null)
           node = ref node.next;

        start.next = list2;
        node = end;
        // Console.WriteLine($"a={start.val} b={end.val}");

        return list1;    
    }
}