public class Solution
{
    public int BadSensor(Span<int> sensor1, Span<int> sensor2)
    {
        var i = sensor1.CommonPrefixLength(sensor2);
        var n = sensor1.Length - 1;

        if (i > n)
            return -1;

        

        var s1 = sensor1[i..n].SequenceEqual(sensor2[(i + 1)..]);
        var s2 = sensor2[i..n].SequenceEqual(sensor1[(i + 1)..]);

        return (s1, s2) switch
        {
            (true, false) => 1,
            (false, true) => 2,
            _ => -1,
        };
    }
}