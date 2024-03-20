public class Solution
{
    public ListNode MergeInBetween(ListNode list1, int a, int b, ListNode list2)
    {
        var prevA = Enumerate(list1).ElementAt(a - 1);
        var nextB = Enumerate(list1).ElementAt(b + 1);
        var tail2 = Enumerate(list2).First(n => n.next == null);

        prevA.next = list2;
        tail2.next = nextB;
        return list1;
    }

    public IEnumerable<ListNode> Enumerate(ListNode node)
    {
        while (node is not null)
        {
            yield return node;
            node = node.next;
        }
    }
}