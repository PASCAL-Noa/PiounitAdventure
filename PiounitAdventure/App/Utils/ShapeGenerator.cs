namespace PiounitAdventure;

public class ShapeGenerator
{
    public static string[] GenerateDiamond(int range)
    {
        if (range < 1) return Array.Empty<string>();

        int size = range * 2 - 1;
        string[] diamond = new string[size];

        // Build top half (including middle)
        for (int i = 0; i < range; i++)
        {
            int spaces = range - i - 1;
            int stars = i * 2 + 1;
            diamond[i] = new string(' ', spaces*2) + new string('*', stars*2) + new string(' ', spaces*2);
        }

        // Build bottom half (excluding middle since already included)
        for (int i = range; i < size; i++)
        {
            int mirror = size - i - 1; // Mirror index of the top
            diamond[i] = diamond[mirror];
        }

        return diamond;
    }
}