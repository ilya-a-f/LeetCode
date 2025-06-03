public class Solution
{
    const int Closed = 0;
    const int Opened = 1;

    public int MaxCandies(int[] status, int[] candies, int[][] keys, int[][] containedBoxes, int[] initialBoxes)
    {
        var result = 0;
        var n = status.Length;
        var hasBoxes = new bool[n];
        var openedBoxes = new bool[n];
        var queue = new Queue<int>();

        foreach (var initialBox in initialBoxes)
        {
            hasBoxes[initialBox] = true;

            if (status[initialBox] == Opened)
            {
                openedBoxes[initialBox] = true;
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

                if (hasBoxes[key] && !openedBoxes[key])
                {
                    openedBoxes[key] = true;
                    queue.Enqueue(key);
                }
            }

            foreach (var newBox in containedBoxes[box])
            {
                hasBoxes[newBox] = true;

                if (status[newBox] == Opened && !openedBoxes[newBox])
                {
                    openedBoxes[newBox] = true;
                    queue.Enqueue(newBox);
                }
            }
        }
    }
}