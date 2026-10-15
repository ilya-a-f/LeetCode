public class Solution
{
    public string PredictPartyVictory(string senate)
    {
        var rTotal = 0;
        var dTotal = 0;
        var balance = 0;
        var queue = new Queue<char>();

        foreach (var senator in senate)
        {
            rTotal += senator == 'R' ? 1 : 0;
            dTotal += senator == 'D' ? 1 : 0;
            queue.Enqueue(senator);
        }

        while (rTotal != 0 && dTotal != 0)
        {
            var senator = queue.Dequeue();

            if (balance > 0 && senator == 'D')
            {
                balance -= 1;
                dTotal -= 1;
                continue;
            }

            if (balance < 0 && senator == 'R')
            {
                balance += 1;
                rTotal -= 1;
                continue;
            }

            balance += senator == 'R' ? +1 : -1;
            queue.Enqueue(senator);
        }

        return rTotal > 0 ? "Radiant" : "Dire";
    }
}