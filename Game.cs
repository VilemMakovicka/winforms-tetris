/// <summary>
/// Represents one single instance of a running game.
/// </summary>
public class Game {
    public bool Running;

    public Game() {
        Running = false;
    }

    public void Run() {
        Running = true;
        Renderer.Clear();
        Renderer.WindowContents.AddScreenItem((0, 0), new ScreenItem_Fill(Renderer.WindowContents.Size, "██"), 0);
        Renderer.WindowContents.AddScreenItem((4, 4), new ScreenItem_Fill((7, 7), "69"), 1);
        Renderer.WindowContents.AddScreenItem((1, 3), new ScreenItem_Fill((5, 5), "xc"), 2);
        Cycle();
    }

    public void Stop() {
        Running = false;
    }

    private async void Cycle() {
        while(Running) {
            Renderer.Render();
        }
    }
}