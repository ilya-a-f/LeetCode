public class Solution
{
    public string NextClosestTime(string time)
    {
        var hh = int.Parse(time[0..2]);
        var mm = int.Parse(time[3..5]);
        var digits = GetDigits(time);
        var timeInt = hh * 100 + mm;
        var result = null as int?;
        var found = false;
        Search(0, 0);

        (hh, mm) = int.DivRem(result.Value, 100);
        return $"{hh:d2}:{mm:d2}";

        bool Search(int current, int index)
        {
            if (index == 4)
            {
                var (hh, mm) = int.DivRem(current, 100);
                if (hh >= 24 || mm >= 60)
                    return false;
                
                result ??= current;

                //Console.WriteLine($"{hh:d2}:{mm:d2}");
                
                if (found)
                {
                    result = current;
                    return true;
                }
                
                if (current == timeInt)
                    found = true;

                return false;
            }

            for (var d = 0; d <= 9; d++)
            {
                if (digits[d] && Search(current * 10 + d, index + 1))
                    return true;
            }

            return false;
        }

        bool[] GetDigits(string time)
        {
            var digits = new bool[10];
            var places = new[] { 0, 1, 3, 4 };

            foreach (var place in places)
                digits[time[place] - '0'] = true;

            return digits;
        }
    }
}