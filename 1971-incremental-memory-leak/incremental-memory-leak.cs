public class Solution
{
    public int[] MemLeak(int memory1, int memory2)
    {
        for (var i = 0; i < int.MaxValue; i++)
        {
            ref var memory = ref (memory1 >= memory2 ?
                ref memory1 : ref memory2);

            if (memory >= i)
                memory -= i;
            else
                return [i, memory1, memory2];
        }

        throw new Exception("Crashed");
    }
}