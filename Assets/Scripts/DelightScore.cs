// A simple place to keep the player's total delight score.
// It is not attached to anything: just save the file in Assets/Scripts.
public static class DelightScore
{
    public static int Total = 0;

    public static void Add(int points)
    {
        Total += points;
    }
}
