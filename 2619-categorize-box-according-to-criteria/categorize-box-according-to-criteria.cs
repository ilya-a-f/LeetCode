public class Solution
{
    public string CategorizeBox(int length, int width, int height, int mass) =>
        new Box(length, width, height, mass).Category;

    public class Box(int length, int width, int height, int mass)
    {
        public bool IsBulky =>
            length >= 1e4 || width >= 1e4 || height >= 1e4 ||
            1L * length * width * height >= 1e9;

        public bool IsHeavy => mass >= 100;

        public string Category => this switch
        {
            _ when IsBulky && IsHeavy => "Both",
            _ when IsBulky => "Bulky",
            _ when IsHeavy => "Heavy",
            _ => "Neither",
        };
    }
}