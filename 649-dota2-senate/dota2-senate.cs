public class Solution
{
    public string PredictPartyVictory(string senate)
    {
        var q = new Queue<int>();
        int balance = 0, banned = 0;

        foreach (var senator in senate)
        {
            balance += senator == 'R' ? +1 : -1;
            q.Enqueue(senator == 'R' ? +1 : -1);
        }

        while (q.Count != Math.Abs(balance))
        {
            var senator = q.Dequeue();

            if (Math.Sign(senator) != Math.Sign(banned))
                q.Enqueue(senator);
            else
                balance -= senator;

            banned -= senator;
        }

        return balance > 0 ? "Radiant" : "Dire";
    }
}