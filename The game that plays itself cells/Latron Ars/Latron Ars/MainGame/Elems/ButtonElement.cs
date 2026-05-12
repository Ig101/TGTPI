using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TGTPI.Engine;

namespace TGTPI
{
    class ButtonElement: HudElement
    {
        public delegate void PressButtonAction(Game1 game, Mode mode, ButtonElement element);

        string text;
        bool textAlign;
        Color textColor;
        Color selectedColor;
        Color pressedColor;
        Font font;

        bool selected;
        bool pressed;
        bool way;
        PressButtonAction action;

        public PressButtonAction Action { get { return action; } }
        public bool Selected { get { return selected; } set { selected = value; } }
        public bool Pressed { get { return pressed; } set { pressed = value; } }
        public string Text { get { return text; } set { text = value; } }
        public bool TextAlign { get { return textAlign; } }
        public Color TextColor { get { return textColor; } }
        public Color SelectedColor { get { return selectedColor; } }
        public Color PressedColor { get { return pressedColor; } }
        public Font Font { get { return font; } set { font = value; } }

        public ButtonElement (string name, int x, int y, int width, int height, string text, Font font, bool align,
            Color textColor, Color selectedColor, Color pressedColor, PressButtonAction action, bool ignoreAnimation, bool ignoreBackAnimation):
            base (name,x,y,width,height,false, ignoreAnimation, ignoreBackAnimation)
        {
            selected = false;
            pressed = false;
            this.action = action;
            this.text = text;
            this.textAlign = align;
            this.textColor = textColor;
            this.selectedColor = selectedColor;
            this.pressedColor = pressedColor;
            this.font = font;
        }

        public override void PassiveUpdate(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            selected = false;
            if (!state.LeftButtonState && !state.KeysState[0] &&
                !prevState.LeftButtonState && !prevState.KeysState[0]) pressed = false;
        }

        public override void Update(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            selected = true;
            Point correctedMousePos = base.TransformPointToElementCoords(state.MousePosition);
            if(base.CheckMousePositionInElement(state.MousePosition) &&
                state.LeftButtonState && !prevState.LeftButtonState ||
                state.KeysState[0] && !prevState.KeysState[0] && mode.KeyboardUse)
            {
                way = state.LeftButtonState && !prevState.LeftButtonState;
                pressed = true;
            }
            if(!state.LeftButtonState && prevState.LeftButtonState && way ||
                !state.KeysState[0] && prevState.KeysState[0] && !way)
            {
                if (pressed && (base.CheckMousePositionInElement(state.MousePosition) || !way))
                {
                    action(game, mode,this);
                }
                pressed = false;
            }
            ArrowsMechanics(mode, state);
        }

        public override void Draw(Game1 game, Matrix animation, Microsoft.Xna.Framework.Color fonColor)
        {
            Color color;
            if(pressed)
            {
                color = pressedColor;
            }
            else if (selected)
            {
                color = selectedColor;
            }
            else
            {
                color = textColor;
            }
            color.R = (byte)(color.R*(float)fonColor.R / 255);
            color.G = (byte)(color.G * (float)fonColor.G / 255);
            color.B = (byte)(color.B * (float)fonColor.B / 255);
            color.A = (byte)(color.A * (float)fonColor.A / 255);
            game.DrawString(font, text, textAlign, new Point(X, Y), Width, color);
        }

        public override void DrawPreActionsUpdate(Game1 game, Microsoft.Xna.Framework.Color fonColor)
        {
            
        }

        public override string ToString()
        {
            return "Button";
        }
        //MainMode
        /*
        public static void OpenPlayMode (Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode(game.Help ? "play_select" : "campaighn_tutorial_question");
        }

        public static void OpenOptionsMode(Game1 game, Mode mode, ButtonElement element)
        { }

        public static void OpenProfileMode(Game1 game, Mode mode, ButtonElement element)
        { }
        //PlaySelect
        public static void OpenCampaighnMode(Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode("campaighn_main");
        }

        public static void OpenCustomMode(Game1 game, Mode mode, ButtonElement element)
        { game.GoToMode("custom_settings"); }

        public static void OpenMultiplayerMode(Game1 game, Mode mode, ButtonElement element)
        { }
        //CustomSettings
        public static void ChangeCustomDifficulty (Game1 game, Mode mode, ButtonElement element)
        {
            ObserverElement observer = (ObserverElement)mode.Elements[mode.Elements.Length - 2];
            int nextDiff = (int)observer.Difficulty + 1;
            if (nextDiff >= 4) nextDiff = 0;
            observer.Difficulty = (MissionDifficulty)nextDiff;
            element.Text = game.Id2Str("difficulty") + ": " + game.Id2Str(observer.Difficulty.ToString());
            element.Width = game.CalculateStringLength(element.Text, element.Font);
            GenerateNewCustom(game, mode, element);
        }

      /*  public static void ChangeCustomPlayerRace(Game1 game, Mode mode, ButtonElement element)
        {
            MissionInfoElement info = (MissionInfoElement)mode.Elements[mode.Elements.Length - 3];
            RaceInfo race = game.MainProfile.Race;
            info.PlayerRace = race.Race;
            info.FirstPlayerReserves[0] = new ReserveUnit((ReserveUnit)game.Natives["res_" + race.MainUnits[0]]);
            info.FirstPlayerReserves[1] = new ReserveUnit((ReserveUnit)game.Natives["res_" + race.MainUnits[1]]);
            info.FirstPlayerReserves[2] = new ReserveUnit((ReserveUnit)game.Natives["res_" + race.MainUnits[2]]);
            info.FirstPlayerReserves[3] = null;
            info.FirstPlayerReserves[4] = null;
            //
        }

        public static void ChangeCustomSize(Game1 game, Mode mode, ButtonElement element)
        {
            ObserverElement observer = (ObserverElement)mode.Elements[mode.Elements.Length - 2];
            int nextSize = (int)observer.Size + 1;
            if (nextSize >= 4) nextSize = 0;
            observer.Size = (MissionSize)nextSize;
            element.Text = game.Id2Str("size") + ": " + game.Id2Str(observer.Size.ToString());
            element.Width = game.CalculateStringLength(element.Text, element.Font);
            GenerateNewCustom(game, mode, element);
        }
        
        public static void GenerateNewCustom (Game1 game, Mode mode, ButtonElement element)
        {
            ObserverElement observer = (ObserverElement)mode.Elements[mode.Elements.Length - 2];
            observer.GenerateNewSet(game, observer.Difficulty, observer.Size, game.MainProfile.Progress);
        }
        //
        public static void ContinueCustom(Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode("custom_play");
        }
        
        public static void StartCustom(Game1 game, Mode mode, ButtonElement element)
        {
            ObserverElement observer = (ObserverElement)mode.Elements[mode.Elements.Length - 2];
            ObserverElement oldObserver = (ObserverElement)((Mode)game.Modes["custom_play"]).
                Elements[((Mode)game.Modes["custom_play"]).Elements.Length-2];
            oldObserver.TempSet = observer.TempSet;
            oldObserver.Points = observer.Points;
            oldObserver.CampState = CampaighnStatus.Process;
            Mode customPlay = (Mode)game.Modes["custom_play"];
            ((SpriteElement)customPlay.Elements[4]).SpriteName = "icon_menu_" + game.MainProfile.Race.MainUnits[0];
            ((SpriteElement)customPlay.Elements[5]).SpriteName = "icon_menu_" + game.MainProfile.Race.MainUnits[1];
            ((SpriteElement)customPlay.Elements[6]).SpriteName = "icon_menu_" + game.MainProfile.Race.MainUnits[2];
            ((SpriteButtonElement)customPlay.Elements[8]).SpriteName = "icon_menu_" + 
                (oldObserver.AdditionUnit1==""?"nothing":oldObserver.AdditionUnit1);
            ((SpriteButtonElement)customPlay.Elements[9]).SpriteName = "icon_menu_" +
                (oldObserver.AdditionUnit1 == "" ? "nothing" : oldObserver.AdditionUnit2);
            //Briefing
            string prefsText;
            switch(observer.Difficulty)
            {
                case MissionDifficulty.easy:
                    prefsText = "easy_";
                    break;
                case MissionDifficulty.hard:
                    prefsText = "hard_";
                    break;
                case MissionDifficulty.impossible:
                    prefsText = "impossible_";
                    break;
                default:
                    prefsText = "medium_";
                    break;
            }
            string prefs = "";
            for (int i = 0; i < 3; i++)
            {
                prefs += (observer.TempSet.Missions[0][0].Mission.SecondPlayerConfig.GenesForWarlord[i+1] > 0.7f?"1":"0");
            }
            switch(prefs)
            {
                case "100":
                    prefsText += "warrior_enemy_brief";
                    break;
                case "010":
                    prefsText += "archer_enemy_brief";
                    break;
                case "001":
                    prefsText += "mage_enemy_brief";
                    break;
                case "110":
                    prefsText += "not_mage_enemy_brief";
                    break;
                case "101":
                    prefsText += "not_archer_enemy_brief";
                    break;
                case "011":
                    prefsText += "not_warrior_enemy_brief";
                    break;
                default:
                    prefsText += "balanced_enemy_brief";
                    break;
            }
            ((LabelElement)customPlay.Elements[12]).Text = prefsText;
            ((LabelElement)customPlay.Elements[13]).Text = observer.TempSet.MissionAim;
            game.GoToMode("custom_play");
        }
        //
        public static void AbortCustom(Game1 game, Mode mode, ButtonElement element)
        {
            Mode customPlay = (Mode)game.Modes["custom_play"];
            ObserverElement observer = (ObserverElement)(customPlay.
                Elements[customPlay.Elements.Length - 2]);
            observer.CampState = CampaighnStatus.Defeat;
            game.GoToMode("custom_play");
        }

        public static void ChangeAddition (Game1 game, Mode mode, ButtonElement element)
        {
            MissionInfoElement missionInfo = null;
            SpriteButtonElement additionButton = null;
            string additionName = ((LabelElement)mode.Elements[mode.Elements.Length - 1]).Text;
            for(int i = 0; i<mode.Parent.Parent.Elements.Length;i++)
            {
                if (mode.Parent.Parent.Elements[i].Name == "mission_info") missionInfo = (MissionInfoElement)mode.Parent.Parent.Elements[i];
                if (mode.Parent.Parent.Elements[i].Name == "addition"+additionName) additionButton = (SpriteButtonElement)mode.Parent.Parent.Elements[i];
            }
            int additionNumber = int.Parse(additionName);
            missionInfo.FirstPlayerReserves[2 + additionNumber] = (ReserveUnit)game.Natives["res_" + ((LabelElement)mode.Parent.Elements[2]).Text];
            additionButton.SpriteName = "icon_menu_" + missionInfo.FirstPlayerReserves[2 + additionNumber].Name;
            game.GoToMode(mode.Parent.Parent);
        }

        public static void OpenChangeAddition1Menu (Game1 game, Mode mode, ButtonElement element)
        {
            Mode nextMode = (Mode)game.Modes[mode.Name + "_reserve_choice"];
            ((LabelElement)nextMode.Elements[nextMode.Elements.Length - 1]).Text = "1";
            CollectionElement<ReserveUnit> collection = (CollectionElement<ReserveUnit>)nextMode.Elements[3];
            collection.Elements.Clear();
            collection.Elements.Add(null);
            for (int i = 0; i < game.MainProfile.Race.AdditionUnits.Count;i++ )
            {
                collection.Elements.Add((ReserveUnit)game.Natives["res_" + game.MainProfile.Race.AdditionUnits[i]]);
            }
            MissionInfoElement mission = null;
            for (int i = 0; i < mode.Elements.Length;i++ )
            {
                if (mode.Elements[i].Name == "mission_info")
                {
                    mission = (MissionInfoElement)mode.Elements[i];
                }
            }
            collection.TempElement = -1;
            collection.LockedElements[0] = -1;
            for (int i = 0; i < collection.Elements.Count;i++ )
            {
                if(mission.FirstPlayerReserves[3]!=null && collection.Elements[i]!=null && 
                    collection.Elements[i].Name == mission.FirstPlayerReserves[3].Name)
                {
                    collection.TempElement = i;
                }
                if (mission.FirstPlayerReserves[4] != null && collection.Elements[i]!=null && 
                    collection.Elements[i].Name == mission.FirstPlayerReserves[4].Name)
                {
                    collection.LockedElements[0] = i;
                }
            }
            game.GoToMode(nextMode);
        }

        public static void OpenChangeAddition2Menu(Game1 game, Mode mode, ButtonElement element)
        {
            Mode nextMode = (Mode)game.Modes[mode.Name + "_reserve_choice"];
            ((LabelElement)nextMode.Elements[nextMode.Elements.Length - 1]).Text = "2";
            CollectionElement<ReserveUnit> collection = (CollectionElement<ReserveUnit>)nextMode.Elements[3];
            collection.Elements.Clear();
            collection.Elements.Add(null);
            for (int i = 0; i < game.MainProfile.Race.AdditionUnits.Count; i++)
            {
                collection.Elements.Add((ReserveUnit)game.Natives["res_" + game.MainProfile.Race.AdditionUnits[i]]);
            }
            MissionInfoElement mission = null;
            for (int i = 0; i < mode.Elements.Length; i++)
            {
                if (mode.Elements[i].Name == "mission_info")
                {
                    mission = (MissionInfoElement)mode.Elements[i];
                }
            }
            collection.TempElement = -1;
            collection.LockedElements[0] = -1;
            for (int i = 0; i < collection.Elements.Count; i++)
            {
                if (mission.FirstPlayerReserves[4] != null && collection.Elements[i] != null &&
                    collection.Elements[i].Name == mission.FirstPlayerReserves[4].Name)
                {
                    collection.TempElement = i;
                }
                if (mission.FirstPlayerReserves[3] != null && collection.Elements[i] != null &&
                    collection.Elements[i].Name == mission.FirstPlayerReserves[3].Name)
                {
                    collection.LockedElements[0] = i;
                }
            }
            game.GoToMode(nextMode);
        }
        //
        public static void ShowDrawTileMenu (Game1 game, Mode mode, ButtonElement element)
        {
            Mode nextMode = (Mode)game.Modes[mode.Parent.Name + "_drawTile_menu"];
            Mission mission = ((MissionInfoElement)mode.Elements[mode.Elements.Length - 1]).TempMission;
            ((DrawTileElement)nextMode.Elements[0]).UpdateElementForNewMission(mission);
            ((DrawTileElement)nextMode.Elements[0]).BrushSize = -1;
            ButtonElement.ChangeBrushSize(game, nextMode, element);
            ButtonElement.ChangeColorToGrass(game, nextMode, element);
            if (mode.Parent.Name == "tutorial_play")
            {
                if (mission.Name == "draw_tutorial")
                {
                    nextMode.Elements[nextMode.Elements.Length - 2].Visible = true;
                    ((LabelElement)nextMode.Elements[nextMode.Elements.Length - 2]).Text = "draw_tutorial_message_choise";
                    nextMode.Elements[nextMode.Elements.Length - 3].Visible = true;
                    nextMode.Elements[nextMode.Elements.Length - 4].Visible = true;
                    nextMode.Elements[4].Visible = false;
                }
                else
                {
                    nextMode.Elements[nextMode.Elements.Length - 2].Visible = false;
                    nextMode.Elements[nextMode.Elements.Length - 3].Visible = false;
                    nextMode.Elements[nextMode.Elements.Length - 4].Visible = false;
                    nextMode.Elements[4].Visible = true;
                }
            }
            game.GoToMode(nextMode);
        }

        public static void StartCustomGame (Game1 game, Mode mode, ButtonElement element)
        {
            Mode nextMode = (Mode)game.Modes["custom_game"];
            GameElement gameElement = (GameElement)nextMode.Elements[0];
            DrawTileElement tileElement = (DrawTileElement)mode.Elements[0];
            MissionInfoElement missionElement = (MissionInfoElement)mode.Elements[mode.Elements.Length - 1];
            string[,] tileSet = new string[tileElement.TileSet.GetLength(0),tileElement.TileSet.GetLength(1)];
            for(int x = 0; x<tileSet.GetLength(0);x++)
            {
                for(int y = 0; y<tileSet.GetLength(1);y++)
                {
                    tileSet[x,y] = tileElement.TileSet[x,y].Name;
                }
            }
            gameElement.UpdateElementForFirstUsing(game, missionElement, tileSet, new Random(), GameElement.CustomWinLoose);
            gameElement.ChangeHudIcons(game, nextMode);
            //HudUpdate
            game.GoToMode("custom_game");
        }

        public static void GoToCustomPlay (Game1 game, Mode mode, ButtonElement element)
        {
                game.GoToMode("custom_play");
        }
        //ColorsAndDrawTileForCustom
        public static void ShowTileInfo (Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode(mode.Name + "_info");
        }

        public static void ChangeBrushSize (Game1 game, Mode mode, ButtonElement element)
        {
            ((DrawTileElement)mode.Elements[0]).BrushSize++;
            if (((DrawTileElement)mode.Elements[0]).BrushSize > 4) ((DrawTileElement)mode.Elements[0]).BrushSize = 0;
            ((LabelElement)mode.Elements[21]).Text = (((DrawTileElement)mode.Elements[0]).BrushSize+1).ToString();
        }

        public static void ChangeColorToGrass (Game1 game, Mode mode, ButtonElement element)
        {
            ((DrawTileElement)mode.Elements[0]).SetBrushFromName("grass");
            ((SpriteElement)mode.Elements[18]).Color = ((DrawTileElement)mode.Elements[0]).TileBrush.Color;
            ((ButtonElement)mode.Elements[20]).Text = game.Id2Str(((DrawTileElement)mode.Elements[0]).TileBrush.Name);
            Mode nextMode = (Mode)game.Modes[mode.Name+"_info"];
            ((LabelElement)nextMode.Elements[2]).Text = ((DrawTileElement)mode.Elements[0]).TileBrush.Name;
            ((LabelElement)nextMode.Elements[3]).Text = ((DrawTileElement)mode.Elements[0]).TileBrush.Name+"_description";
        }

        public static void ChangeColorToForest(Game1 game, Mode mode, ButtonElement element)
        {
            ((DrawTileElement)mode.Elements[0]).SetBrushFromName("forest");
            ((SpriteElement)mode.Elements[18]).Color = ((DrawTileElement)mode.Elements[0]).TileBrush.Color;
            ((ButtonElement)mode.Elements[20]).Text = game.Id2Str(((DrawTileElement)mode.Elements[0]).TileBrush.Name);
            Mode nextMode = (Mode)game.Modes[mode.Name + "_info"];
            ((LabelElement)nextMode.Elements[2]).Text = ((DrawTileElement)mode.Elements[0]).TileBrush.Name;
            ((LabelElement)nextMode.Elements[3]).Text = ((DrawTileElement)mode.Elements[0]).TileBrush.Name + "_description";
        }

        public static void ChangeColorToMagic(Game1 game, Mode mode, ButtonElement element)
        {
            ((DrawTileElement)mode.Elements[0]).SetBrushFromName("magic");
            ((SpriteElement)mode.Elements[18]).Color = ((DrawTileElement)mode.Elements[0]).TileBrush.Color;
            ((ButtonElement)mode.Elements[20]).Text = game.Id2Str(((DrawTileElement)mode.Elements[0]).TileBrush.Name);
            Mode nextMode = (Mode)game.Modes[mode.Name + "_info"];
            ((LabelElement)nextMode.Elements[2]).Text = ((DrawTileElement)mode.Elements[0]).TileBrush.Name;
            ((LabelElement)nextMode.Elements[3]).Text = ((DrawTileElement)mode.Elements[0]).TileBrush.Name + "_description";
        }
        public static void ChangeColorToRuins(Game1 game, Mode mode, ButtonElement element)
        {
            ((DrawTileElement)mode.Elements[0]).SetBrushFromName("ruins");
            ((SpriteElement)mode.Elements[18]).Color = ((DrawTileElement)mode.Elements[0]).TileBrush.Color;
            ((ButtonElement)mode.Elements[20]).Text = game.Id2Str(((DrawTileElement)mode.Elements[0]).TileBrush.Name);
            Mode nextMode = (Mode)game.Modes[mode.Name + "_info"];
            ((LabelElement)nextMode.Elements[2]).Text = ((DrawTileElement)mode.Elements[0]).TileBrush.Name;
            ((LabelElement)nextMode.Elements[3]).Text = ((DrawTileElement)mode.Elements[0]).TileBrush.Name + "_description";
        }
        public static void ChangeColorToShallow(Game1 game, Mode mode, ButtonElement element)
        {
            ((DrawTileElement)mode.Elements[0]).SetBrushFromName("shallow");
            ((SpriteElement)mode.Elements[18]).Color = ((DrawTileElement)mode.Elements[0]).TileBrush.Color;
            ((ButtonElement)mode.Elements[20]).Text = game.Id2Str(((DrawTileElement)mode.Elements[0]).TileBrush.Name);
            Mode nextMode = (Mode)game.Modes[mode.Name + "_info"];
            ((LabelElement)nextMode.Elements[2]).Text = ((DrawTileElement)mode.Elements[0]).TileBrush.Name;
            ((LabelElement)nextMode.Elements[3]).Text = ((DrawTileElement)mode.Elements[0]).TileBrush.Name + "_description";
        }
        //HUD

        public static void GoToContext(Game1 game, Mode mode, ButtonElement element)
        {
            string menuName = mode.Name + "_context_menu";
            game.GoToMode(menuName);
        }

        //Custom_play

        public static void CheckAbortForCustom (Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode("custom_play_abort_menu");
        }

        public static void Forfeit (Game1 game, Mode mode, ButtonElement element)
        {
            //OpenMainMode(game, mode, element);
            GameElement elem = (GameElement)mode.Parent.Elements[0];
            elem.ActionOnWin(game, mode.Parent, elem, Winner.No);
        }
        //
        public static void OpenMainMode(Game1 game, Mode mode, ButtonElement element)
        {game.GoToMode("main");}
        //
        //Campaighn
        public static void ContinueChapter(Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode("campaighn_play");
        }


        public static void StartChapter (Game1 game, Mode mode, ButtonElement element)
        {
            int temp = int.Parse(element.Name);
            Chapter tempChapter = game.MainProfile.MissionsSets[temp];
            if (tempChapter.NativeSet != null)
            {
                game.MainProfile.TempSet = temp;
                Mode customPlay = (Mode)game.Modes["campaighn_play"];
                ObserverElement oldObserver = (ObserverElement)(customPlay).
                    Elements[(customPlay).Elements.Length - 2];
                oldObserver.GenerateNewSet(game, game.MainProfile.Difficulty, MissionSize.sole, game.MainProfile.Progress, tempChapter.NativeSet);
                oldObserver.CampState = CampaighnStatus.Process;
                ((SpriteElement)customPlay.Elements[4]).SpriteName = "icon_menu_" + game.MainProfile.Race.MainUnits[0];
                ((SpriteElement)customPlay.Elements[5]).SpriteName = "icon_menu_" + game.MainProfile.Race.MainUnits[1];
                ((SpriteElement)customPlay.Elements[6]).SpriteName = "icon_menu_" + game.MainProfile.Race.MainUnits[2];
                ((SpriteButtonElement)customPlay.Elements[8]).SpriteName = "icon_menu_" +
                    (oldObserver.AdditionUnit1 == "" ? "nothing" : oldObserver.AdditionUnit1);
                ((SpriteButtonElement)customPlay.Elements[9]).SpriteName = "icon_menu_" +
                    (oldObserver.AdditionUnit1 == "" ? "nothing" : oldObserver.AdditionUnit2);

                ((LabelElement)customPlay.Elements[12]).Text = oldObserver.TempSet.MissionAim + "_descr";
                ((LabelElement)customPlay.Elements[13]).Text = oldObserver.TempSet.MissionAim;
                game.GoToMode("campaighn_play");
            }
        }

        public static void ContinueTutorial(Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode("tutorial_play");
        }

        public static void StartTutorial (Game1 game, Mode mode, ButtonElement element)
        {
            game.Help = true;
            int temp = int.Parse(element.Name);
            Chapter tempChapter = game.MainProfile.MissionsSets[temp];
            if (tempChapter.NativeSet != null)
            {
                game.MainProfile.TempSet = temp; 
                Mode customPlay = (Mode)game.Modes["tutorial_play"];
                MissionInfoElement info = (MissionInfoElement)(customPlay.Elements[customPlay.Elements.Length - 3]);
                info.FirstPlayerReserves[0] = new ReserveUnit((ReserveUnit)game.Natives["res_" + game.MainProfile.Race.MainUnits[0]]);
                info.FirstPlayerReserves[1] = new ReserveUnit((ReserveUnit)game.Natives["res_" + game.MainProfile.Race.MainUnits[1]]);
                info.FirstPlayerReserves[2] = new ReserveUnit((ReserveUnit)game.Natives["res_" + game.MainProfile.Race.MainUnits[2]]);
                info.FirstPlayerReserves[3] = null;
                info.FirstPlayerReserves[4] = null;
                ObserverElement oldObserver = (ObserverElement)(customPlay).
                    Elements[(customPlay).Elements.Length - 2];
                oldObserver.GenerateNewSet(game, game.MainProfile.Difficulty, MissionSize.sole, game.MainProfile.Progress, tempChapter.NativeSet);
                oldObserver.CampState = CampaighnStatus.Process;
                ((SpriteElement)customPlay.Elements[4]).SpriteName = "icon_menu_" + game.MainProfile.Race.MainUnits[0];
                ((SpriteElement)customPlay.Elements[5]).SpriteName = "icon_menu_" + game.MainProfile.Race.MainUnits[1];
                ((SpriteElement)customPlay.Elements[6]).SpriteName = "icon_menu_" + game.MainProfile.Race.MainUnits[2];
                ((SpriteButtonElement)customPlay.Elements[8]).SpriteName = "icon_menu_" +
                    (oldObserver.AdditionUnit1 == "" ? "nothing" : oldObserver.AdditionUnit1);
                ((SpriteButtonElement)customPlay.Elements[9]).SpriteName = "icon_menu_" +
                    (oldObserver.AdditionUnit1 == "" ? "nothing" : oldObserver.AdditionUnit2);
                ((LabelElement)customPlay.Elements[12]).Text = oldObserver.TempSet.MissionAim + "_descr";
                ((LabelElement)customPlay.Elements[13]).Text = oldObserver.TempSet.MissionAim;
                game.GoToMode("tutorial_play");
            }
        }

        public static void StartTutorialGame (Game1 game, Mode mode, ButtonElement element)
        {
            Mode nextMode = (Mode)game.Modes["tutorial_game"];
            GameElement gameElement = (GameElement)nextMode.Elements[0];
            MissionInfoElement missionElement = (MissionInfoElement)nextMode.Elements[nextMode.Elements.Length - 1];
            string[,] tileSet;
            if (mode.Elements[0].ToString() == "DrawTile")
            {
                DrawTileElement tileElement = (DrawTileElement)mode.Elements[0];
                tileSet = new string[tileElement.TileSet.GetLength(0), tileElement.TileSet.GetLength(1)];
                for (int x = 0; x < tileSet.GetLength(0); x++)
                {
                    for (int y = 0; y < tileSet.GetLength(1); y++)
                    {
                        tileSet[x, y] = tileElement.TileSet[x, y].Name;
                    }
                }
            }
            else
            {

                tileSet = new string[missionElement.TempMission.TileSet.GetLength(0), missionElement.TempMission.TileSet.GetLength(1)];
                for (int x = 0; x < tileSet.GetLength(0); x++)
                {
                    for (int y = 0; y < tileSet.GetLength(1); y++)
                    {
                        tileSet[x, y] = missionElement.TempMission.TileSet[x, y];
                    }
                }
            }
            gameElement.UpdateElementForFirstUsing(game, missionElement, tileSet, new Random(), SceneMethods.TutorialWinLoose);
            gameElement.ChangeHudIcons(game, nextMode);
            //HudUpdate
            game.GoToMode("tutorial_game");
        }
        
        public static void AbortTutorialQuestion (Game1 game, Mode mode, ButtonElement element)
        {
            game.Help = true;
            OpenPlayMode(game, mode, element);
        }

        public static void CheckAbortForCampaighn(Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode("campaighn_play_abort_menu");
        }

        public static void CheckAbortForTutorial(Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode("tutorial_play_abort_menu");
        }
        //
        public static void GoBack(Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode(mode.Parent);
        }

        public static void ExitGame(Game1 game, Mode mode, ButtonElement element)
        {
            game.Exit();
        }
        */
    }
}
