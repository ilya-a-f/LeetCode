public class Solution
{
    public int WaysToMakeFair(int[] nums)
    {
        var result = 0;
        var evnSuffixSum = 0;
        var oddSuffixSum = 0;
        var evnPrefixSum = 0;
        var oddPrefixSum = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            evnSuffixSum += int.IsEvenInteger(i) ? nums[i] : 0;
            oddSuffixSum += int.IsOddInteger (i) ? nums[i] : 0;
        }

        for (var i = 0; i < nums.Length; i++)
        {
            evnSuffixSum -= int.IsEvenInteger(i) ? nums[i] : 0;
            oddSuffixSum -= int.IsOddInteger (i) ? nums[i] : 0;

            if (oddPrefixSum + evnSuffixSum ==
                evnPrefixSum + oddSuffixSum)
                result += 1;

            evnPrefixSum += int.IsEvenInteger(i) ? nums[i] : 0;
            oddPrefixSum += int.IsOddInteger (i) ? nums[i] : 0;
        }

        return result;
    }
}