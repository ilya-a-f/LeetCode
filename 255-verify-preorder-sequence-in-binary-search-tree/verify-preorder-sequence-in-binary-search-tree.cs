public class Solution
{
    public bool VerifyPreorder(int[] preorder)
    {
        var ranges = new Stack<(int min, int max)>();
        ranges.Push((int.MinValue, int.MaxValue));

        foreach (var value in preorder)
        {
            var (min, max) = ranges.Pop();

            if (value < min)
            {
                return false;
            }

            while (value > max)
            {
                (min, max) = ranges.Pop();
            }

            ranges.Push((value, max));
            ranges.Push((min, value));
        }

        return true;
    }
}