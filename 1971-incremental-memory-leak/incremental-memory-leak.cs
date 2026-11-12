public class Solution
{
    public int[] MemLeak(int memory1, int memory2)
    {
        var time = 1;

        while (Math.Max(memory1, memory2) >= time)
        {
            if (memory1 >= memory2)
                memory1 -= time;
            else
                memory2 -= time;

            time += 1;
        }

        return [time, memory1, memory2];
    }
}