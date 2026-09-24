public class ScreenItem_Border : ScreenItem{
    public ScreenItem_Border(Vector2Int size) : base(size){
        foreach (Vector2Int position in Vector2Int.Range(size)) {
            if(position.y == 0) {
                if (position.x == 0) {
                    content[position] = "┌─";
                } else if (position.x == size.x - 1) {
                    content[position] = "─┐";
                } else {
                    content[position] = "──";
                }
            } else if (position.y == size.y - 1){
                if (position.x == 0) {
                    content[position] = "└─";
                } else if (position.x == size.x - 1) {
                    content[position] = "─┘";
                } else {
                    content[position] = "──";
                }
            } else if (position.x == 0) {
                content[position] = "│ ";
            } else if (position.x == size.x - 1) {
                content[position] = " │";
            } else {
                content[position] = "  ";
            }
        }
    }
}