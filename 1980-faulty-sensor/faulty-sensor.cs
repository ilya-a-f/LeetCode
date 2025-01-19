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

            switch (s1, s2)
            {
                case (true, true): continue;
                case (true, false): return 1;
                case (false, true): return 2;
                case (false, false): throw new Exception("Invalid data");
            }
        }

        return -1;
    }
}