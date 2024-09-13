public class Solution
{
    public string GameResult(ListNode head)
    {
        var score = 0;

        for (var even = head; even != null;)
        {
            var odd = even.next;
            score += even.val > odd.val ? +1 : -1;
            even = odd.next;
        }

        return score switch
        {
            > 0 => "Even",
            < 0 => "Odd",
              _ => "Tie",
        };
    }
}