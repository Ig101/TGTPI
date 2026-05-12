using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TGTPI.Engine;

namespace TGTPI
{
    public enum MissionDifficulty { normal, hard, deadly};
    public enum MissionSize { sole, fast, medium, longest};
    public enum MissionStatus { Disabled, Enabled, Completed};
    public enum CampaighnStatus { Victory, Defeat, Process};

    struct ObserverPoint
    {

        Vector2 position;
        int side;
        string spriteName;
        MissionStatus enabled;
        Point missionLink;

        bool selected;
        bool pressed;

        
        public Vector2 Position { get { return position; } }
        public int Side { get { return side; } }
        public string SpriteName { get { return spriteName; } set { spriteName = value; } }
        public MissionStatus Enabled { get { return enabled; } set { enabled = value; } }
        public Point MissionLink { get { return missionLink; } }
        public bool Selected { get { return selected; } set { selected = value; } }
        public bool Pressed { get { return pressed; } set { pressed = value; } }

        public ObserverPoint (Vector2 point, int side, Point missionLink, string spriteName)
        {
            this.position = point;
            this.missionLink = missionLink;
            this.side = side;
            this.spriteName = spriteName;
            this.enabled = MissionStatus.Disabled;
            this.selected = false;
            this.pressed = false;
        }
    }

    class ObserverElement: HudElement
    {
        public delegate MissionSet SetGenerator(Game1 game, MissionDifficulty difficulty, MissionSize size, int profileProgress);
        public delegate void PressMissionAction(Game1 game, Mode mode, ObserverElement element, ObserverPoint point);

        MissionSet tempSet;
        MissionDifficulty difficulty;
        MissionSize size;
        string additionUnit1;
        string additionUnit2;
        string mapImage;
        int profileProgress;
        SetGenerator generator;

        PressMissionAction action;
        PressMissionAction selectedMissionAction;
        ObserverPoint[] points;
        CampaighnStatus campState;
        bool replays;

        public string MapImage { get { return mapImage; } }
        public bool Replays { get { return replays; } }
        public CampaighnStatus CampState { get { return campState; } set { campState = value; } }
        public PressMissionAction SelectedMissionAction { get { return selectedMissionAction; } }
        public string AdditionUnit1 { get { return additionUnit1; } set { additionUnit1 = value; } }
        public string AdditionUnit2 { get { return additionUnit2; } set { additionUnit2 = value; } }
        public PressMissionAction Action { get { return action; } }
        public ObserverPoint[] Points { get { return points; } set { points = value; } }
        public int ProfileProgress {get{return profileProgress;}}
        public MissionSet TempSet { get { return tempSet; } set { tempSet = value; } }
        public MissionDifficulty Difficulty { get { return difficulty; } set { difficulty = value; } }
        public MissionSize Size { get { return size; } set { size = value; } }

        public ObserverElement (string name, string mapImage, int x, int y, int width, int height, bool ignored, bool ignoreAnimation, bool ignoreBackAnimation,
            SetGenerator generator, PressMissionAction action, PressMissionAction selectedMissionAction, bool replays):
            base (name,x,y,width,height,ignored,ignoreAnimation, ignoreBackAnimation)
        {
            this.mapImage = mapImage;
            this.replays = replays;
            this.selectedMissionAction = selectedMissionAction;
            this.additionUnit1 = "";
            this.additionUnit2 = "";
            this.action = action;
            this.generator = generator;
        }

        int notime = 0;
        public override void PassiveUpdate(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            for (int i = 0; i < points.Length; i++)
            {
                points[i].Selected = false;
                if (!state.LeftButtonState && !prevState.LeftButtonState) points[i].Pressed = false;
            }
            if(notime>0) notime--;
            if(mode.Name == "game_play" && notime<=0)
            {
                if (state.KeysState[6])
                {
                    game.MainProfile.Crusades[game.MainProfile.TempCrusade].Progress--;
                    game.MainProfile.MissionsSet.Missions[2][1].Mission = game.MainProfile.Crusades[game.MainProfile.TempCrusade].
                Creator(game, game.MainProfile.Crusades[game.MainProfile.TempCrusade]);
                    notime = 40;
                }
                else if (state.KeysState[7])
                {
                    game.MainProfile.Crusades[game.MainProfile.TempCrusade].Progress++;
                    game.MainProfile.MissionsSet.Missions[2][1].Mission = game.MainProfile.Crusades[game.MainProfile.TempCrusade].
                Creator(game, game.MainProfile.Crusades[game.MainProfile.TempCrusade]);
                    notime = 40;
                }
                else notime = 0;
            }
        }

        public override void Update(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            Point correctedMousePos = base.TransformPointToElementCoords(state.MousePosition);
            bool selection = true;
            for (int i = 0; i < points.Length;i++ )
            {
                if (points[i].Pressed) selection = false;
            }
            for (int i = 0; i < points.Length; i++)
            {
                if ((points[i].Enabled == MissionStatus.Enabled || (points[i].Enabled == MissionStatus.Completed && replays)) &&
                    CheckPositionOnPoint(points[i], correctedMousePos))
                {
                    points[i].Selected = true && selection;
                    if (selectedMissionAction != null)
                        selectedMissionAction(game, mode, this, points[i]);
                    if (state.LeftButtonState && !prevState.LeftButtonState)
                    {
                        points[i].Pressed = true;
                    }
                    if (points[i].Pressed && !state.LeftButtonState && prevState.LeftButtonState)
                    {
                        points[i].Pressed = false;
                        Action(game, mode, this, points[i]);
                    }
                    break;
                }
            }
            ArrowsMechanicsIgnore(mode, state);
        }

        public override void Draw(Game1 game, Microsoft.Xna.Framework.Matrix animation, Microsoft.Xna.Framework.Color fonColor)
        {
          /*  if(screenForDraw!=null)
            {
                game.DrawSprite(screenForDraw, new Rectangle(X+Width/2, Y+Height/2, Width, Height), Color.White, 0, SpriteEffects.None, 0);
            }*/
            //game.BeginDrawingNoScale(SpriteSortMode.FrontToBack, null);
            if (this.mapImage == null)
            {
                game.GraphicsDevice.Clear(Color.Black);
            }
            else
            {
                game.DrawSprite(mapImage, new Rectangle(Width / 2+X, Height / 2+Y, Width, Height), fonColor, 0, SpriteEffects.None, 0.1f);
            }
            for (int i = 0; i < points.Length; i++)
            {
                //Links
                int[] missions = this.tempSet.Missions[points[i].MissionLink.X][points[i].MissionLink.Y].RequiredMissions;
                //game.DrawSprite("pattern", new Rectangle())
                //Buttons
                string name = points[i].SpriteName + (points[i].Enabled == MissionStatus.Disabled ? "_disabled" :
                    points[i].Enabled == MissionStatus.Completed ? "_completed" : "");
                Color c = fonColor;
                if (game.Textures[name] != null)
                {
                    Vector2 position = points[i].Position;
                    if (points[i].Pressed)
                    {
                        c.R = (byte)Math.Max(0, c.R - 100);
                        c.G = (byte)Math.Max(0, c.G - 100);
                        c.B = (byte)Math.Max(0, c.B - 100);
                    }
                    else if (points[i].Selected)
                    {
                        c.R = (byte)Math.Max(0, c.R - 50);
                        c.G = (byte)Math.Max(0, c.G - 50);
                        c.B = (byte)Math.Max(0, c.B - 50);
                    }
                    game.DrawSprite(name, new Rectangle((int)position.X+X, (int)position.Y+Y,
                        points[i].Side, points[i].Side), c, 0, SpriteEffects.None, 0.5f);
                }
            }
            //game.EndDrawing();
        }

        public override void DrawPreActionsUpdate(Game1 game, Microsoft.Xna.Framework.Color fonColor)
        {
           /* if (screenForDraw == null)
            {
                screenForDraw = new RenderTarget2D(game.GraphicsDevice, Width, Height);
            }
            game.GraphicsDevice.SetRenderTarget(screenForDraw);
            game.GraphicsDevice.Clear(Color.Black);
            game.BeginDrawingNoScale(SpriteSortMode.FrontToBack, null);
            if (this.mapImage == null)
            {
                game.GraphicsDevice.Clear(Color.Black);
            }
            else
            {
                game.DrawSprite(mapImage, new Rectangle(Width/2, Height/2, Width, Height), Color.White, 0, SpriteEffects.None, 0.1f);
            }
            for (int i = 0; i < points.Length; i++)
            {
                //Links
                int[] missions = this.tempSet.Missions[points[i].MissionLink.X][points[i].MissionLink.Y].RequiredMissions;
                //game.DrawSprite("pattern", new Rectangle())
                //Buttons
                string name = points[i].SpriteName + (points[i].Enabled == MissionStatus.Disabled ? "_disabled" :
                    points[i].Enabled == MissionStatus.Completed ? "_completed" : "");
                Color c = Color.White;
                if (game.Textures[name] != null)
                {
                    Vector2 position = points[i].Position;
                    if (points[i].Pressed)
                    {
                        c.R = (byte)Math.Max(0, c.R - 100);
                        c.G = (byte)Math.Max(0, c.G - 100);
                        c.B = (byte)Math.Max(0, c.B - 100);
                    }
                    else if (points[i].Selected)
                    {
                        c.R = (byte)Math.Max(0, c.R - 50);
                        c.G = (byte)Math.Max(0, c.G - 50);
                        c.B = (byte)Math.Max(0, c.B - 50);
                    }
                    game.DrawSprite(name, new Rectangle((int)position.X, (int)position.Y,
                        points[i].Side, points[i].Side), c, 0, SpriteEffects.None, 0.5f);
                }
            }
            game.EndDrawing();
            game.GraphicsDevice.SetRenderTarget(null);*/
        }

        public override string ToString()
        {
            return "Observer";
        }

        //
        bool CheckPositionOnPoint (ObserverPoint point, Point mousePosition)
        {
            return point.Position.X - point.Side / 1.8 <= mousePosition.X &&
                point.Position.X + point.Side / 1.8 >= mousePosition.X &&
                point.Position.Y + point.Side / 1.8 >= mousePosition.Y &&
                point.Position.Y - point.Side / 1.8 <= mousePosition.Y;
        }
        //
        public static void OpenMissionInfo (Game1 game, Mode mode, ObserverElement observer, ObserverPoint point)
        {
            bool tutorial1 = mode.Name == "game_play" && point.MissionLink.X==0 && point.MissionLink.Y==0;
            bool tutorial3 = mode.Name == "game_play" && point.MissionLink.X == 2 && point.MissionLink.Y == 0;
            Mode missionMenu = (Mode)game.Modes[mode.Name+"_mission_menu" + (tutorial1?"_notiles":"")];
                        Mission tempMission = observer.TempSet.Missions[point.MissionLink.X][point.MissionLink.Y].Mission;
            ((MissionInfoElement)missionMenu.Elements[missionMenu.Elements.Length - 1]).TempMission = tempMission;
            ((LabelElement)missionMenu.Elements[2]).Text = tempMission.Name;
            ((LabelElement)missionMenu.Elements[3]).Text = tempMission.Name + "_description";
            if(point.MissionLink.Y==0)
            {
                missionMenu.Elements[0].Y = 430;
                missionMenu.Elements[0].Height = 740;
                missionMenu.Elements[1].Y = 420;
                missionMenu.Elements[1].Height = 760;
                missionMenu.Elements[2].Y = 510;
                missionMenu.Elements[3].Y = 660;
                missionMenu.Elements[4].Y = 1040;
                missionMenu.Elements[5].Y = 1040;
            }
            else
            {
                missionMenu.Elements[0].Y = 330;
                missionMenu.Elements[0].Height = 940;
                missionMenu.Elements[1].Y = 320;
                missionMenu.Elements[1].Height = 960;
                missionMenu.Elements[2].Y = 410;
                missionMenu.Elements[3].Y = 560;
                missionMenu.Elements[4].Y = 1140;
                missionMenu.Elements[5].Y = 1140;
            }
            if (tutorial3)
            {
                MissionInfoElement info = (MissionInfoElement)((Mode)game.Modes["game_container"]).Elements[1];
                missionMenu.Elements[4].Visible = (info.FirstPlayerReserves[3] != null &&
                    (info.FirstPlayerReserves[3].Name == "hero" || info.FirstPlayerReserves[3].Name == "cleric")) &&
                    (info.FirstPlayerReserves[4] != null &&
                    (info.FirstPlayerReserves[4].Name == "hero" || info.FirstPlayerReserves[4].Name == "cleric"));
            }
            else
            {
                missionMenu.Elements[4].Visible = true;
            }
            if (point.SpriteName == "hero_selector_empty")
            {
                Mode crusadeMenu = (Mode)game.Modes["game_play_new_crusade_menu"];
                switch (game.MainProfile.MaxDifficulty)
                {
                    //5678
                    case MissionDifficulty.normal:
                        crusadeMenu.Elements[5].Visible = false;
                        crusadeMenu.Elements[6].Visible = false;
                        crusadeMenu.Elements[7].Visible = true;
                        crusadeMenu.Elements[8].Visible = true;
                        break;
                    case MissionDifficulty.hard:
                        crusadeMenu.Elements[5].Visible = true;
                        crusadeMenu.Elements[6].Visible = false;
                        crusadeMenu.Elements[7].Visible = false;
                        crusadeMenu.Elements[8].Visible = true;
                        break;
                    case MissionDifficulty.deadly:
                        crusadeMenu.Elements[5].Visible = true;
                        crusadeMenu.Elements[6].Visible = true;
                        crusadeMenu.Elements[7].Visible = false;
                        crusadeMenu.Elements[8].Visible = false;
                        break;
                }
                game.GoToMode(crusadeMenu);
            }
            else
            {
                game.GoToMode(missionMenu);
            }
            //
            //
           // game.MainProfile.
        }
        //
        //public void 

        public void UpdateSet ()
        {
            if(tempSet.Missions[tempSet.Missions.Length-1][0].Mission.Completed && campState!=CampaighnStatus.Defeat)
            {
                campState = CampaighnStatus.Victory;
            }
            for (int i = 0; i < tempSet.Missions.Length; i++)
            {
                for (int j = 0; j < tempSet.Missions[i].Length; j++)
                {
                    int counter = 0;
                    for (int k = 0; k < i; k++) counter += tempSet.Missions[k].Length;
                    if (tempSet.Missions[i][j].Mission.Completed)
                    {
                        points[counter + j].Enabled = MissionStatus.Completed;
                    }
                    else if(campState == CampaighnStatus.Defeat)
                    {
                        points[counter + j].Enabled = MissionStatus.Disabled;
                    }
                    else
                    {
                        bool b = true;
                        if (i > 0)
                        {
                            for (int k = 0; k < tempSet.Missions[i][j].RequiredMissions.Length; k++)
                            {
                                if (!tempSet.Missions[i - 1][tempSet.Missions[i][j].RequiredMissions[k]].Mission.Completed)
                                {
                                    b = false;
                                    break;
                                }
                            }
                        }
                        points[counter + j].Enabled = b ? MissionStatus.Enabled : MissionStatus.Disabled;
                    }
                    points[counter + j].SpriteName = tempSet.Missions[i][j].TextureName;
                }
            }
        }

        public void GenerateNewSet (Game1 game, MissionDifficulty difficulty, MissionSize size,
            int profileProgress)
        {
            GenerateNewSet(game, difficulty, size, profileProgress, generator);
        }

        public void GenerateNewSet (Game1 game, MissionDifficulty difficulty, MissionSize size,
            int profileProgress, SetGenerator generator)
        {
            Random r = new Random();
            tempSet = generator(game, difficulty, size, profileProgress);
            //CreatePoints
            int number = 0;
            for(int i = 0; i<tempSet.Missions.Length;i++)
            {
                number += tempSet.Missions[i].Length;
            }
            points = new ObserverPoint[number];
            int rangeBetweenY = (Height - 300) / Math.Max(1,tempSet.Missions.Length-1);
            int rangeBetweenX = (Width) / 3;
            int side = 130 + Math.Max(0, 5 - tempSet.Missions.Length) * 20;
            for(int i = 0; i<tempSet.Missions.Length;i++)
            {
                int startX;
                if(tempSet.Missions[i].Length%2==0)
                {
                    startX = (Width - rangeBetweenX)/2;
                }
                else
                {
                    startX = Width/2 - rangeBetweenX*(tempSet.Missions[i].Length/2);
                }
                for(int j = 0; j<tempSet.Missions[i].Length;j++)
                {
                    int counter = 0;
                    for (int k = 0; k < i; k++) counter += tempSet.Missions[k].Length;
                    Vector2 pos;
                    if (tempSet.Missions[i][j].Position.X >= 0)
                    {
                        pos = new Vector2(Width * tempSet.Missions[i][j].Position.X, Height * tempSet.Missions[i][j].Position.Y);
                    }
                    else
                    {
                        pos = new Vector2(startX + rangeBetweenX * j //+ 
                            /*(i==0 || i==(tempSet.Missions.Length-1)?0:r.Next(-20,20))*/,
                             tempSet.Missions.Length > 1 ? 150 + (tempSet.Missions.Length - i - 1) * rangeBetweenY : Height / 2//+
                            /*(i == 0 || i == (tempSet.Missions.Length - 1) ? 0 : r.Next(-20, 20))*/);
                    }
                    points[counter + j] = new ObserverPoint(pos, 
                        tempSet.Missions[i][j].Size>0?tempSet.Missions[i][j].Size:side, new Point(i, j),tempSet.Missions[i][j].TextureName);
                    bool b = true;
                    if (i > 0)
                    {
                        for (int k = 0; k < tempSet.Missions[i][j].RequiredMissions.Length; k++)
                        {
                            if (!tempSet.Missions[i - 1][tempSet.Missions[i][j].RequiredMissions[k]].Mission.Completed)
                            {
                                b = false;
                                break;
                            }
                        }
                    }
                    points[counter + j].Enabled = b?MissionStatus.Enabled:MissionStatus.Disabled;
                }
            }
        }

        public void GenerateNewSet(Game1 game, MissionDifficulty difficulty, MissionSize size,
            int profileProgress, MissionSet set)
        {
            Random r = new Random();
            tempSet = set;
            //CreatePoints
            int number = 0;
            for (int i = 0; i < tempSet.Missions.Length; i++)
            {
                number += tempSet.Missions[i].Length;
            }
            points = new ObserverPoint[number];
            int rangeBetweenY = (Height - 300) / Math.Max(1, tempSet.Missions.Length - 1);
            int rangeBetweenX = (Width) / 3;
            int side = 130 + Math.Max(0, 5 - tempSet.Missions.Length) * 20;
            for (int i = 0; i < tempSet.Missions.Length; i++)
            {
                int startX;
                if (tempSet.Missions[i].Length % 2 == 0)
                {
                    startX = (Width - rangeBetweenX) / 2;
                }
                else
                {
                    startX = Width / 2 - rangeBetweenX * (tempSet.Missions[i].Length / 2);
                }
                for (int j = 0; j < tempSet.Missions[i].Length; j++)
                {
                    int counter = 0;
                    for (int k = 0; k < i; k++) counter += tempSet.Missions[k].Length;
                    Vector2 pos;
                    if (tempSet.Missions[i][j].Position.X >= 0)
                    {
                        pos = new Vector2(Width * tempSet.Missions[i][j].Position.X, Height * tempSet.Missions[i][j].Position.Y);
                    }
                    else
                    {
                        pos = new Vector2(startX + rangeBetweenX * j //+ 
                            /*(i==0 || i==(tempSet.Missions.Length-1)?0:r.Next(-20,20))*/,
                             tempSet.Missions.Length > 1 ? 150 + (tempSet.Missions.Length - i - 1) * rangeBetweenY : Height / 2//+
                            /*(i == 0 || i == (tempSet.Missions.Length - 1) ? 0 : r.Next(-20, 20))*/);
                    }
                    points[counter + j] = new ObserverPoint(pos,
                        tempSet.Missions[i][j].Size > 0 ? tempSet.Missions[i][j].Size : side, new Point(i, j), tempSet.Missions[i][j].TextureName);
                    bool b = true;
                    if (i > 0)
                    {
                        for (int k = 0; k < tempSet.Missions[i][j].RequiredMissions.Length; k++)
                        {
                            if (!tempSet.Missions[i - 1][tempSet.Missions[i][j].RequiredMissions[k]].Mission.Completed)
                            {
                                b = false;
                                break;
                            }
                        }
                    }
                    points[counter + j].Enabled = b ? MissionStatus.Enabled : MissionStatus.Disabled;
                }
            }
        }

       /* public static MissionSet CustomGenerator (Game1 game, MissionDifficulty difficulty, MissionSize size,
            int profileProgress)
        {
            Random r = new Random();
            int[,] nativeNumbers = new int[4,5]
            {
                {1,0,0,0,0},
                {1,2,1,0,0},
                {1,3,2,1,0},
                {1,2,3,2,1},
            };
            int numberOfStages = size == MissionSize.sole ? 1: size == MissionSize.fast ? 3 : size == MissionSize.medium ? 4 : 5;
            int[] numOfMissions = new int[numberOfStages];
            for(int i = 0; i<numberOfStages;i++)
            {
                numOfMissions[i] = nativeNumbers[(int)size, i];
            }
            MissionSet set = new MissionSet(numOfMissions, 0, "important_mission"+r.Next(100)%4);
            string[,] tileSet = new string[30, 30];
            for (int x = 0; x < 30; x++)
            {
                for (int y = 0; y < 30; y++)
                {
                    tileSet[x, y] = "nothing";
                }
            }
            float[] genes;
            int type = r.Next(100) % 3;
            switch(difficulty)
            {
                case MissionDifficulty.easy:
                    genes = new float[] {0,(float)r.NextDouble()*0.1f + (type==0?0.9f:0),
                        (float)r.NextDouble()*0.1f + (type==1?0.9f:0),(float)r.NextDouble()*0.1f + (type==2?0.9f:0),0};
                    break;
                case MissionDifficulty.medium:
                    genes = new float[] {0,(float)r.NextDouble()*0.2f + (type==0?0.8f:0),
                        (float)r.NextDouble()*0.2f + (type==1?0.8f:0),(float)r.NextDouble()*0.2f + (type==2?0.8f:0),0};
                    break;
                case MissionDifficulty.hard:
                    genes = new float[] {0,(float)r.NextDouble()*0.3f + (type==0?0:0.7f),
                        (float)r.NextDouble()*0.3f + (type==1?0:0.7f),(float)r.NextDouble()*0.3f + (type==2?0:0.7f),0};
                    break;
                default:
                    genes = new float[] { 0, (float)r.NextDouble()*0.2f+0.23f, (float)r.NextDouble()*0.2f+0.23f, 
                        (float)r.NextDouble()*0.2f+0.23f, 0 };
                    break;
            }
            //float[] genes = new float[] { 0, (float)r.NextDouble(), (float)r.NextDouble(), (float)r.NextDouble(), 0 };

            int spArmySize;
            switch (difficulty)
            {
                case MissionDifficulty.easy: spArmySize = 10; break;
                case MissionDifficulty.impossible: spArmySize = 15; break;
                default: spArmySize = 12; break;
            }
            //MissionsContent
            Player secondPlayer;
            if (size != MissionSize.sole)
            {
                secondPlayer = new Player(Races.order.ToString(), new Color(255, 0, 0), Tactics.Order, null, spArmySize,
                    spArmySize, (ReserveUnit)game.Natives["res_order_warrior"], (ReserveUnit)game.Natives["res_order_archer"]
                    , (ReserveUnit)game.Natives["res_order_mage"], null, null, true);
                secondPlayer.SetGenes(genes[0], genes[1], genes[2], genes[3], genes[4]);
                set.Missions[0][0] = new MissionsAndRequires(new Mission(
                    "exploration_mission", SceneMethods.CreateRandomScene, SceneMethods.StartRandomGame, SceneMethods.StandartUpdate,
                    tileSet, secondPlayer, 6, 10, new Color(0, 0, 255), new Rectangle[] { new Rectangle(4, 5, 6, 20) }, difficulty
                    ), new int[] { }, new Vector2(-1,-1), "button",-10);
                for (int i = 1; i < set.Missions.Length - 1; i++)
                {
                    for (int j = 0; j < set.Missions[i].Length; j++)
                    {
                        int[] requirments;
                        switch (i)
                        {
                            case 1: requirments = new int[] { 0 };
                                break;
                            default:
                                if (j == 0)
                                {
                                    requirments = new int[] { 0 };
                                }
                                else if (j == set.Missions[i].Length - 1)
                                {
                                    requirments = new int[] { set.Missions[1].Length - 1 };
                                }
                                else
                                {
                                    if (r.NextDouble() > 0.4)
                                        requirments = new int[] { 0, set.Missions[1].Length - 1 };
                                    else if (r.NextDouble() > 0.2)
                                        requirments = new int[] { set.Missions[1].Length - 1 };
                                    else requirments = new int[] { 0 };
                                }
                                break;

                        }
                        switch (difficulty)
                        {
                            case MissionDifficulty.easy: spArmySize = 12 + r.Next(99) % 3; break;
                            case MissionDifficulty.medium: spArmySize = 20 + r.Next(99) % 3; break;
                            default: spArmySize = 24 + r.Next(100) % 4; break;
                        }
                        secondPlayer = new Player(Races.order.ToString(), new Color(255, 0, 0), Tactics.Order, null, spArmySize,
                            spArmySize, (ReserveUnit)game.Natives["res_order_warrior"], (ReserveUnit)game.Natives["res_order_archer"]
                    , (ReserveUnit)game.Natives["res_order_mage"], null, null, true);
                        secondPlayer.SetGenes(genes[0], genes[1], genes[2], genes[3], genes[4]);
                        set.Missions[i][j] = new MissionsAndRequires(new Mission(
                            "attack_mission", SceneMethods.CreateRandomScene, SceneMethods.StartRandomGame, SceneMethods.StandartUpdate,
                            tileSet, secondPlayer, 10, 14, new Color(0, 0, 255), new Rectangle[] { new Rectangle(4, 5, 6, 20) }, difficulty
                            ), requirments, new Vector2(-1,-1),"button",-10);
                    }
                }
            }
            int[] req;
            if (size != MissionSize.sole)
            {
                req = new int[set.Missions[set.Missions.Length - 2].Length];
                for (int i = 0; i < req.Length; i++)
                    req[i] = i;
            }
            else req = new int[] { };
            switch (difficulty)
            {
                case MissionDifficulty.easy: spArmySize = 14 + r.Next(99) % 3; break;
                case MissionDifficulty.medium: spArmySize = 22 + r.Next(99) % 3; break;
                default: spArmySize = 26 + r.Next(100) % 4; break;
            }
            secondPlayer = new Player(Races.order.ToString(), new Color(255, 0, 0), Tactics.Order, null, spArmySize,
                spArmySize, (ReserveUnit)game.Natives["res_order_warrior"], (ReserveUnit)game.Natives["res_order_archer"]
                    , (ReserveUnit)game.Natives["res_order_mage"], null, null, true);
            secondPlayer.SetGenes(genes[0], genes[1], genes[2], genes[3], genes[4]);
            set.Missions[set.Missions.Length-1][0] = new MissionsAndRequires(new Mission(
                "final_mission", SceneMethods.CreateRandomScene, SceneMethods.StartRandomGame, SceneMethods.StandartUpdate,
                tileSet, secondPlayer, 10, 14, new Color(0, 0, 255), new Rectangle[] { new Rectangle(4, 5, 6, 20) }, difficulty
                ), req, new Vector2(-1,-1),"button",-10);
            //
            return set;
        }*/
    }
}
