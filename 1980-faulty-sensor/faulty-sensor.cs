public class Solution
{
    public int BadSensor(int[] sensor1, int[] sensor2)
    {
        int i = 0;
        
        while (i < sensor1.Length && sensor1[i] == sensor2[i])
        {
            i += 1;
        }

        while (++i < sensor1.Length)
        {
            var s1 = sensor1[i - 1] == sensor2[i];
            var s2 = sensor2[i - 1] == sensor1[i];

            if (!s1 && !s2)
                return 3;

            if (s1 && !s2)
                return 1;
            
            if (s2 && !s1)
                return 2;
        }

        return -1;
    }
}