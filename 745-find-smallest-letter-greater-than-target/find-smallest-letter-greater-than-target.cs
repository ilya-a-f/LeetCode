public class Solution
{
    public char NextGreatestLetter(char[] letters, char target)
    {
        var left = 0;
        var right = letters.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (letters[mid] > target)
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left != letters.Length ? letters[left] : letters.First();
    }
}