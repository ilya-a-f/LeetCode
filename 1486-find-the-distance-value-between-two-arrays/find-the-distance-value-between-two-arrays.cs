public class Solution
{
    public int FindTheDistanceValue(int[] arr1, int[] arr2, int d)
    {
        Array.Sort(arr1);
        Array.Sort(arr2);
        return arr1.Count(n => 
        {
            var closest = FindClosest(arr2, n);
            var res = Math.Abs(n - closest) > d;
            //Console.WriteLine($"n={n} closest={closest} res={res}");
            return res;            
        });
    }

    public int FindClosest(int[] nums, int num)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] >= num)
                right = mid;
            else
                left = mid + 1;
        }

        var num1 = left > 0 ? nums[left - 1] : -10000;
        var num2 = left < nums.Length ? nums[left] : 10000;
        //Console.WriteLine($"num1={num1} num2={num2}");
        return Math.Abs(num - num1) < Math.Abs(num - num2) ? num1 : num2;
    }
}