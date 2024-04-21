public class Solution
{
    public int SplitNum(int num)
    {
        var num1 = 0;
        var num2 = 0;
        var nums = new List<int>();
        
        while (num > 0)
        {
            nums.Add(num % 10);
            num /= 10;
        }

        nums.Sort();

        for (var i = 0; i < nums.Count; i++)
        {
            if (int.IsEvenInteger(i))
                num1 = num1 * 10 + nums[i];
            else
                num2 = num2 * 10 + nums[i];
        }

        return num1 + num2;
    }
}