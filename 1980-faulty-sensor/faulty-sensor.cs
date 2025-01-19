public class Solution
{
    public int BadSensor(int[] sensor1, int[] sensor2)
    {
        var i = 0;
        var n = sensor1.Length;
        
        while (i < n && sensor1[i] == sensor2[i])
        {
            i += 1;
        }

        var s1 = true;
        var s2 = true;

        while (++i < n)
        {
            s1 &= sensor1[i - 1] == sensor2[i];
            s2 &= sensor2[i - 1] == sensor1[i];
        }

        return (s1, s2) switch
        {
            (true, false) => 1,
            (false, true) => 2,
            _ => -1,
        };
    }
}