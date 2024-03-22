public class Solution
{
    readonly IEqualityComparer<ListNode> comparer =
        EqualityComparer<ListNode>.Create((a, b) => a.val == b.val);

    public bool IsPalindrome(ListNode head) =>
        Enumerate(head).SequenceEqual(Enumerate(head).Reverse(), comparer);

    public IEnumerable<ListNode> Enumerate(ListNode node)
    {
        while (node != null)
        {
            yield return node;
            node = node.next;
        }
    }
}