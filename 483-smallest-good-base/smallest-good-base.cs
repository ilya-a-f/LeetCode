public class Solution 
{
    public string SmallestGoodBase(string n) 
    {
        var target = BigInteger.Parse(n);
        var result = target - 1;

        for(int m = 2; m <= 2 * BigInteger.Log(target); ++m)
        {
            BigInteger left = 2;
            BigInteger right = target + 10;

            while(left <= right)
            {
                var temp = left + (right - left)/2;
                var sum = (BigInteger.Pow(temp, m) - 1);

                if( sum == target * (temp - 1))
                {   
                    result = BigInteger.Min(result, temp);
                    break;
                }

                if( sum < target * (temp - 1))
                {
                    left = temp + 1;
                }
                else
                {
                    right = temp - 1;
                }
            }
        }

        return result.ToString();
    }
}