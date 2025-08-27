public class Solution
{
    public int GarbageCollection(string[] garbage, int[] travel)
    {
        var time = 0;
        var result = 0;
        var trucks = new Dictionary<char, int>();

        for (var i = 0; i < garbage.Length; i++)
        {
            result += garbage[i].Length;

            foreach (var type in garbage[i])
                trucks[type] = time;

            if (i < travel.Length)
                time += travel[i];
        }

        return result + trucks.Values.Sum();
    }
}