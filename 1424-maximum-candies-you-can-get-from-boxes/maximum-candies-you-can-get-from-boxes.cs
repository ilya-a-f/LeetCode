public class Solution
{
    const int Closed = 0;
    const int Opened = 1;

    public int MaxCandies(int[] status, int[] candies, int[][] keys, int[][] containedBoxes, int[] initialBoxes)
    {
        var result = 0;
        var n = status.Length;
        var foundBoxes = new bool[n];
        var openedBoxes = new bool[n];
        var queue = new Queue<int>(n);

        foreach (var initialBox in initialBoxes)
        {
            GotBox(initialBox);
        }

        while (queue.TryDequeue(out var box))
        {
            result += candies[box];

            foreach (var newBox in containedBoxes[box])
                GotBox(newBox);

            foreach (var key in keys[box])
                GotKey(key);
        }

        return result;

        void GotBox(int box)
        {
            foundBoxes[box] = true;

            if (status[box] == Opened && !openedBoxes[box])
            {
                openedBoxes[box] = true;
                queue.Enqueue(box);
            }
        }

        void GotKey(int key)
        {
            status[key] = Opened;

            if (foundBoxes[key] && !openedBoxes[key])
            {
                openedBoxes[key] = true;
                queue.Enqueue(key);
            }
        }
    }
}