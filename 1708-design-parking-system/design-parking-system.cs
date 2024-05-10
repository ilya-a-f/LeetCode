public class ParkingSystem
{
    private enum CarType { Big = 1, Medium = 2, Small = 3 };

    private readonly Dictionary<CarType, int> spaces = new();

    public ParkingSystem(int big, int medium, int small)
    {
        spaces[CarType.Big] = big;
        spaces[CarType.Medium] = medium;
        spaces[CarType.Small] = small;
    }
    
    public bool AddCar(int carType)
    {
        var carTypeEnum = (CarType)carType;

        if (spaces[carTypeEnum] <= 0)
            return false;

        spaces[carTypeEnum] -= 1;
        return true;
    }
}