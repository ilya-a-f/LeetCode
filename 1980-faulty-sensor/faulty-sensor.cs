public class Solution
{
    public int BadSensor(int[] sensor1, int[] sensor2)
    {
        var i = sensor1.AsSpan().CommonPrefixLength(sensor2);
        if (i == sensor1.Length)
            return -1;

        var s1 = true;
        var s2 = true;

        for (; i + 1 < sensor1.Length; i++)
        {
            s1 &= sensor1[i] == sensor2[i + 1];
            s2 &= sensor2[i] == sensor1[i + 1];
        }

        return (s1, s2) switch
        {
            (true, false) => 1,
            (false, true) => 2,
            _ => -1,
        };
    }
}