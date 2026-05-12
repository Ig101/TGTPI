using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TGTPI.Engine;

namespace TGTPI
{
    struct TileInfo
    {
        string name;
        Color color;
        bool allowed;

        public string Name { get { return name; } }
        public Color Color { get { return color; } }
        public bool Allowed { get { return allowed; } }

        public TileInfo (string name, Color color, bool allowed)
        {
            this.allowed = allowed;
            this.name = name;
            this.color = color;
        }
    }

    class DrawTileElement: HudElement
    {
        Hashtable tilesNatives;
        Mission tempMission;
        TileInfo[,] tileSet;
        TileInfo tileBrush;
        int brushSize;
        Rectangle[] armyPositions;

        Point mousePosition;
        bool mousePressed;

        //RenderTarget2D screenForDraw;

        public bool MousePressed { get { return mousePressed; } }
        public Point MousePosition { get { return mousePosition; } }
        public Mission TempMission { get { return tempMission; } set { tempMission = value; } }
        public TileInfo[,] TileSet { get { return tileSet; } }
        public TileInfo TileBrush { get { return tileBrush; } }
        public int BrushSize { get { return brushSize; } set { brushSize = value; } }
        public Point CellSide { get { return new Point(Width/tileSet.GetLength(0),Height/tileSet.GetLength(1)); } }

        public DrawTileElement (string name,int x, int y, int width, int height, bool ignoreAnimation, bool ignoreBackAnimation):
            base(name,x,y,width,height,false, ignoreAnimation, ignoreBackAnimation)
        {
            tilesNatives = new Hashtable();
            tilesNatives.Add("grass", Color.LimeGreen);
            tilesNatives.Add("forest", Color.DarkGreen);
            tilesNatives.Add("magic", Color.DarkViolet);
            tilesNatives.Add("ruins", Color.DarkSlateBlue);
            tilesNatives.Add("shallow", Color.LightBlue);
            tilesNatives.Add("river", Color.Blue);
            tilesNatives.Add("hill", Color.Gray);
            tilesNatives.Add("ground", new Color(222, 205, 161));
            tilesNatives.Add("forge", new Color(126,51, 46));
            tilesNatives.Add("forge_ceil", new Color(126, 51, 46));
        }

        public void SetBrushFromName (string name)
        {
            this.tileBrush = new TileInfo(name, (Color)tilesNatives[name], true);
        }

        public void UpdateElementForNewMission (Mission mission)
        {
            this.tempMission = mission;
            tileSet = new TileInfo[mission.TileSet.GetLength(0),mission.TileSet.GetLength(1)];
            for(int x = 0; x<mission.TileSet.GetLength(0);x++)
            {
                for(int y = 0; y<mission.TileSet.GetLength(1);y++)
                {
                    if(mission.TileSet[x,y] == "nothing")
                    {
                        tileSet[x, y] = new TileInfo("grass", (Color)tilesNatives["grass"], true);
                    }
                    else
                    {
                        tileSet[x, y] = new TileInfo(mission.TileSet[x, y], (Color)tilesNatives[mission.TileSet[x, y]], false);
                    }
                }
            }
            tileBrush = new TileInfo("grass", (Color)tilesNatives["grass"], true);
            brushSize = 0;
            armyPositions = new Rectangle[mission.ArmyPositions.Length];
            for(int i = 0; i<armyPositions.Length;i++)
            {
                armyPositions[i] = new Rectangle(mission.ArmyPositions[i].X * CellSide.X, mission.ArmyPositions[i].Y * CellSide.Y,
                    mission.ArmyPositions[i].Width * CellSide.X, mission.ArmyPositions[i].Height * CellSide.Y);
            }
        }

        public override void PassiveUpdate(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            bool mouse = state.LeftButtonState && state.MousePosition.X > 480 && state.MousePosition.X < 2000 &&
                state.MousePosition.Y > 40 && state.MousePosition.Y < 1560;
            if(((MissionInfoElement)mode.Elements[mode.Elements.Length-1]).TempMission.Name == "draw_tutorial")
            {
                //480,40,1520,1520
                LabelElement label = ((LabelElement)mode.Elements[mode.Elements.Length - 2]);
                switch(label.Text)
                {
                    case "draw_tutorial_message_choise":
                        if(brushSize==2 && tileBrush.Name == "ruins")
                        {
                            label.Text = "draw_tutorial_message_draw";
                        }
                        break;
                    case "draw_tutorial_message_draw":
                        if(mouse)
                        {
                            label.Text = "draw_tutorial_message_toBattle";
                            mode.Elements[4].Visible = true;
                        }
                        break;
                }
                mode.Elements[mode.Elements.Length - 2].Visible = !mouse;
                mode.Elements[mode.Elements.Length - 3].Visible = !mouse;
                mode.Elements[mode.Elements.Length - 4].Visible = !mouse;
            }
            if (((MissionInfoElement)mode.Elements[mode.Elements.Length - 1]).TempMission.Name == "real_tutorial")
            {
                mode.Elements[mode.Elements.Length - 2].Visible = !mouse;
                mode.Elements[mode.Elements.Length - 3].Visible = !mouse;
                mode.Elements[mode.Elements.Length - 4].Visible = !mouse;
            }
            mousePosition = new Point(-400, -400);
            mousePressed = false;
        }

        public override void Update(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            Point realPosition = this.TransformPointToElementCoords(state.MousePosition);
            if(realPosition.X>=0 && realPosition.X<=Width && realPosition.Y>=0 && realPosition.Y<=Height)
            {
                this.mousePosition = realPosition;
                this.mousePressed = state.LeftButtonState;
                Point pos = new Point(mousePosition.X / CellSide.X, mousePosition.Y / CellSide.Y);
                if (mousePressed)
                {
                    for (int x = pos.X - brushSize; x <= pos.X + brushSize; x++)
                    {
                        for (int y = pos.Y - brushSize; y <= pos.Y + brushSize; y++)
                        {
                            if (x >= 0 && y>=0 && x<tileSet.GetLength(0) && y<tileSet.GetLength(1) &&
                                tileSet[x,y].Allowed && Math.Sqrt((x - pos.X) * (x - pos.X) + (y - pos.Y) * (y - pos.Y)) <= brushSize)
                            {
                                tileSet[x, y] = new TileInfo(tileBrush.Name, tileBrush.Color, true);
                            }
                        }
                    }
                }
            }
            ArrowsMechanicsIgnore(mode, state);
        }

        public override void Draw(Game1 game, Matrix animation, Color fonColor)
        {
        /*    if(screenForDraw!=null)
            {
                game.DrawSprite(screenForDraw, new Rectangle(X + Width / 2, Y + Height / 2, Width, Height), 
                    fonColor, 0, SpriteEffects.None, 0);
            }*/
            game.GraphicsDevice.Clear(Color.Black);
            Point pos = new Point(mousePosition.X / CellSide.X, mousePosition.Y / CellSide.Y);
            for (int x = 0; x < tileSet.GetLength(0); x++)
            {
                for (int y = 0; y < tileSet.GetLength(1); y++)
                {
                    Color c = new Color(tileSet[x, y].Color.R*fonColor.R/255,tileSet[x,y].Color.G*fonColor.G/255,
                        tileSet[x,y].Color.B*fonColor.B/255,tileSet[x,y].Color.A*fonColor.A/255);
                    if (!tileSet[x, y].Allowed)
                    {
                        c.R = (byte)(Math.Min(255, c.R * 0.3f));
                        c.G = (byte)(Math.Min(255, c.G * 0.3f));
                        c.B = (byte)(Math.Min(255, c.B * 0.3f));
                    }
                    else if (Math.Sqrt((x - pos.X) * (x - pos.X) + (y - pos.Y) * (y - pos.Y)) <= brushSize)
                    {
                        if (mousePressed)
                        {
                            c.R = (byte)(Math.Min(255, c.R * 0.7f));
                            c.G = (byte)(Math.Min(255, c.G * 0.7f));
                            c.B = (byte)(Math.Min(255, c.B * 0.7f));
                        }
                        else
                        {
                            c = new Color(fonColor.R,fonColor.G,0,fonColor.A);
                        }
                    }
                    game.DrawSprite("pattern", new Rectangle(X+x * CellSide.X, Y+y * CellSide.Y, CellSide.X, CellSide.Y),
                        new Rectangle(0, 0, 8, 8), c, 0, Vector2.Zero, SpriteEffects.None, 0);
                }
            }
            for (int i = 0; i < armyPositions.Length; i++)
            {
                game.DrawSprite("pattern", new Rectangle(X+armyPositions[i].X,Y+armyPositions[i].Y,
                    armyPositions[i].Width,armyPositions[i].Height), new Rectangle(0, 0, 8, 8),
                    Color.Multiply(tempMission.FirstPlayerColor,0.2f*fonColor.R/255),
                    0, Vector2.Zero, SpriteEffects.None, 0);
            }
            for (int x = 1; x < tileSet.GetLength(0); x++)
            {
                game.DrawSprite("pattern", new Rectangle(X+x * CellSide.X -2, Y, 4, Height),
                    new Rectangle(0, 0, 8, 8), Color.Black, 0, Vector2.Zero, SpriteEffects.None, 0);
            }
            for (int y = 1; y < tileSet.GetLength(1); y++)
            {
                game.DrawSprite("pattern", new Rectangle(X, Y+y * CellSide.Y - 2, Width, 4),
                    new Rectangle(0, 0, 8, 8), Color.Black, 0, Vector2.Zero, SpriteEffects.None, 0);
            }
        }

        public override void DrawPreActionsUpdate(Game1 game, Microsoft.Xna.Framework.Color fonColor)
        {
           /* if(screenForDraw==null)
            {
                screenForDraw = new RenderTarget2D(game.GraphicsDevice, Width, Height);
            }
            game.GraphicsDevice.SetRenderTarget(screenForDraw);
            game.GraphicsDevice.Clear(Color.Black);
            game.BeginDrawingNoScale(SpriteSortMode.Immediate, null);
            Point pos = new Point(mousePosition.X / CellSide.X, mousePosition.Y / CellSide.Y);
            for (int x = 0; x < tileSet.GetLength(0); x++)
            {
                for (int y = 0; y < tileSet.GetLength(1); y++)
                {
                    Color c = tileSet[x, y].Color;
                    if(!tileSet[x,y].Allowed)
                    {
                        c.R = (byte)(Math.Min(255, c.R * 0.3f));
                        c.G = (byte)(Math.Min(255, c.G * 0.3f));
                        c.B = (byte)(Math.Min(255, c.B * 0.3f));
                    }
                    else if(Math.Sqrt((x-pos.X)*(x-pos.X)+(y-pos.Y)*(y-pos.Y))<=brushSize)
                    {
                        if(mousePressed)
                        {
                            c.R = (byte)(Math.Min(255, c.R * 0.7f));
                            c.G = (byte)(Math.Min(255, c.G * 0.7f));
                            c.B = (byte)(Math.Min(255, c.B * 0.7f));
                        }
                        else
                        {
                            c = Color.Yellow;
                        }
                    }
                    game.DrawSprite("pattern", new Rectangle(x * CellSide.X, y * CellSide.Y, CellSide.X, CellSide.Y),
                        new Rectangle(0, 0, 8, 8), c, 0, Vector2.Zero, SpriteEffects.None, 0);
                }
            }
            for (int i = 0; i < armyPositions.Length;i++ )
            {
                game.DrawSprite("pattern", armyPositions[i], new Rectangle(0, 0, 8, 8), 
                    new Color(new Vector4(tempMission.FirstPlayerColor.ToVector3()*0.2f, 0.2f)),
                    0,Vector2.Zero, SpriteEffects.None, 0);
            }
                for (int x = 1; x < tileSet.GetLength(0); x++)
                {
                    game.DrawSprite("pattern", new Rectangle(x * CellSide.X - 2, 0, 4, Height),
                        new Rectangle(0, 0, 8, 8), Color.Black, 0, Vector2.Zero, SpriteEffects.None, 0);
                }
            for (int y = 1; y < tileSet.GetLength(1);y++ )
            {
                game.DrawSprite("pattern", new Rectangle(0, y*CellSide.Y-2, Width, 4),
                    new Rectangle(0, 0, 8, 8), Color.Black, 0, Vector2.Zero, SpriteEffects.None, 0);
            }
            game.EndDrawing();
            game.GraphicsDevice.SetRenderTarget(null);*/
        }

        public override string ToString()
        {
            return "DrawTile";
        }
    }
}
