public class Solution
{
    public string PredictPartyVictory(string senate)
    {
        var balance = 0;
        var current = 0;
        var queue = new Queue<int>();

        foreach (var senator in senate)
        {
            var delta = senator == 'R' ? +1 : -1;
            queue.Enqueue(delta);
            balance += delta;
        }

        while (queue.Count != Math.Abs(balance))
        {
            var senator = queue.Dequeue();

            if (Math.Sign(current) == Math.Sign(senator))
            {
                current -= senator;
                balance -= senator;
                continue;
            }

            current -= senator;
            queue.Enqueue(senator);
        }

        return balance > 0 ? "Radiant" : "Dire";
    }
}