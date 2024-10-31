public class Solution {
    public string SmallestGoodBase(string n) {
            long num = long.Parse(n);
    for (int i=63;i>0;i--)
    {
        long l = 2, h = num - 1; 
       while(l<=h)
        {
            long m = l + (h - l) / 2;
            long sum = 0, x = 1, flag = 0;
            for(int j=0;j<=i;j++)
            {
                sum += x;
                if (sum >= num) break;
                if(j<i && (num-sum)/m<x)
                {
                    flag = 1;
                    break;
                }
                else if (j < i)
                {
                    x *= m;
                }
            }
            if (sum > num || flag == 1) { h = m - 1; }
            else if (sum < num) { l = m + 1; }
            else return m.ToString();
            
        }
    }
    return "";
    }
}