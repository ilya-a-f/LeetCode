public class Solution
{
    public int MinOperations(int[] nums)
    {
        var result = 0;
        var flip = new int[3];

        for (var i = 0; i < nums.Length; i++)
        {
            if (int.IsEvenInteger(nums[i] + flip[1] + flip[2]))
            {
                result += 1;
                flip[0] = 1;
            }

            (flip[0], flip[1], flip[2]) = (0, flip[0], flip[1]);
        }

        return flip.Sum() > 0 ? -1 : result;
    }
}