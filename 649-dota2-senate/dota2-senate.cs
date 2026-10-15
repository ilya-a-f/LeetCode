public class Solution
{
    public string PredictPartyVictory(string senate)
    {
        var total = 0;
        var balance = 0;
        var queue = new Queue<int>();

        foreach (var senator in senate)
        {
            var delta = senator == 'R' ? +1 : -1;
            queue.Enqueue(delta);
            total -= delta;
        }

        while (queue.Count != Math.Abs(total))
        {
            var senator = queue.Dequeue();

            if (balance > 0 && senator > 0)
            {
                balance -= 1;
                total += 1;
                continue;
            }

            if (balance < 0 && senator < 0)
            {
                balance += 1;
                total -= 1;
                continue;
            }

            balance -= senator;
            queue.Enqueue(senator);
        }

        return total > 0 ? "Dire" : "Radiant";
    }
}