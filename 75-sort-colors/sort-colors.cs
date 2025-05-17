public class Solution
{
    const int Red = 0;
    const int Blue = 2;
    const int White = 1;

    public void SortColors(int[] nums)
    {
        var red = 0;
        var blue = nums.Length;
        var white = 0;

        while (white < blue)
        {
            switch (nums[white])
            {
                case Red:
                    (nums[red], nums[white]) = (nums[white], nums[red]);
                    white += 1;
                    red += 1;
                    break;

                case White:
                    white += 1;
                    break;

                case Blue:
                    blue -= 1;
                    (nums[white], nums[blue]) = (nums[blue], nums[white]);
                    break;
            }
        }
    }
}