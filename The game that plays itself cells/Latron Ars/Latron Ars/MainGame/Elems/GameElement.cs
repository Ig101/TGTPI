using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TGTPI.Engine;

namespace TGTPI
{
    class GameElement:HudElement
    {
        public delegate void WinLooseAction(Game1 game, Mode mode, GameElement element, Winner winner);

        const float defaultZoom = 0.6f;
        WinLooseAction actionOnWin;

        Random r;

        Scene scene;
        Player player;

        float blurLevel = 0;
        float cameraX;
        float cameraY;
        float zoom;
        bool showAll;
        Point chosenTile = new Point(-1,-1);
        bool tileAccess;
        bool healthBars;
        bool postprocessing = true;
        
        bool beforeStart;
        bool beforeSuspend;
        bool endGame;
        float animation;
        float speed = 1f;

        bool HealthBars { get { return healthBars; } set { healthBars = value; } }
        public bool TileAccess { get { return tileAccess; } set { tileAccess = value; } }
       public  float Zoom { get { return zoom; } set { zoom = value < 0.4f ? 0.4f : value > 1f ? 1f : value; } }
        float CameraX { get { return cameraX; } /*set 
        { cameraX = value < 200 ? 200 : value > scene.Tiles.GetLength(0)*Scene.tileSize - 3500 ? 
            scene.Tiles.GetLength(0)*Scene.tileSize - 3500 : value; }*/ }
        float CameraY {get{return cameraY;} /*set
        { cameraY = value < 200 ? 200 : value > scene.Tiles.GetLength(1)*Scene.tileSize - 3500 ? 
            scene.Tiles.GetLength(1)*Scene.tileSize - 3500 : value; }*/ }

        RenderTarget2D screenForDraw;

        public bool PostProcessing { get { return postprocessing; } set { postprocessing = value; } }
        public float BlurLevel { get { return blurLevel; } }
        public Point ChosenTile { get { return chosenTile; } set { chosenTile = value; } }
        public WinLooseAction ActionOnWin { get { return actionOnWin; } }
        public Scene Scene { get { return scene; } set { scene = value; } }
        public Player Player { get { return player; } set { player = value; } }

        public void SetCameraPosition (float x, float y)
        {
            if(scene.RealCameraPositionX == cameraX && scene.RealCameraPositionY == cameraY &&
                x-y>-(scene.Tiles.GetLength(0)+scene.Tiles.GetLength(1))/2.3f*Scene.tileSize &&
               x - y < (scene.Tiles.GetLength(0) + scene.Tiles.GetLength(1))/2.3f*Scene.tileSize &&
                x + y > 180 &&
                x + y < (scene.Tiles.GetLength(0) + scene.Tiles.GetLength(1))/2.5f*Scene.tileSize)
            {
                cameraX = x;
                cameraY = y;
                scene.RealCameraPositionX = x;
                scene.RealCameraPositionY = y;
            }

        }

        public GameElement (string name, bool ignored, bool ignoreAnimation, bool ignoreBackAnimation, bool showAll):
            base (name,-3000,-3000,12000,12000,ignored, ignoreAnimation, ignoreBackAnimation)
        {
            this.showAll = showAll;
        }

        public GameElement(string name, int x, int y, int width, int height,
            bool ignored, bool ignoreAnimation, bool ignoreBackAnimation, bool showAll) :
            base(name, x, y, width, height, ignored, ignoreAnimation, ignoreBackAnimation)
        {
            this.showAll = showAll;
        }
        //
        public static void UpdateAfterTimer (object[] objs)
        {
            GameElement gameElem = (GameElement)objs[0];
            MissionInfoElement mission = (MissionInfoElement)objs[1];
            gameElem.Scene.RealCameraPositionX = (mission.TempMission.ArmyPositions[0].Center.X * 0.33f) * Scene.tileSize;
            gameElem.Scene.RealCameraPositionY = (mission.TempMission.ArmyPositions[0].Center.Y * 0.66f) * Scene.tileSize;
            gameElem.Scene.RealZoom = defaultZoom;
        }

        public void UpdateElementForFirstUsing(Game1 game, MissionInfoElement mission, string[,] tileSet, Random r, WinLooseAction actionOnWin)
        {
            Scene scene = mission.TempMission.SceneCreator(mission.TempMission, game.Natives,
                mission.FirstPlayerReserves, mission.PlayerRace.ToString(),
                tileSet, mission.TempMission.SecondPlayerConfig, mission.TempMission.FirstPlayerArmySize,
                mission.TempMission.FirstPlayerLimit, mission.TempMission.FirstPlayerGenes, mission.TempMission.FirstPlayerColor, r);
            game.LoadTexturePack(scene.FirstPlayer.Race);
            if(scene.FirstPlayer.Race!=scene.SecondPlayer.Race)game.LoadTexturePack(scene.SecondPlayer.Race);
            for (int i = 3; i < 5; i++)
            {
                if (scene.FirstPlayer.Reserve[i] != null)
                {
                    game.LoadTexturePack(scene.FirstPlayer.Reserve[i].Name);
                }
                if (scene.SecondPlayer.Reserve[i] != null)
                {
                    if ((scene.FirstPlayer.Reserve[3] == null || scene.SecondPlayer.Reserve[i].Name != scene.FirstPlayer.Reserve[3].Name) &&
                        (scene.FirstPlayer.Reserve[4] == null || scene.SecondPlayer.Reserve[i].Name != scene.FirstPlayer.Reserve[4].Name))
                        game.LoadTexturePack(scene.SecondPlayer.Reserve[i].Name);
                }
            }
            game.LoadTexturePack("tiles");
            //
            if(screenForDraw!=null && postprocessing)
            {
                screenForDraw.Dispose();
                screenForDraw = null;
            }
            this.scene = scene;
            this.player = scene.FirstPlayer;
            this.zoom = 0.2f;
            scene.RealZoom = 0.2f;
            this.actionOnWin = actionOnWin;
            SetCameraPosition((mission.TempMission.ArmyPositions[0].X + mission.TempMission.ArmyPositions[0].Width / 2) * Scene.tileSize,
            (mission.TempMission.ArmyPositions[0].Y + mission.TempMission.ArmyPositions[0].Height / 2) * Scene.tileSize);
            this.r = r;
         //   scene.RealCameraPositionX = (mission.TempMission.ArmyPositions[0].Center.X * 0.33f) * Scene.tileSize;
         //   scene.RealCameraPositionY = (mission.TempMission.ArmyPositions[0].Center.Y * 0.66f) * Scene.tileSize;
            cameraX = 8 * Scene.tileSize;
            cameraY = 8 * Scene.tileSize;
            scene.RealCameraPositionX=cameraX;
            scene.RealCameraPositionY = cameraY;
            if (scene.FirstLord.SuspendThinking)
            {
                beforeSuspend = false;
            }
            else
            {
                beforeSuspend = true;
                scene.FirstLord.SuspendThinking = true;
                scene.SecondLord.SuspendThinking = true;
            }
            scene.FirstLord.BeforeStart = false;
            scene.SecondLord.BeforeStart = false;
            beforeStart = true;
            endGame = false;
            animation = 1.3f;
            speed = 1f;
            //showAll = true;
            scene.Timers.Add(new Timer(1.2f, UpdateAfterTimer, new object[] { this, mission }));
        }

        public void ChangeHudIcons (Game1 game, Mode mode)
        {
            for (int i = 0; i < player.Reserve.Length; i++)
            {
                if (player.Reserve[i] == null)
                {
                    ((GameButtonElement)mode.Elements[4 + i]).Visible = false;
                    ((LabelElement)mode.Elements[10 + i]).Visible = false;
                }
                else
                {
                    ((GameButtonElement)mode.Elements[4 + i]).SpriteName = "icon_" + player.Reserve[i].Name;
                    ((GameButtonElement)mode.Elements[4 + i]).Visible = true;
                    ((LabelElement)mode.Elements[10 + i]).Visible = true;
                }
            }
        }

        public void UpdateHudInfo (Game1 game, Mode mode)
        {
            int shift = 0;
            if(beforeStart)
            {
                //1.2f
                shift = (int)(this.animation * 1200);
            }
            else if (endGame)
            {
                //0.3f
                shift = (int)((0.6f - this.animation) * 1200);
            }
            //1320 l
            //-120 u
            //10 u
            //1390 l
            //1390 l
            //1390 l
            //1390 l
            //1390 l
            //30 u
            //1507 l
            //1507 l
            //1507 l
            //1507 l
            //1507 l
            mode.Elements[1].Y = 1320 + shift;
            mode.Elements[2].Y = -120 - shift;
            mode.Elements[3].Y = 10 - shift;
            mode.Elements[4].Y = 1390 + shift;
            mode.Elements[5].Y = 1390 + shift;
            mode.Elements[6].Y = 1390 + shift;
            mode.Elements[7].Y = 1390 + shift;
            mode.Elements[8].Y = 1390 + shift;
            mode.Elements[9].Y = 30 - shift;
            mode.Elements[10].Y = 1507 + shift;
            mode.Elements[11].Y = 1507 + shift;
            mode.Elements[12].Y = 1507 + shift;
            mode.Elements[13].Y = 1507 + shift;
            mode.Elements[14].Y = 1507 + shift;
            ((LabelElement)mode.Elements[9]).Text = player.Warlord.Squads.Count + "/" + player.Limit;
            for (int i = 0; i < player.Reserve.Length; i++)
            {
                if(player.Reserve[i]!=null)
                {
                    ((LabelElement)mode.Elements[10 + i]).Text = player.Reserve[i].Number.ToString();
                    ((GameButtonElement)mode.Elements[4+ i]).Ignored = beforeStart || endGame || player.Reserve[i].Number <= 0;
                    
                }
            }
        }
        //
        static void VictoryOrDefeatTimer (object[] objs)
        {
            Game1 game = (Game1)objs[0];
            Mode mode = (Mode)objs[1];
            GameElement element = (GameElement)objs[2];
            Winner winner = (Winner)objs[3];
            element.actionOnWin(game, mode, element, winner);
        }

        public override void PassiveUpdate(Game1 game, Mode mode, ControlsState state, ControlsState prevState, 
            float milliseconds)
        {
            //milliseconds *= speed;
            mode.CursorEnabled = chosenTile.X < 0;
            if(animation > 0)
            {
                animation -= milliseconds * 0.001f;
                if(animation<0)
                {
                    animation = 0;
                }
            }
            if(scene!=null)
            {
                scene.Update(milliseconds * speed);
                scene.UpdateParticles(milliseconds*speed, (int)cameraX, (int)cameraY, zoom, game.OuterSprites);
                bool noReserves = true;
                for (int i = 0; i < 5;i++ )
                {
                    if(!(noReserves = noReserves && !(scene.FirstPlayer.Reserve[i] != null && scene.FirstPlayer.Reserve[i].Number > 0)))
                    {
                        break;
                    }
                }
                if (game.SpeedUp>1f && scene.Messages.Count == 0 && !beforeStart)
                {
                    speed += milliseconds / 200;
                    if (speed > game.SpeedUp) speed = game.SpeedUp;
                }
                else
                {
                    speed -= milliseconds / 200;
                    if (speed < 1) speed = 1;
                }
                if (endGame) speed = 1;
                while (scene.SoundsQueue.Count > 0)
                {
                    SoundInfo info = scene.SoundsQueue.Pop();
                    if (!this.Ignored)
                    {
                        float volume = 0;
                        float angle = 0;
                        //Calculation
                        volume = zoom * info.Level;
                        int xPlace = (int)(((info.X - info.Y) * Scene.tileSize - CameraX + CameraY) * zoom);
                        int yPlace = (int)(((info.X + info.Y + 2) * 0.454f * Scene.tileSize - info.Z*3 - CameraY - CameraX) * zoom);
                        float distance = Misc.DistanceBetween(xPlace, yPlace, 0, 0);
                        volume *= Math.Max(1, (1800 - distance) / 1000f);
                        angle = xPlace / 1800f;
                        //
                        if (volume>0) game.PlaySound(info.Name, volume, angle);
                    }
                }
                if (scene.Winner != Winner.No && !endGame)
                {
                    scene.RemoveAllWarlords();
                    endGame = true;
                    animation = 0.5f;
                    scene.RealCameraPositionX = 8 * Scene.tileSize;
                    scene.RealCameraPositionY = 8 * Scene.tileSize;
                    scene.RealZoom = 0.2f;
                    scene.Timers.Add(new Timer(0.3f, VictoryOrDefeatTimer, new object[] { game, mode, this, scene.Winner }));
                    //actionOnWin(game, mode, this, scene.Winner);
                }
                if(beforeStart && zoom == defaultZoom )
                {
                    beforeStart = false;
                    if(beforeSuspend)
                    {
                        scene.FirstLord.SuspendThinking = false;
                        scene.SecondLord.SuspendThinking = false;
                    }
                }
            }
            if (!this.Ignored)
            {
                UpdateHudInfo(game, mode);
                if(state.KeysState[1])
                {
                    ((ButtonElement)mode.Elements[3]).Pressed = true;
                }
                if (!state.KeysState[1] && prevState.KeysState[1])
                {
                    string menuName = mode.Name + "_context_menu";
                    game.GoToMode(menuName);
                }
                if (state.KeysState[2] || state.MousePosition.X < 10+game.ScreenBounds.X || state.KeysState[14])
                {
                    SetCameraPosition(CameraX - 0.6f / zoom * milliseconds, CameraY + 0.6f / zoom * milliseconds);
                }
                if (state.KeysState[3] || state.MousePosition.X > game.ScreenBounds.Right - 10 || state.KeysState[15])
                {
                    SetCameraPosition(CameraX + 0.6f / zoom * milliseconds, CameraY - 0.6f / zoom * milliseconds);
                }
                if (state.KeysState[4] || state.MousePosition.Y < 10 + game.ScreenBounds.Y || state.KeysState[16])
                {
                    SetCameraPosition(CameraX - 1 / zoom * milliseconds, CameraY - 1 / zoom * milliseconds);
                }
                if (state.KeysState[5] || state.MousePosition.Y > game.ScreenBounds.Bottom - 10 || state.KeysState[17])
                {
                    SetCameraPosition(CameraX + 1 / zoom * milliseconds, CameraY + 1 / zoom * milliseconds);
                }
                if (scene.RealZoom == Zoom && Zoom >=0.4f)
                {
                    if (state.KeysState[6]) Zoom -= 0.002f * milliseconds;
                    else if (state.KeysState[7]) Zoom += 0.002f * milliseconds;
                    else
                    {
                        Zoom += (state.WheelState - prevState.WheelState) / 1000f;
                    }
                    scene.RealZoom = Zoom;
                }
                else
                {
                    if(Math.Abs(scene.RealZoom-Zoom)<=0.0014f*milliseconds)
                    {
                        zoom = scene.RealZoom;
                    }
                    else if (Zoom > scene.RealZoom)
                    {
                        zoom -= (endGame?0.0007f:0.0012f) * milliseconds;
                    }
                    else
                    {
                        zoom += 0.0012f * milliseconds;
                    }
                }
                if(Misc.DistanceBetween(cameraX,cameraY,scene.RealCameraPositionX,scene.RealCameraPositionY)<=milliseconds*4)
                {
                    cameraX = scene.RealCameraPositionX;
                    cameraY = scene.RealCameraPositionY;
                }
                else
                {
                    float angle = (float)Math.Atan2((scene.RealCameraPositionY - cameraY), (scene.RealCameraPositionX - cameraX));
                    cameraX += (float)(milliseconds*3 * Math.Cos(angle));
                    cameraY += (float)(milliseconds*3 * Math.Sin(angle));
                }
                healthBars = zoom >= 0.8f && game.HealthBars;
                if(!state.LeftButtonState)
                {
                    if (prevState.KeysState[9] && !state.KeysState[9] && chosenTile.X>=0)
                    {
                        ((GameButtonElement)mode.Elements[4]).Action(game, mode, ((GameButtonElement)mode.Elements[4]), 
                            new Vector2(state.MousePosition.X, state.MousePosition.Y));
                        ((GameButtonElement)mode.Elements[4]).Pressed = false;
                    }
                    if (prevState.KeysState[10] && !state.KeysState[10] && chosenTile.X >= 0)
                    {
                        ((GameButtonElement)mode.Elements[5]).Action(game, mode, ((GameButtonElement)mode.Elements[5]),
                            new Vector2(state.MousePosition.X, state.MousePosition.Y));
                        ((GameButtonElement)mode.Elements[5]).Pressed = false;
                    }
                    if (prevState.KeysState[11] && !state.KeysState[11] && chosenTile.X >= 0)
                    {
                        ((GameButtonElement)mode.Elements[6]).Action(game, mode, ((GameButtonElement)mode.Elements[6]),
                            new Vector2(state.MousePosition.X, state.MousePosition.Y));
                        ((GameButtonElement)mode.Elements[6]).Pressed = false;
                    }
                    if (prevState.KeysState[12] && !state.KeysState[12] && chosenTile.X >= 0)
                    {
                        ((GameButtonElement)mode.Elements[7]).Action(game, mode, ((GameButtonElement)mode.Elements[7]),
                            new Vector2(state.MousePosition.X, state.MousePosition.Y));
                        ((GameButtonElement)mode.Elements[7]).Pressed = false;
                    }
                    if (prevState.KeysState[13] && !state.KeysState[13] && chosenTile.X >= 0)
                    {
                        ((GameButtonElement)mode.Elements[8]).Action(game, mode, ((GameButtonElement)mode.Elements[8]),
                            new Vector2(state.MousePosition.X, state.MousePosition.Y));
                        ((GameButtonElement)mode.Elements[8]).Pressed = false;
                    }
                    if (state.KeysState[9] && !((GameButtonElement)mode.Elements[4]).Ignored && ((GameButtonElement)mode.Elements[4]).Visible)
                    {
                        ((GameButtonElement)mode.Elements[4]).Pressed = true;
                    }
                    else if (state.KeysState[10] && !((GameButtonElement)mode.Elements[5]).Ignored && ((GameButtonElement)mode.Elements[5]).Visible)
                    {
                        ((GameButtonElement)mode.Elements[5]).Pressed = true;
                    }
                    else if (state.KeysState[11] && !((GameButtonElement)mode.Elements[6]).Ignored && ((GameButtonElement)mode.Elements[6]).Visible)
                    {
                        ((GameButtonElement)mode.Elements[6]).Pressed = true;
                    }
                    else if (state.KeysState[12] && !((GameButtonElement)mode.Elements[7]).Ignored && ((GameButtonElement)mode.Elements[7]).Visible)
                    {
                        ((GameButtonElement)mode.Elements[7]).Pressed = true;
                    }
                    else if (state.KeysState[13] && !((GameButtonElement)mode.Elements[8]).Ignored && ((GameButtonElement)mode.Elements[8]).Visible)
                    {
                        ((GameButtonElement)mode.Elements[8]).Pressed = true;
                    }
                    else chosenTile = new Point(-1, -1);
                }
                if(!state.KeysState[8] && prevState.KeysState[8])
                {
                    if(screenForDraw!=null && postprocessing)
                    {
                        if(!Directory.Exists(Environment.CurrentDirectory + "\\Screenshots"))
                        {
                            Directory.CreateDirectory(Environment.CurrentDirectory + "\\Screenshots");
                        }
                        Stream stream = File.OpenWrite(Environment.CurrentDirectory + "\\Screenshots\\screen" + 
                            ((DateTime.Now.ToBinary())).ToString() + ".png");
                        ((Texture2D)screenForDraw).SaveAsPng(stream, screenForDraw.Width, screenForDraw.Height);
                        stream.Dispose();
                    }
                }
            }
        }

        public override void Update(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {

        }

        public override void Draw(Game1 game, Matrix animation, Microsoft.Xna.Framework.Color fonColor)
        {
            if(screenForDraw!=null)
            {
                if(X<0 || Y< 0)
                {
                    game.EndDrawing();
                    if (blurLevel > 0 && (postprocessing || game.GetTempModeName()=="main"))
                    {
                        Rectangle rect = new Rectangle(0, 0, game.GraphicsDevice.Viewport.Width, game.GraphicsDevice.Viewport.Height);
                        game.Blur(screenForDraw, blurLevel, rect,fonColor);
                    }
                    else
                    {
                        if (postprocessing)
                        {
                            game.BeginDrawingNoScale(SpriteSortMode.Immediate, null);
                            game.DrawSprite(screenForDraw,
                                new Rectangle(0, 0, game.GraphicsDevice.Viewport.Width, game.GraphicsDevice.Viewport.Height),
                                new Rectangle(0, 0, game.GraphicsDevice.Viewport.Width, game.GraphicsDevice.Viewport.Height)
                                , fonColor, 0, Vector2.Zero, SpriteEffects.None, 0);
                            game.EndDrawing();
                        }
                        else
                        {
                            DrawPreActions(game, fonColor);
                        }
                    }
                    if (animation == new Matrix())
                    {
                        game.BeginDrawing(SpriteSortMode.Immediate, null);
                    }
                    else
                    {
                        game.BeginDrawing(SpriteSortMode.Immediate, null, animation);
                    }
                    if (this.animation > 0 && game.GetTempModeName() != "main" && !Ignored)
                    {
                        if (beforeStart)
                        {
                            float level = Math.Max(0, this.animation - 1f) * 15 + 1f;
                            level += Math.Max(1f - this.animation, 0) / 15;
                            float alpha = 1 - 2 * (Math.Max(0, 0.5f - this.animation));
                            game.DrawSprite("to_battle_sign", new Rectangle(1280, 800, (int)(1600 * level), (int)(400 * level)),
                                new Color((byte)(alpha*fonColor.R), (byte)(alpha*fonColor.G), 
                                    (byte)(alpha*fonColor.B), (byte)(alpha*fonColor.A)), 0, SpriteEffects.None, 0);
                        }
                        if (endGame)
                        {
                            float alpha = Math.Min(1, Math.Max(0, 0.25f - this.animation) * 100);
                            Color neededColor = new Color((byte)(alpha * fonColor.R), (byte)(alpha * fonColor.G),
                                    (byte)(alpha * fonColor.B), (byte)(alpha * fonColor.A));
                            game.DrawSprite((scene.Winner == Winner.First ? "victory" : "defeat") + "_sign",
                                new Rectangle(1280, 1050, (int)(1200), (int)(300)),
                                neededColor, 0, SpriteEffects.None, 0);
                            if (alpha > 0)
                            {
                                if (scene.Winner == Winner.Second)
                                {
                                    game.DrawSprite("defeat_picture2",
                                        new Rectangle(1280, 600, (int)(500), (int)(750)),
                                        new Color(scene.FirstLord.Color.R*neededColor.R/255, scene.FirstLord.Color.G*neededColor.G/255,
                                            scene.FirstLord.Color.B*neededColor.B/255, neededColor.A), 0, SpriteEffects.None, 0);
                                }
                                game.DrawSprite((scene.Winner == Winner.First ? "victory" : "defeat") + "_picture1",
                                    new Rectangle(1280, 600, (int)(500), (int)(750)),
                                    neededColor, 0, SpriteEffects.None, 0);
                                if (scene.Winner == Winner.First)
                                {
                                    game.DrawSprite("victory_picture2",
                                        new Rectangle(1280, 600, (int)(500), (int)(750)),
                                        new Color(scene.FirstLord.Color.R * neededColor.R / 255, scene.FirstLord.Color.G * neededColor.G / 255,
                                            scene.FirstLord.Color.B * neededColor.B / 255, neededColor.A), 0, SpriteEffects.None, 0);
                                }
                            }
                        }
                    }
                }
                else
                {
                    game.DrawSprite(screenForDraw, new Rectangle(X, Y, Width, Height), new Rectangle(0, 0, Width, Height),
                        Color.White, 0, Vector2.Zero, SpriteEffects.None, 0);
                }
            }
            blurLevel += 0.4f;
            if (blurLevel > 2f) blurLevel = 2f;
        }

        public override void DrawPreActionsUpdate(Game1 game, Color fonColor)
        {
            if (postprocessing)
            {
                if (screenForDraw == null)
                {
                    screenForDraw = new RenderTarget2D(game.GraphicsDevice,
                        game.GraphicsDevice.Viewport.Width, game.GraphicsDevice.Viewport.Height, false, SurfaceFormat.Rgba64,
                        DepthFormat.Depth24Stencil8);
                }
                game.GraphicsDevice.SetRenderTarget(screenForDraw);
                game.GraphicsDevice.Clear(Color.Black);
                DrawPreActions(game, fonColor);
                game.GraphicsDevice.SetRenderTarget(null);
            }
        }

        float TransformAngle(float angle)
        {
            float sin = (float)Math.Sin(angle) * 0.454f;
            float cos = (float)Math.Cos(angle);
            return (float)Math.Atan2(sin, cos);
        }

        void DrawObject (Game1 game, GameObject obj, Warlord owner, float alpha, bool hpBar)
        {
            int x = (int)(((obj.X - obj.Y) - CameraX + CameraY - 2) * zoom) + 1280;
            int y = (int)(((obj.X + obj.Y) * 0.454f - obj.ViewZ * 3 - CameraY - CameraX) * zoom) + 800;
            int yShadow = (int)(((obj.X + obj.Y) * 0.454f - obj.Parent.GetTile(obj.X,obj.Y).Height * 3 - 
                CameraY - CameraX - 17) * zoom) + 800;
            if (x > -100 && y > -100 && x < 2660 && y < 1700)
            {
                string spriteName = obj.Sprite.Name;
                int xTile = (int)(obj.X / Scene.tileSize);
                int yTile = (int)(obj.Y / Scene.tileSize);
                //float addition = obj.ViewZ >= scene.Tiles[xTile + 1, yTile + 1].Height ? Scene.tileSize : 0;
                //TODO
                Tile leftTile = scene.GetTile(obj.X + obj.CollRad, obj.Y);
                Tile rightTile = scene.GetTile(obj.X, obj.Y + obj.CollRad);
                Tile tempTile = scene.Tiles[xTile, yTile];
                if (leftTile != tempTile && leftTile.Height - tempTile.Height <= 5)
                {
                    tempTile = leftTile;
                    xTile = tempTile.X;
                    yTile = tempTile.Y;
                }
                else if (rightTile != tempTile && rightTile.Height - tempTile.Height <= 5)
                {
                    tempTile = rightTile;
                    xTile = tempTile.X;
                    yTile = tempTile.Y;
                }
                int xShift = (int)obj.X - xTile * Scene.tileSize;
                int yShift = (int)obj.Y - yTile * Scene.tileSize;
                float depth = tempTile.Depth + xShift + yShift + 1;
                if(obj.ToString() == "Actor" && hpBar)
                {
                    float health = (float)((Actor)obj).Hp / ((Actor)obj).MaxHp;
                    game.DrawSprite("hp_bar_origin", new Rectangle(x,
                        y - (int)(obj.Height*3*zoom),
                        (int)(obj.CollRad * zoom * 4), (int)(obj.CollRad * zoom * 0.5f)), new Rectangle(0, 0, 256, 32),
                        new Color(1f, 1f, 1f, alpha), 0, new Vector2(128, 16), SpriteEffects.None,
                        depth+1);
                    game.DrawSprite("hp_bar_line", new Rectangle(x,
                        y - (int)(obj.Height * 3 * zoom),
                        (int)(obj.CollRad * zoom * 4*health), (int)(obj.CollRad * zoom * 0.5f)), new Rectangle(0, 0, (int)(256*health), 32),
                        new Color(0, 1f, 0, alpha), 0, new Vector2(128, 16), SpriteEffects.None,
                        depth + 2);
                }
                if (spriteName != "noSprite")
                {
                    game.DrawSprite(obj.Sprite, x,
                        y,
                        obj.Size * zoom, obj.GetColor(), TransformAngle(obj.Angle + MathHelper.PiOver4), 
                        depth, alpha);
                    if (obj.Shadow >= 0)
                    {
                        game.DrawSprite("shadow", new Rectangle(x,
                            yShadow,
                            (int)(obj.Shadow * zoom * 128), (int)(obj.Shadow * zoom * 58.112f)), new Rectangle(0, 0, 128, 128),
                            new Color(1f, 1f, 1f, alpha), 0, new Vector2(64, 64), SpriteEffects.None, 
                            depth-0.9f);

                    }
                }
            }
        }

        void DrawPreActions(Game1 game, Microsoft.Xna.Framework.Color fonColor)
        {
            blurLevel -= 0.5f;
            if (blurLevel < 0) blurLevel = 0;
            //
            game.BeginDrawing(SpriteSortMode.FrontToBack, null);
            //TIles
            for(int x = 0; x<scene.Tiles.GetLength(0);x++)
            {
                for(int y=0;y<scene.Tiles.GetLength(1);y++)
                {
                    int xPlace = (int)(((x - y) * Scene.tileSize - CameraX + CameraY) * zoom) + 1280;
                    int yPlace = (int)(((x + y + 2) * 0.454f * Scene.tileSize - scene.Tiles[x, y].Height * 3 - CameraY - CameraX) * zoom) + 800;
                    if (xPlace > -300 && xPlace < 2860 && yPlace > -300 && yPlace < 1900)
                    {
                        bool chosenTile = this.chosenTile.X == x && this.chosenTile.Y == y;
                        game.DrawSprite(chosenTile?"zero_tile":scene.Tiles[x, y].Sprite.Name,
                            new Rectangle(xPlace, yPlace,
                                (int)(Scene.tileSize * 2.366f * zoom), (int)(Scene.tileSize * 2.366f * zoom)),
                                chosenTile?(tileAccess?Color.Yellow:Color.Red):Color.White, 0, SpriteEffects.None, 
                                scene.Tiles[x, y].Depth);
                       /* if (scene.Tiles[x, y].Height < 0)
                        {
                            game.DrawSprite("water",
                                new Rectangle(xPlace,
                                    (int)(((x + y + 2) * 0.454f * Scene.tileSize - CameraY - CameraX) * zoom) + 800,
                                    (int)(Scene.tileSize * 2.356f * zoom), (int)(Scene.tileSize * 2.356f * zoom)),
                                new Color(160, 160, 160, 160)
                                , 0, SpriteEffects.None, scene.Tiles[x, y].Depth + 0.05f);
                        }*/
                    }
                }
            }
            //Objects
            for (int i = 0; i < scene.Objects.Count;i++ )
            {
                DrawObject(game, scene.Objects[i], null, 1,false);
            }
            for (int i = 0; i < scene.Units.Count;i++ )
            {
                float alpha = 1;
                if(!showAll && scene.Units[i].Owner != player.Warlord)
                {
                    int place = player.Warlord.VisibleEnemies.FindIndex(x => x.Squad == scene.Units[i].TempSquad);
                    if (place >= 0)
                    {
                        alpha = player.Warlord.VisibleEnemies[place].Visibility;
                    }
                    else alpha = 0;
                }
                if(alpha>0)
                {
                    DrawObject(game, scene.Units[i], scene.Units[i].Owner, alpha,healthBars);
                }
            }
            for (int i = 0; i < scene.Missles.Count;i++ )
            {
                DrawObject(game, scene.Missles[i], scene.Missles[i].GetOwner(), 1,false);
            }
            for (int i = 0; i < scene.Effects.Count;i++ )
            {
                DrawObject(game, scene.Effects[i], scene.Effects[i].Owner,
                    scene.Effects[i].AlphaDecreaseRate > 0 ? Math.Min(1,scene.Effects[i].AlphaDecreaseRate * scene.Effects[i].TimeToEnd): 1,false);
            }
         /*   game.EndDrawing();
            game.BeginDrawing(SpriteSortMode.FrontToBack, BlendState.Additive, null);*/
            for (int i = 0; i < scene.Particles.Count; i++)
            {
                Particle particle = scene.Particles[i];
                int x = (int)(((particle.Position.X - particle.Position.Y) - CameraX + CameraY - 2) * zoom) + 1280;
                int y = (int)(((particle.Position.X + particle.Position.Y) * 0.454f - particle.Position.Z
                    * 3 - CameraY - CameraX - 17) * zoom) + 800;
                byte alpha = (byte)(particle.Alpha * 255);
                int xTile = (int)(particle.Position.X / Scene.tileSize);
                int yTile = (int)(particle.Position.Y / Scene.tileSize);
                float addition = particle.Position.Z >= scene.Tiles[xTile + 1, yTile + 1].Height ? Scene.tileSize : 0;
                float depth = scene.GetTile(particle.Position.X + 10, particle.Position.Y).Depth + 
                    (particle.Position.X + particle.Position.Y) / 100 + addition;
              /*  float depth = scene.GetTile(particle.Position.X + 10, particle.Position.Y).Depth + (particle.Position.X + 
                    particle.Position.Y) / 100 + addition;*/
                game.DrawSprite(particle.Parent.TextureName, new Rectangle(x, y, (int)(particle.Size * zoom), (int)(particle.Size * zoom)),
                    new Color(particle.Parent.ColorStart.R * alpha / 255, particle.Parent.ColorStart.G * alpha / 255,
                        particle.Parent.ColorStart.B * alpha / 255, alpha), 0, SpriteEffects.None,
                        depth);
            }
            game.EndDrawing();
            //
            //Patterns
            Matrix projection = Matrix.CreateOrthographic(1886.6f, 1736.6f / game.GraphicsDevice.Viewport.AspectRatio, 1, 100000);
            Matrix world = Matrix.CreateScale(zoom);
            Matrix view = Matrix.CreateLookAt(new Vector3(5550, 3600, 5550), 
                new Vector3(0, 0, 0), Vector3.Up) * Matrix.CreateTranslation(new Vector3((-CameraX + CameraY)*zoom*0.718f,(CameraY+CameraX)*zoom*0.657f,0));
            game.GraphicsDevice.BlendState = BlendState.Additive;
            game.GraphicsDevice.DepthStencilState = DepthStencilState.DepthRead;
            for (int i = 0; i < scene.Patterns.Count;i++ )
            {
                scene.Patterns[i].Draw(game.GraphicsDevice, game.Textures, view, world, projection);
            }
            game.BeginDrawing(SpriteSortMode.Immediate, null);
            if(scene.Messages.Count>0)
            {
                LogOnScene message = scene.Messages[0];
                string text = message.Convert ? game.Id2Str(message.Text) : message.Text;
                if(message.Progress<1)
                {
                    text = text.Substring(0, (int)(text.Length * message.Progress));
                }
                Color color = message.Color;
                float alpha1 = Math.Min(1, (message.StartingTime - message.RemainedTime) / message.BlurTimeStart);
                float alpha2 = scene.Messages.Count>1?1:Math.Min(1, (message.RemainedTime) / message.BlurTimeEnd);
                alpha1 = Math.Min(alpha1, alpha2);
                color.A = (byte)(alpha1 * 255);
                color.R = (byte)(color.R * alpha1);
                color.G = (byte)(color.G * alpha1);
                color.B = (byte)(color.B * alpha1);
                game.DrawSprite("message_screen", new Rectangle(850, 180, 1720, 400), new Color(alpha1, alpha1, alpha1, alpha1), 0, SpriteEffects.None, 0);
                if (message.IconName == null)
                {
                    game.DrawString(Font.Small, text, true, new Point(80, 80), 1600, color);
                }
                else
                {
                    game.DrawSprite(message.IconName, new Rectangle(180, 185, 200, 200), new Color(alpha1, alpha1, alpha1, alpha1), 0, SpriteEffects.None, 0);
                    game.DrawString(Font.Small, text, true, new Point(300, 80), 1380, color);
                }
            }
           /* for (int i = Math.Max(0,scene.Messages.Count-8); i < scene.Messages.Count; i++)
            {
                LogOnScene message = scene.Messages[i];
                int x = 50;
                int y = 1250 - (scene.Messages.Count-i)*120;
                Color color = message.Color;
                float alpha1 = Math.Min(1,(message.StartingTime - message.RemainedTime) / message.BlurTimeStart);
                float alpha2 = Math.Min(1, (message.RemainedTime) / message.BlurTimeEnd);
                alpha1 = Math.Min(alpha1, alpha2);
                color.A = (byte)(alpha1 * 255);
                color.R = (byte)(color.R * alpha1);
                color.G = (byte)(color.G * alpha1);
                color.B = (byte)(color.B * alpha1);
                game.DrawString(Font.Medium, message.Convert ? game.Id2Str(message.Text) : message.Text, true, new Point(x, y), 1600, color);
            }*/
            game.EndDrawing();
        }

        public override string ToString()
        {
            return "Game";
        }

        public Vector2 TransformMouseCoordsToField (Vector2 mousePos)
        {
            int height = 0;
            float x = (mousePos.X - 1280 + (mousePos.Y - 800) / 0.454f) / 2 / zoom + CameraX * 1.601f + CameraY * 0.601f;
            float y = (1280 - mousePos.X + (mousePos.Y - 800) / 0.454f) / 2 / zoom + CameraX * 0.601f + CameraY * 1.601f;
            if (x >= 0 && y >= 0 && x < scene.Tiles.GetLength(0) * Scene.tileSize && y < scene.Tiles.GetLength(1) * Scene.tileSize)
            {
                height = (int)scene.GetTile(x, y).Height;
                x += 3.304f * height;
                y += 3.304f * height;
            }
           /* int x = (int)(((obj.X - obj.Y) - CameraX + CameraY - 2) * zoom) + 1280;
            int y = (int)(((obj.X + obj.Y) * 0.454f - obj.ViewZ * 3 - CameraY - CameraX) * zoom) + 800;*/
            return new Vector2(x,y);
        }

        public bool CheckTileAcceccibility (Point chosenTile)
        {
            bool access = false;
            if (Scene.Tiles[ChosenTile.X, ChosenTile.Y].TempObject == null &&
                !Scene.Tiles[ChosenTile.X, ChosenTile.Y].Unbearable && /*Scene.Tiles[ChosenTile.X, ChosenTile.Y].Height>0 &&*/
                player.Warlord.Squads.Count + player.Warlord.LimitPlus<player.Limit)
            {
                foreach (Squad squad in player.Warlord.Squads)
                {
                    if (Misc.DistanceBetween(chosenTile.X, chosenTile.Y,
                        squad) <= 5f)
                    {
                        access = true;
                        break;
                    }
                }
            }
            return access;
        }
    }
}
