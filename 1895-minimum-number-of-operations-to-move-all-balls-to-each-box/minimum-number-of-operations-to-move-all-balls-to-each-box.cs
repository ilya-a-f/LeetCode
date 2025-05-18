public class Solution
{
    public int[] MinOperations(string boxes)
    {
        var result = new int[boxes.Length];
        var (leftBalls, leftIndexes) = (0, 0);
        var (rightBalls, rightIndexes) = (0, 0);
        
        for (var i = 0; i < boxes.Length; i++)
        {
            if (boxes[i] == '1')
            {
                rightBalls += 1;
                rightIndexes += i;
            }
        }

        for (var i = 0; i < boxes.Length; i++)
        {
            result[i] += i * leftBalls - leftIndexes;
            result[i] += rightIndexes - i * rightBalls;

            if (boxes[i] == '1')
            {
                leftBalls += 1;
                rightBalls -= 1;
                leftIndexes += i;
                rightIndexes -= i;
            }
        }

        return result;
    }
}