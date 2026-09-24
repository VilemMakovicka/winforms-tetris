/// <summary>
/// Serves as one type representing a vector of two values. this could represent anything from a position in space to size of a square.
/// </summary>
public struct Vector2Int(int x, int y) {
    public int x = x;
    public int y = y;

    public static implicit operator Vector2Int((int x, int y) tuple) {
        return new Vector2Int(tuple.x, tuple.y);
    }

    public static Vector2Int operator -(Vector2Int a, Vector2Int b){
        return (a.x - b.x, a.y - b.y);
    }

    /// <param name="maxPosition">maximum given position</param>
    /// <returns>List of all possible positions between (0, 0) and the maximum position sorted ascending first by X and then Y.</returns>
    public static List<Vector2Int> Range(Vector2Int maxPosition) {
        List<Vector2Int> output = [];

        foreach (int x in Enumerable.Range(0, maxPosition.x)) {
            foreach (int y in Enumerable.Range(0, maxPosition.y)) {
                output.Add((x, y));
            }
        }

        return output;
    }

    /// <summary>
    /// Checks if a position is within (0, 0) and the given maximum position.
    /// </summary>
    public static bool PositionIsWithinRange(Vector2Int position, Vector2Int maximumPosition) {
        return 0 < position.x && position.x < maximumPosition.x &&
               0 < position.y && position.y < maximumPosition.y;
    }
}