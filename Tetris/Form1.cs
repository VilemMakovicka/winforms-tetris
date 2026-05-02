/*
        chyby
                #0 bloky zajíždí do sebe při rotaci či pohybu do strany -- (pravděpodobně kvůli nokontrolování pravé a levé strany objektů při pohybu a rotaci)
                #1 bloky zmizí při dopadu po zrychlení času --  (pravděpodobně kvůli intervalu čištění hráčova pole rychlejšímu než interval kontrolování dopadu)
                #2 text mizí -- (kvůli aktualizování okna i beze změny)

        přidat
                #0 možnost schovat objekt na později
                #1 změnit barvy objektů na hezčí barevnou paletup
*/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace Tetris
{
    public partial class form_game : Form
    {
        public form_game()
        {
            InitializeComponent();
        }

        // [sloupec] [řádek] herní mapa jen s již položenými poly
        public int[][] gameMap;
        // [sloupec] [řádek] herní mapa jen s hráčovým objektem
        public int[][] playerMap;

        // velikost mapy
        public Point gameSize = new Point(10, 20);
        // [typ] [rotace] [sloupce] [řádky]
        public int[][][][] objectTypes;
        
        Point rectangleSize;
        Brush rectangleBrush;

        Point PlayerPoint = new Point(5, 0);
        int Tetromino_id, Tetromino_rotation;
        int Tetromino_Left, Tetromino_Right, Tetromino_Bottom;
        int gameInterval;

        int Tetromino_next;
        int Tetromino_hold;

        bool isTouching = false;
        bool Speedup = false;

        public int Score = 0, Lines = 0, Level = 0;

        //Onload
        private void form_game_Load(object sender, EventArgs e)
        {
            rectangleSize = new Point(pb_viewport.Size.Width / gameSize.X, pb_viewport.Size.Height / gameSize.Y);
            gameMap = new int[10][]{
                new int[20],
                new int[20],
                new int[20],
                new int[20],
                new int[20],
                new int[20],
                new int[20],
                new int[20],
                new int[20],
                new int[20]
            };
            playerMap = new int[10][]{
                new int[20],
                new int[20],
                new int[20],
                new int[20],
                new int[20],
                new int[20],
                new int[20],
                new int[20],
                new int[20],
                new int[20]
            };
            objectTypes = new int[8][][][]
            {
                //I
                new int[4][][]{
                    new int[4][]{
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 1, 1, 1, 1},
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 0, 0, 1, 0},
                    new int[4] { 0, 0, 1, 0},
                    new int[4] { 0, 0, 1, 0},
                    new int[4] { 0, 0, 1, 0},
                    },
                    new int[4][]{
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 1, 1, 1, 1},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 0, 1, 0, 0},
                    new int[4] { 0, 1, 0, 0},
                    new int[4] { 0, 1, 0, 0},
                    new int[4] { 0, 1, 0, 0},
                    }
                },
                //J
                new int[4][][]{
                    new int[4][]{
                    new int[4] { 2, 0, 0, 0},
                    new int[4] { 2, 2, 2, 0},
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 0, 2, 2, 0},
                    new int[4] { 0, 2, 0, 0},
                    new int[4] { 0, 2, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 2, 2, 2, 0},
                    new int[4] { 0, 0, 2, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 0, 2, 0, 0},
                    new int[4] { 0, 2, 0, 0},
                    new int[4] { 2, 2, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    }
                },
                //L
                new int[4][][]{
                    new int[4][]{
                    new int[4] { 0, 0, 3, 0},
                    new int[4] { 3, 3, 3, 0},
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 0, 3, 0, 0},
                    new int[4] { 0, 3, 0, 0},
                    new int[4] { 0, 3, 3, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 3, 3, 3, 0},
                    new int[4] { 3, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 3, 3, 0, 0},
                    new int[4] { 0, 3, 0, 0},
                    new int[4] { 0, 3, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    }
                },
                //O
                new int[4][][]{
                    new int[4][]{
                    new int[4] { 4, 4, 0, 0},
                    new int[4] { 4, 4, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 4, 4, 0, 0},
                    new int[4] { 4, 4, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 4, 4, 0, 0},
                    new int[4] { 4, 4, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 4, 4, 0, 0},
                    new int[4] { 4, 4, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    }
                },
                //S
                new int[4][][]{
                    new int[4][]{
                    new int[4] { 0, 5, 5, 0},
                    new int[4] { 5, 5, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 0, 5, 0, 0},
                    new int[4] { 0, 5, 5, 0},
                    new int[4] { 0, 0, 5, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 5, 5, 0},
                    new int[4] { 5, 5, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 5, 0, 0, 0},
                    new int[4] { 5, 5, 0, 0},
                    new int[4] { 0, 5, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    }
                },
                //T
                new int[4][][]{
                    new int[4][]{
                    new int[4] { 0, 6, 0, 0},
                    new int[4] { 6, 6, 6, 0},
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 0, 6, 0, 0},
                    new int[4] { 0, 6, 6, 0},
                    new int[4] { 0, 6, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 6, 6, 6, 0},
                    new int[4] { 0, 6, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    },
                    new int[4][]{
                    new int[4] { 0, 6, 0, 0},
                    new int[4] { 6, 6, 0, 0},
                    new int[4] { 0, 6, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    }
                },
                //Z
                new int[4][][]{
                    new int[4][]{
                    new int[4] { 7, 7, 0, 0},
                    new int[4] { 0, 7, 7, 0},
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0}
                    },
                    new int[4][]{
                    new int[4] { 0, 0, 7, 0},
                    new int[4] { 0, 7, 7, 0},
                    new int[4] { 0, 7, 0, 0},
                    new int[4] { 0, 0, 0, 0}
                    },
                    new int[4][]{
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 7, 7, 0, 0},
                    new int[4] { 0, 7, 7, 0},
                    new int[4] { 0, 0, 0, 0}
                    },
                    new int[4][]{
                    new int[4] { 0, 7, 0, 0},
                    new int[4] { 7, 7, 0, 0},
                    new int[4] { 7, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0}
                    }
                },
                //empty
                new int[1][][]{
                    new int[4][]{
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0},
                    new int[4] { 0, 0, 0, 0}
            };
            Random random = new Random();
            Tetromino_id = random.Next(0, 6);
            Tetromino_next = random.Next(0, 6);
            Tetromino_rotation = 1;

            gameInterval = timer_automatic.Interval;


            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
        }
        //Updaters
        private void timer_main_Tick(object sender, EventArgs e)
        {
            game_lineChecker();

            Refresh();
            textUpdate();

            if (Level < 9)
            {
                if (Lines >= (Level + 1) * 10)
                {
                    Lines = 0;
                    Level++;
                }
            }
            else if (Level < 16)
            {
                if (Lines >= 100)
                {
                    Lines = 0;
                    Level++;
                }
            }
            else if (Level < 26)
            {
                if (Lines >= (Level + (Level - 15)) * 10)
                {
                    Lines = 0;
                    Level++;
                }
            }
            else
            {
                if (Lines >= 200)
                {
                    Lines = 0;
                    Level++;
                }
            }
        }
        private void timer_automatic_Tick(object sender, EventArgs e)
        {
            if (!Speedup)
            {
                game_objectDrop();
                if (PlayerPoint.Y != 20 - Tetromino_Bottom)
                {
                    playerGridWhiten();
                    PlayerPoint.Y++;
                }
            }
        }
        private void timer_automaticFast_Tick(object sender, EventArgs e)
        {
            if (Speedup)
            {
                game_objectDrop();
                if (PlayerPoint.Y != 20 - Tetromino_Bottom)
                {
                    playerGridWhiten();
                    PlayerPoint.Y++;
                }
            }
        }

        //Input
        private void form_game_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                bool isTouching = false;

                for (int i = 0 + Tetromino_Right; i < 4 - Tetromino_Right; i++)
                {
                    for (int l = 0; l < 4 - Tetromino_Bottom; l++)
                    {
                        if (PlayerPoint.X > 1 + Tetromino_Left)
                        {
                            if (playerMap[PlayerPoint.X + i][PlayerPoint.Y + l] != 0)
                            {
                                if (gameMap[PlayerPoint.X + i - 1][PlayerPoint.Y + l] != 0)
                                {
                                    isTouching = true;
                                }
                            }
                        }
                    }
                }
                if (PlayerPoint.X > 0 - Tetromino_Left && isTouching == false)
                {
                    playerGridWhiten();
                    PlayerPoint.X -= 1;
                }
            }
            else if (e.KeyCode == Keys.Right)
            {
                if (PlayerPoint.X < 9 - (3 - Tetromino_Right))
                {
                    playerGridWhiten();
                    PlayerPoint.X += 1;
                }
            }
            else if (e.KeyCode == Keys.Up)
            {
                if (PlayerPoint.X > 10 - (4 - TetrominoPadding_Right(Tetromino_id, NextRotation(Tetromino_rotation))))
                {
                    PlayerPoint.X = 10-(4-TetrominoPadding_Right(Tetromino_id, NextRotation(Tetromino_rotation)));
                }
                if (PlayerPoint.X < 0 - TetrominoPadding_left(Tetromino_id, NextRotation(Tetromino_rotation)))
                {
                    PlayerPoint.X = 0 - TetrominoPadding_left(Tetromino_id, NextRotation(Tetromino_rotation));
                }

                Tetromino_rotation = NextRotation(Tetromino_rotation);
                //reset padding values

                Tetromino_Right = TetrominoPadding_Right(Tetromino_id, Tetromino_rotation);
                Tetromino_Left = TetrominoPadding_left(Tetromino_id, Tetromino_rotation);
                Tetromino_Bottom = TetrominoPadding_Bottom(Tetromino_id, Tetromino_rotation);

                playerGridWhiten();
            }
            else if (e.KeyCode == Keys.Down)
            {
                Speedup = true;
            }
        }
        private void form_game_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                Speedup = false;
            }
        }

        //gameDraw
        private void pb_viewport_Paint(object sender, PaintEventArgs e)
        {
            for (int i = 0; i < 4; i++)
            {
                for (int l = 0; l < 4; l++)
                {
                    if (objectTypes[Tetromino_id][Tetromino_rotation][l][i] != 0)
                    {
                        playerMap[l + PlayerPoint.X][i + PlayerPoint.Y] = objectTypes[Tetromino_id][Tetromino_rotation][l][i];
                    }
                }
            }

            for (int i = 0; i < gameSize.Y; i++)
            {
                for (int l = 0; l < gameSize.X; l++)
                {
                    switch (gameMap[l][i] + playerMap[l][i])
                    {
                        case 1:
                            rectangleBrush = Brushes.Cyan;
                            break;
                        case 2:
                            rectangleBrush = Brushes.Blue;
                            break;
                        case 3:
                            rectangleBrush = Brushes.Orange;
                            break;
                        case 4:
                            rectangleBrush = Brushes.Yellow;
                            break;
                        case 5:
                            rectangleBrush = Brushes.Green;
                            break;
                        case 6:
                            rectangleBrush = Brushes.Purple;
                            break;
                        case 7:
                            rectangleBrush = Brushes.Red;
                            break;
                        default:
                            rectangleBrush = Brushes.White;
                            break;
                    }
                    e.Graphics.FillRectangle(rectangleBrush, l * rectangleSize.X + 1, i * rectangleSize.Y + 1, rectangleSize.X - 2, rectangleSize.Y - 2);
                }
            }
        }
        private void pb_active_Paint(object sender, PaintEventArgs e)
        {
            for (int i = 0; i < 4; i++)
            {
                for (int l = 0; l < 4; l++)
                {
                    switch (objectTypes[Tetromino_id][Tetromino_rotation][l][i])
                    {
                        case 1:
                            rectangleBrush = Brushes.Cyan;
                            break;
                        case 2:
                            rectangleBrush = Brushes.Blue;
                            break;
                        case 3:
                            rectangleBrush = Brushes.Orange;
                            break;
                        case 4:
                            rectangleBrush = Brushes.Yellow;
                            break;
                        case 5:
                            rectangleBrush = Brushes.Green;
                            break;
                        case 6:
                            rectangleBrush = Brushes.Purple;
                            break;
                        case 7:
                            rectangleBrush = Brushes.Red;
                            break;
                        default:
                            rectangleBrush = Brushes.White;
                            break;
                    }
                    e.Graphics.FillRectangle(rectangleBrush, l * rectangleSize.X + 1, i * rectangleSize.Y + 1, rectangleSize.X - 2, rectangleSize.Y - 2);
                }
            }
        }

        private void pb_playerGrid_Paint(object sender, PaintEventArgs e)
        {
            //DrawPlayerGrid(e);
        }  //inactive

        //OnObjectDrop
        private void game_objectDrop()
        {
            if(PlayerPoint.Y >= 20-4+Tetromino_Bottom)
            {
                for(int i = 0; i < 10; i++)
                {
                    for(int l = 0; l < 20; l++)
                    {
                        if(playerMap[i][l] != 0)
                        {
                            gameMap[i][l] = playerMap[i][l];
                        }
                    }
                }
                game_newTetromino();
            }
            else
            {
                for (int i = 0; i < 4 - Tetromino_Left; i++)
                {
                    for (int l = 0; l < 4 - Tetromino_Bottom; l++)
                    {
                        if (PlayerPoint.X < 5 && /*PlayerPoint.X > 0 - Tetromino_Left &&*/ PlayerPoint.Y < 20 - (4 - Tetromino_Bottom))
                        {
                            if (Tetromino_Left > 0)
                            {
                                if (playerMap[PlayerPoint.X + i + Tetromino_Left][PlayerPoint.Y + l] != 0)
                                {
                                    if (gameMap[PlayerPoint.X + i + Tetromino_Left][PlayerPoint.Y + l + 1] != 0)
                                    {
                                        isTouching = true;
                                    }
                                }
                            }
                            else
                            {
                                if (playerMap[PlayerPoint.X + i][PlayerPoint.Y + l] != 0)
                                {
                                    if (gameMap[PlayerPoint.X + i][PlayerPoint.Y + l + 1] != 0)
                                    {
                                        isTouching = true;
                                    }
                                }
                            }
                        }
                        else if (PlayerPoint.X >= 5 && /*PlayerPoint.X < 10 - Tetromino_Right &&*/ PlayerPoint.Y < 20 - (4 - Tetromino_Bottom))
                        {
                            if (Tetromino_Right > 0)
                            {
                                if (playerMap[PlayerPoint.X + i - Tetromino_Right][PlayerPoint.Y + l] != 0)
                                {
                                    if (gameMap[PlayerPoint.X + i - Tetromino_Right][PlayerPoint.Y + l + 1] != 0)
                                    {
                                        isTouching = true;
                                    }
                                }
                            }
                            else
                            {
                                if (playerMap[PlayerPoint.X + i][PlayerPoint.Y + l] != 0)
                                {
                                    if (gameMap[PlayerPoint.X + i][PlayerPoint.Y + l + 1] != 0)
                                    {
                                        isTouching = true;
                                    }
                                }
                            }
                        }

                        if (objectTypes[Tetromino_id][Tetromino_rotation][i][l] != 0)
                        {
                            if (gameMap[PlayerPoint.X + i][PlayerPoint.Y + l + 1] != 0)
                            {
                                isTouching = true;
                            }
                        }
                    }
                }

                if (isTouching)
                {
                    Debug.WriteLine($"{DateTime.Now} playerobject is touching");
                    if (PlayerPoint.Y < 2)
                    {
                        scoreReset();
                        playerGridWhiten();
                        gameGridWhiten();
                        isTouching = false;
                        Debug.WriteLine($"{DateTime.Now} playerobject is no longer touching");
                    }
                    else
                    {
                        for (int i = 0; i < 10; i++)
                        {
                            for (int l = 0; l < 20; l++)
                            {
                                if (playerMap[i][l] != 0)
                                {
                                    gameMap[i][l] = playerMap[i][l];
                                }
                            }
                        }
                        isTouching = false;
                        game_newTetromino();
                        Debug.WriteLine($"{DateTime.Now} playerobject is no longer touching");
                    }
                }
            }
        }

        private void game_newTetromino()
        {
            PlayerPoint = new Point(4 - (4 - TetrominoPadding_left(Tetromino_next, 1) - TetrominoPadding_Right(Tetromino_next, 1))/2, 0);
            Random random = new Random();
            Tetromino_rotation = 1;
            Tetromino_id = Tetromino_next;
            Tetromino_next = random.Next(0, 6);
            while (Tetromino_next == Tetromino_id)
            {
                Tetromino_next = random.Next(0, 6);
            }

            Tetromino_Right = TetrominoPadding_Right(Tetromino_id, Tetromino_rotation);
            Tetromino_Left = TetrominoPadding_left(Tetromino_id, Tetromino_rotation);
            Tetromino_Bottom = TetrominoPadding_Bottom(Tetromino_id, Tetromino_rotation);
        }

        //StatsEdit
        private void scoreReset()
        {
            Score = 0;
            Lines = 0;

            Debug.WriteLine($"{DateTime.Now} - score reset");
        }
        private void textUpdate()
        {
            lbl_Score.Text = "";
            for (int i = 0; i < 6 - Score.ToString().Length; i++)
            {
                lbl_Score.Text += "0";
            }
            lbl_Score.Text += $"{Score}";

            //aktualizování textu řady
            lbl_Lines.Text = "";
            for (int i = 0; i < 3 - Lines.ToString().Length; i++)
            {
                lbl_Lines.Text += "0";
            }
            lbl_Lines.Text += $"{Lines}";

        }

        //unused void for debugging
        void DrawPlayerGrid(PaintEventArgs e)
        {
            for (int i = 0; i < gameSize.Y; i++)
            {
                for (int l = 0; l < gameSize.X; l++)
                {
                    switch (playerMap[l][i])
                    {
                        case 1:
                            rectangleBrush = Brushes.Cyan;
                            break;
                        case 2:
                            rectangleBrush = Brushes.Blue;
                            break;
                        case 3:
                            rectangleBrush = Brushes.Orange;
                            break;
                        case 4:
                            rectangleBrush = Brushes.Yellow;
                            break;
                        case 5:
                            rectangleBrush = Brushes.Green;
                            break;
                        case 6:
                            rectangleBrush = Brushes.Purple;
                            break;
                        case 7:
                            rectangleBrush = Brushes.Red;
                            break;
                        default:
                            rectangleBrush = Brushes.White;
                            break;
                    }
                    e.Graphics.FillRectangle(rectangleBrush, l * rectangleSize.X + 1, i * rectangleSize.Y + 1, rectangleSize.X - 2, rectangleSize.Y - 2);
                }
            }
        }

        //gridWhiten
        private void playerGridWhiten()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int l = 0; l < 20; l++)
                {
                    playerMap[i][l] = 0;
                }
            }
        }

        private void gameGridWhiten()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int l = 0; l < 20; l++)
                {
                    gameMap[i][l] = 0;
                }
            }
        }

        //LineEditor
        private void game_lineChecker()
        {
            List<int> ToEraseList = new List<int>();
            List<int> ToMoveList = new List<int>();

            for (int i = 19; i >= 0; i--)
            {
                int FullCellsAmount = 0;

                for (int l = 0; l < 10; l++)
                {
                    if(gameMap[l][i] != 0)
                    {
                        FullCellsAmount++;
                    }
                }

                if(FullCellsAmount == 10)
                {
                    ToEraseList.Add(i);
                    FullCellsAmount = 0;
                }
                else if (FullCellsAmount > 0 && i != 19)
                {
                    bool canAdd = true;
                    for (int s = 0; s < 10; s++)
                    {
                        if (gameMap[s][i+1] != 0)
                        {
                            canAdd = false;
                        }
                    }
                    if (canAdd)
                    {
                        ToMoveList.Add(i);
                        FullCellsAmount = 0;
                    }
                }
            }

            if(ToEraseList.Count > 0)
            {
                Score += (100 + (100 * ToEraseList.Count)) * (Level + 1);
                for(int i = 0; i < ToEraseList.Count; i++)
                {
                    game_lineRemover(ToEraseList[i]);
                }
                Lines++;
                ToEraseList.Clear();
            }
            if(ToMoveList.Count > 0)
            {
                for (int i = 0; i < ToMoveList.Count; i++)
                {
                    game_lineRespositioner(ToMoveList[i]);
                }
                ToMoveList.Clear();
            }
        }
        private void game_lineRemover(int Line)
        {
            for (int i = 0; i < 10; i++)
            {
                gameMap[i][Line] = 0;
            }
        }

        private void pb_next_Paint(object sender, PaintEventArgs e)
        {
            for (int i = 0; i < 4; i++)
            {
                for (int l = 0; l < 4; l++)
                {
                    switch (objectTypes[Tetromino_next][1][l][i])
                    {
                        case 1:
                            rectangleBrush = Brushes.Cyan;
                            break;
                        case 2:
                            rectangleBrush = Brushes.Blue;
                            break;
                        case 3:
                            rectangleBrush = Brushes.Orange;
                            break;
                        case 4:
                            rectangleBrush = Brushes.Yellow;
                            break;
                        case 5:
                            rectangleBrush = Brushes.Green;
                            break;
                        case 6:
                            rectangleBrush = Brushes.Purple;
                            break;
                        case 7:
                            rectangleBrush = Brushes.Red;
                            break;
                        default:
                            rectangleBrush = Brushes.White;
                            break;
                    }
                    e.Graphics.FillRectangle(rectangleBrush, l * rectangleSize.X + 1, i * rectangleSize.Y + 1, rectangleSize.X - 2, rectangleSize.Y - 2);
                }
            }
        }

        private void game_lineRespositioner(int Line)
        {
            for (int i = 0; i < 10; i++)
            {
                int toMove;
                toMove = gameMap[i][Line];
                gameMap[i][Line + 1] = toMove;
                gameMap[i][Line] = 0;
            }
        }

        private int NextRotation (int presentRotation)
        {
            int value = presentRotation;
            return value+1 > 3 ? 0 : presentRotation + 1;
        }

        private int TetrominoPadding_left(int id, int rotation)
        {
            //proměnná, možství volných sloupců z levé strany
            int amount = 0;
            //výpočet
            for (int s = 0; s< 4; s++) //sloupce
            {
                int colls = 0; //čtverce
                for (int r = 0; r< 4; r++)
                {
                    if (colls <= r)
                    {
                        if (objectTypes[id][rotation][s][r] == 0)
                        {
                            colls++;
                        }
                        else
                        {
                            colls = 0;
                            s = 3;
                        }
                        if (colls > 3)
                        {
                            amount++;
                            colls = 0;
                        }
                    }
                }
            }
            return amount;
        }
        private int TetrominoPadding_Right(int id, int rotation)
        {
            //proměnná, možství volných sloupců z pravé strany
            int amount = 0;
            //výpočet
            for (int s = 3; s >= 0; s--)  //sloupce
            {
                int colls = 0; //ctverce
                for (int r = 0; r < 4; r++) //radky
                {
                    if (colls <= r) //streak 
                    {
                        if (objectTypes[id][rotation][s][r] == 0)
                        {
                            colls++;
                        }
                        else
                        {
                            colls = 0;
                            s = 0;
                        }
                        if (colls > 3)
                        {
                            amount++;
                            colls = 0;
                        }
                    }
                }
            }
            return amount;
        }
        private int TetrominoPadding_Bottom(int id, int rotation)
        {
            //proměnná, možství volných sloupců ze spodní strany
            int amount = 0;
            //výpočet
            for (int r = 3; r >= 0; r--) // radky
            {
                int colls = 0;
                for (int s = 0; s < 4; s++) //sloupce
                {
                    if (colls <= s)
                    {
                        if (objectTypes[id][rotation][s][r] == 0)
                        {
                            colls++;
                        }
                        else
                        {
                            colls = 0;
                            r = 0;
                        }
                        if (colls > 3)
                        {
                            amount++;
                            colls = 0;
                        }
                    }
                }
            }
            return amount;
        }
    }
}
