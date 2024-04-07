/** 
 * Forward declaration of guess API.
 * @param  num   your guess
 * @return 	     -1 if num is higher than the picked number
 *			      1 if num is lower than the picked number
 *               otherwise return 0
 * int guess(int num);
 */

public class Solution : GuessGame
{
    public int GuessNumber(int n)
    {
        var left = 1;
        var right = n;

        while (left < right)
        {
            var num = left + (right - left) / 2;

            if (guess(num) > 0)
            {
                left = num + 1;
            }
            else
            {
                right = num;
            }
        }

        return left;
    }
}