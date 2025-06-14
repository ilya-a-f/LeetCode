public class Solution
{
    public int MinMaxDifference(int num)
    {
        var str = num.ToString();
        return GetMax() - GetMin();

        int GetMax()
        {
            foreach (var c in str)
            {
                if (c != '9')
                {
                    return int.Parse(str.Replace(c, '9'));
                }
            }

            return num;
        }

        int GetMin()
        {
            return int.Parse(str.Replace(str[0], '0'));
            
        }
    }
}