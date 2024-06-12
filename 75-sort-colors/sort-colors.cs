public class Solution
{
    const int Red = 0;
    const int White = 1;
    const int Blue = 2;

    public void SortColors(Span<int> nums)
    {
        var red = nums.Count(Red);
        var white = nums.Count(White);
        var blue = nums.Count(Blue);

        nums.Slice(0, red).Fill(Red);
        nums.Slice(red, white).Fill(White);
        nums.Slice(red + white).Fill(Blue);
    }
}