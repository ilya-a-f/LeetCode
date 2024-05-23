public class Solution
{
    public int Search(int[] nums, int target)
    {
        var left = 0;
        var right = nums.Length;
        var first = nums[0];

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var num = nums[mid];
            var numInLeft = num >= first;
            var tgtInLeft = target >= first;
            var res = numInLeft == tgtInLeft && num < target || numInLeft != tgtInLeft && numInLeft;

            //Console.WriteLine($"left={left} right={right} mid={mid} num={num} numInLeft={numInLeft} tgtInLeft={tgtInLeft} res={res}");


            if (res)
                left = mid + 1;
            else
                right = mid;
        }

        return left < nums.Length && nums[left] == target ? left : -1;
    }
}