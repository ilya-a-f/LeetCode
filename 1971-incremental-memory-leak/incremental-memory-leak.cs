public class Solution
{
    public int[] MemLeak(int memory1, int memory2)
    {
        var time = 1;

        while (true)
        {
            ref var memory = ref memory1;

            if (memory1 < memory2)
                memory = ref memory2;

            if (memory < time)
                break;

            memory -= time;
            time += 1;
        }

        return [time, memory1, memory2];
    }
}