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

            if (current > 0 && senator > 0)
            {
                current -= 1;
                balance -= 1;
                continue;
            }

            if (current < 0 && senator < 0)
            {
                current += 1;
                balance += 1;
                continue;
            }

            current -= senator;
            queue.Enqueue(senator);
        }

        return balance > 0 ? "Radiant" : "Dire";
    }
}