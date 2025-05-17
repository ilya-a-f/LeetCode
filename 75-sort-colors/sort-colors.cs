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
                case Red when white != red:
                    nums[red++] = Red;
                    nums[white++] = White;
                    break;
                
                case Red when white == red:
                    nums[red++] = Red;
                    white += 1;
                    break;

                case White:
                    nums[white++] = White;
                    break;

                case Blue:
                    nums[white] = nums[--blue];
                    nums[blue] = Blue;
                    break;
            }
        }
    }
}