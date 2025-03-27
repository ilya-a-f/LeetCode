public class Solution
{
    public int HouseCount(Street street, int k)
    {
        do
        {
            street.CloseDoor();
            street.MoveRight();
        } while (k --> 0);

        street.OpenDoor();

        var count = 0;

        do
        {
            count += 1;
            street.MoveRight();
        }
        while (!street.IsDoorOpen());

        return count;
    }
}