public class SnakeGame
{
    int score = 0;
    readonly int width;
    readonly int height;
    readonly int[][] food;
    readonly LinkedList<(int, int)> snake = new();
    readonly HashSet<(int, int)> occupied = new();

    public SnakeGame(int width, int height, int[][] food)
    {
        this.food = food;
        this.width = width;
        this.height = height;
        snake.AddFirst((0, 0));
        occupied.Add((0, 0));
    }
    
    public int Move(string direction)
    {
        var (r, c) = snake.First.Value;

        var (nr, nc) = direction switch
        {
            "R" => (r, c + 1),
            "L" => (r, c - 1),
            "D" => (r + 1, c),
            "U" => (r - 1, c),
        };

        if (nr < 0 || nr >= height ||
            nc < 0 || nc >= width)
            return -1;
        
        var foundFood = false;
        
        if (score < food.Length)
        {
            var fr = food[score][0];
            var fc = food[score][1];

            if (nr == fr && nc == fc)
            {
                foundFood = true;
                score += 1;
            }
        }

        if (!foundFood)
        {
            var tail = snake.Last.Value;
            occupied.Remove(tail);
            snake.RemoveLast();
        }

        if (occupied.Contains((nr, nc)))
            return -1;

        snake.AddFirst((nr, nc));
        occupied.Add((nr, nc));
        return score;
    }
}