public class Solution
{
    const int Closed = 0;
    const int Opened = 1;

    public int MaxCandies(int[] status, int[] candies, int[][] keys, int[][] containedBoxes, int[] initialBoxes)
    {
        var result = 0;
        var n = status.Length;
        var queue = new Queue<int>();
        var hasBoxes = new HashSet<int>();
        var openedBoxes = new HashSet<int>();

        foreach (var initialBox in initialBoxes)
        {
            hasBoxes.Add(initialBox);

            if (status[initialBox] == Opened)
            {
                openedBoxes.Add(initialBox);
                queue.Enqueue(initialBox);
            }
        }

        while (queue.TryDequeue(out var box))
            OpenBox(box);

        return result;

        void OpenBox(int box)
        {
            result += candies[box];

            foreach (var key in keys[box])
            {
                status[key] = Opened;

                if (hasBoxes.Contains(key) && openedBoxes.Add(key))
                    queue.Enqueue(key);
            }

            foreach (var newBox in containedBoxes[box])
            {
                hasBoxes.Add(newBox);

                if (status[newBox] == Opened &&
                    openedBoxes.Add(newBox))
                    queue.Enqueue(newBox);
            }
        }
    }
}