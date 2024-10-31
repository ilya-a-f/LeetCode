public class Solution {
    private bool ValidNum(long num, long baseV)
    {
        while(num >= baseV)
        {
            if(num %baseV != 1)
                return false;

            num /= baseV;
        }

        return num == 1;
    }
    public string SmallestGoodBase(string n) {
        if(n == string.Concat('1', n).ToString())
            return "2";

        BigInteger target = BigInteger.Parse(n);
        var res = target-1;
        var end = 2 * BigInteger.Log(target);
        for(int m = 3; m <= end; m++)
        {
            BigInteger left =2, right = target+10;
            while(left <= right)
            {
                var temp = left + (right-left)/2;
                var sum = BigInteger.Pow(temp, m) - 1;
                if(sum == target * (temp-1))
                {
                    res = BigInteger.Min(res, temp);
                    break;
                }
                
                if(sum < target * (temp-1))
                    left = temp+1;
                else 
                    right = temp-1;
            }
        }

        return res.ToString();
    }
}