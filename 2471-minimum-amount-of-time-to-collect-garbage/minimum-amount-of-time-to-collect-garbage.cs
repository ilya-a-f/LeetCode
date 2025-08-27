public class Solution
{
    public int GarbageCollection(string[] garbage, int[] travel)
    {
        var time = 0;
        var result = 0;
        var trucks = new int['Z' + 1];

        for (var i = 0; i < garbage.Length; i++)
        {
            result += garbage[i].Length;

            foreach (var type in garbage[i])                
                trucks[type] = time;

            time += travel.ElementAtOrDefault(i);
        }

        return result + trucks.Sum();
    }
}