public class ParkingSystem
{
    private enum CarType { Big = 1, Medium = 2, Small = 3 };

    private readonly Dictionary<CarType, int> Spaces = new();

    public ParkingSystem(int big, int medium, int small)
    {
        Spaces[CarType.Big] = big;
        Spaces[CarType.Medium] = medium;
        Spaces[CarType.Small] = small;
    }
    
    public bool AddCar(int carType) => Spaces[(CarType)carType]-- > 0;
}