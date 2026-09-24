public class ScreenItem_Fill : ScreenItem{
    public ScreenItem_Fill(Vector2Int size, string rs) : base(size){
        foreach (Vector2Int position in Vector2Int.Range(size)) {
            content[position] = rs;
        }
        contentModifiers.Add((new ScreenItem_Border(size), 0));
    }
}