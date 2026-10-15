public class Solution
{
    public string PredictPartyVictory(string senate)
    {
        var balance = 0;
        var repress = 0;
        var q = new Queue<int>();

        foreach (var senator in senate)
        {
            var delta = senator == 'R' ? +1 : -1;
            balance += delta;
            q.Enqueue(delta);
        }

        while (q.Count != Math.Abs(balance))
        {
            var senator = q.Dequeue();

            if (Math.Sign(repress) == Math.Sign(senator))
            {
                repress -= senator;
                balance -= senator;
            }
            else
            {
                repress -= senator;
                q.Enqueue(senator);
            }
        }

        return balance > 0 ? "Radiant" : "Dire";
    }
}