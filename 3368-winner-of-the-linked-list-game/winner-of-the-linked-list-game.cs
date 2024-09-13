public class Solution
{
    public string GameResult(ListNode head) =>
        Values(head).Chunk(2).Sum(c => Math.Sign(c[0] - c[1])) switch
        {
            > 0 => "Even",
            < 0 => "Odd",
              _ => "Tie",
        };

    private IEnumerable<int> Values(ListNode head)
    {
        for (var node = head; node != null; node = node.next)
            yield return node.val;
    }
}