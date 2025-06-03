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
        var lookInBoxes = new Queue<int>(n);

        foreach (var initialBox in initialBoxes)
        {
            GotBox(initialBox);
        }

        while (lookInBoxes.TryDequeue(out var box))
        {
            result += candies[box];

            foreach (var key in keys[box])
                GotKey(key);

            foreach (var newBox in containedBoxes[box])
                GotBox(newBox);
        }

        return result;

        void GotBox(int box)
        {
            foundBoxes[box] = true;

            if (status[box] == Opened && !openedBoxes[box])
            {
                openedBoxes[box] = true;
                lookInBoxes.Enqueue(box);
            }
        }

        void GotKey(int box)
        {
            status[box] = Opened;

            if (foundBoxes[box] && !openedBoxes[box])
            {
                openedBoxes[box] = true;
                lookInBoxes.Enqueue(box);
            }
        }
    }
}