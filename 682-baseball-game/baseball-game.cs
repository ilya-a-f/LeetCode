public class Solution
{
    public int CalPoints(string[] operations)
    {
        var scores = new List<int>();

        foreach (var operation in operations)
        {
            if (operation is "D")
                scores.Add(scores[^1] * 2);

            if (operation is "+")
                scores.Add(scores[^1] + scores[^2]);

            if (operation is "C")
                scores.RemoveAt(scores.Count - 1);

            if (int.TryParse(operation, out var x))
                scores.Add(x);
        }

        return scores.Sum();
    }
}