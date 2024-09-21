public class Solution
{
    public int BadSensor(Span<int> sensor1, Span<int> sensor2)
    {
        var n = sensor1.Length - 1;
        var i = sensor1.CommonPrefixLength(sensor2);

        //Console.WriteLine(i);
        if (i >= n)
            return -1;

/*
        Print(sensor2[i..(sensor2.Length - 1)]);
        Print(sensor1[(i + 1)..]);
        Print(sensor1[i..(sensor1.Length - 1)]);
        Print(sensor2[(i + 1)..]);
    */

        var s1 = sensor1[i..n].SequenceEqual(sensor2[(i + 1)..]);
        var s2 = sensor2[i..n].SequenceEqual(sensor1[(i + 1)..]);

        // Console.WriteLine($"{s1} {s2}");

        if (s1 && s2)
            return -1;

        if (s1)
            return 1;
        
        if (s2)
            return 2;
        
        return 1;
    }

/*
    void Print(Span<int> span)
    {
        foreach (var n in span)
        {
            Console.Write(n + ", ");
        }

        Console.WriteLine();
    }
*/
}