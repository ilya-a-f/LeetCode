public class Solution
{
    public string GameResult(ListNode head)
    {
        var score = 0;

        while (head != null)
        {
            score += head.val > head.next.val ? +1 : -1;
            head = head.next.next;
        }

        return score switch
        {
            > 0 => "Even",
            < 0 => "Odd",
              _ => "Tie",
        };
    }
}