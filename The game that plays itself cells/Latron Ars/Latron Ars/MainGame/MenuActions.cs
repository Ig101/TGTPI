using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TGTPI.Engine;

namespace TGTPI
{
    static class MenuActions
    {
        public static void OpenPlayMode(Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode("game_play");
            
        }

        public static void SkipTutorial(Game1 game, Mode mode, ButtonElement element)
        {
            ObserverElement observer = (ObserverElement)((Mode)game.Modes["game_play"]).Elements[6];
            observer.TempSet.Missions[0][0].Mission.Completed = true;
            observer.TempSet.Missions[1][0].Mission.Completed = true;
            observer.TempSet.Missions[2][0].Mission.Completed = true;
            observer.TempSet.Missions[3][0].Mission.Completed = true;
            observer.UpdateSet();
            game.GoToMode("game_play");
        }

        public static void OpenPlayModeFromMain(Game1 game, Mode mode, ButtonElement element)
        {
            if (game.Help)
            {
                game.Help = false;
                game.GoToMode("main_tutorial_choice");
            }
            else
            {
                game.GoToMode("game_play");
            }

        }

        public static void ReturnInPlayMode (Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToLoadingMode(new object[] { game, "game_play" }, Game1.LoadData);
        }

        public static void ReturnInRewardMode(Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToLoadingMode(new object[] { game, "game_play_reward_menu" }, Game1.LoadData);
        }

        public static void DeleteCrusade (Game1 game, Mode mode, ButtonElement element)
        {
            game.MainProfile.Crusades.RemoveAt(game.MainProfile.TempCrusade);
            game.MainProfile.TempCrusade = 0;
            game.GoToLoadingMode(new object[] { game, "game_play" }, Game1.ChangeCrusade);
        }

        public static void CreateNormalCrusade(Game1 game, Mode mode, ButtonElement element)
        {
            game.MainProfile.Crusades.Add(new Crusade(MissionDifficulty.normal, game.r.Next() - 10000000, 0, MissionCreators.simple,0));
            game.MainProfile.TempCrusade = game.MainProfile.Crusades.Count - 1;
            game.GoToLoadingMode(new object[] { game, "game_play" }, Game1.ChangeCrusade);
        }

        public static void CreateHardCrusade(Game1 game, Mode mode, ButtonElement element)
        {
            game.MainProfile.Crusades.Add(new Crusade(MissionDifficulty.hard, game.r.Next() - 10000000, 0, MissionCreators.simple,0));
            game.MainProfile.TempCrusade = game.MainProfile.Crusades.Count - 1;
            game.GoToLoadingMode(new object[] { game, "game_play" }, Game1.ChangeCrusade);
        }

        public static void CreateDeadlyCrusade(Game1 game, Mode mode, ButtonElement element)
        {
            game.MainProfile.Crusades.Add(new Crusade(MissionDifficulty.deadly, game.r.Next() - 10000000, 0, MissionCreators.simple,0));
            game.MainProfile.TempCrusade = game.MainProfile.Crusades.Count - 1;
            game.GoToLoadingMode(new object[] { game, "game_play" }, Game1.ChangeCrusade);
        }

        public static void CrusadesButton (Game1 game, Mode mode, ButtonElement element)
        {
            string[] strs = element.Name.Split(new char[] { '_' });
            int number = int.Parse(strs[1]);
            string name = strs[0];
            switch(name)
            {
                case "add":
                    Mode crusadeMenu = (Mode)game.Modes["game_play_new_crusade_menu"];
                    switch(game.MainProfile.MaxDifficulty)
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
                    break;
                case "remove":
                    Mode delCrusadeMenu = (Mode)game.Modes["game_play_delete_crusade_menu"];
                    delCrusadeMenu.TempElement = 5;
                    game.GoToMode(delCrusadeMenu);
                    break;
                case "goto":
                    game.MainProfile.TempCrusade = number;
                    game.GoToLoadingMode(new object[] { game, "game_play" }, Game1.ChangeCrusade);
                    break;
            }
        }

        public static void OpenChangeAddition1Menu(Game1 game, Mode mode, ButtonElement element)
        {
            Mode nextMode = (Mode)game.Modes[mode.Name + "_reserve_choice"];
            ((LabelElement)nextMode.Elements[nextMode.Elements.Length - 1]).Text = "1";
            CollectionElement<ReserveUnit> collection = (CollectionElement<ReserveUnit>)nextMode.Elements[3];
            collection.Elements.Clear();
            collection.Elements.Add(null);
            for (int i = 0; i < game.MainProfile.Race.AdditionUnits.Count; i++)
            {
                collection.Elements.Add((ReserveUnit)game.Natives["res_" + game.MainProfile.Race.AdditionUnits[i]]);
            }
            MissionInfoElement mission = (MissionInfoElement)((Mode)game.Modes["game_container"]).Elements[1];
            collection.TempElement = -1;
            collection.LockedElements[0] = -1;
            for (int i = 0; i < collection.Elements.Count; i++)
            {
                if (mission.FirstPlayerReserves[3] != null && collection.Elements[i] != null &&
                    collection.Elements[i].Name == mission.FirstPlayerReserves[3].Name)
                {
                    collection.TempElement = i;
                }
                if (mission.FirstPlayerReserves[4] != null && collection.Elements[i] != null &&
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
            MissionInfoElement mission = (MissionInfoElement)((Mode)game.Modes["game_container"]).Elements[1];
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

        public static void ChangeAddition(Game1 game, Mode mode, ButtonElement element)
        {
            MissionInfoElement missionInfo = (MissionInfoElement)((Mode)game.Modes["game_container"]).Elements[1];
            SpriteButtonElement additionButton = null;
            SpriteButtonElement additionButton2 = null;
            Mode gameMode = (Mode)game.Modes["game_play"];
            Mode missionMode = (Mode)game.Modes["game_play_mission_menu"];
            string additionName = ((LabelElement)mode.Elements[mode.Elements.Length - 1]).Text;
            for (int i = 0; i < gameMode.Elements.Length; i++)
            {
                if (gameMode.Elements[i].Name == "addition" + additionName) additionButton = (SpriteButtonElement)gameMode.Elements[i];
            }
            for (int i = 0; i < missionMode.Elements.Length; i++)
            {
                if (missionMode.Elements[i].Name == "addition" + additionName) additionButton2 = (SpriteButtonElement)missionMode.Elements[i];
            }
            int additionNumber = int.Parse(additionName);
            missionInfo.FirstPlayerReserves[2 + additionNumber] = (ReserveUnit)game.Natives["res_" + ((LabelElement)mode.Parent.Elements[2]).Text];
            additionButton.SpriteName = "icon_menu_" + missionInfo.FirstPlayerReserves[2 + additionNumber].Name;
            additionButton2.SpriteName = "icon_menu_" + missionInfo.FirstPlayerReserves[2 + additionNumber].Name;
            //
            if (missionInfo.TempMission.Name == "reserves_tutorial" && mode.Parent.Parent.Name == "mission_menu")
            {
                mode.Parent.Parent.Elements[4].Visible = (missionInfo.FirstPlayerReserves[3] != null &&
                    (missionInfo.FirstPlayerReserves[3].Name == "hero" || missionInfo.FirstPlayerReserves[3].Name == "cleric")) &&
                    (missionInfo.FirstPlayerReserves[4] != null &&
                    (missionInfo.FirstPlayerReserves[4].Name == "hero" || missionInfo.FirstPlayerReserves[4].Name == "cleric"));
            }
            //
            game.GoToMode(mode.Parent.Parent);
        }
        //
        public static void ShowDrawTileMenu(Game1 game, Mode mode, ButtonElement element)
        {
            if(mode.Name == "mission_menu")
            {
                mode.Elements[6].Visible = false;
                mode.Elements[7].Visible = false;
            }
            Mode nextMode = (Mode)game.Modes[mode.Parent.Name + "_drawTile_menu"];
            Mission mission = ((MissionInfoElement)mode.Elements[mode.Elements.Length - 1]).TempMission;
            ((DrawTileElement)nextMode.Elements[0]).UpdateElementForNewMission(mission);
            ((DrawTileElement)nextMode.Elements[0]).BrushSize = -1;
            ChangeBrushSize(game, nextMode, element);
            ChangeColorToGrass(game, nextMode, element);
            if (mission.Name == "draw_tutorial" || mission.Name == "real_tutorial")
            {
                nextMode.Elements[nextMode.Elements.Length - 2].Visible = true;
                ((LabelElement)nextMode.Elements[nextMode.Elements.Length - 2]).Text = mission.Name + "_message_choise";
                nextMode.Elements[nextMode.Elements.Length - 3].Visible = true;
                nextMode.Elements[nextMode.Elements.Length - 4].Visible = true;
                nextMode.Elements[4].Visible = mission.Name == "real_tutorial";
            }
            else
            {
                nextMode.Elements[nextMode.Elements.Length - 2].Visible = false;
                nextMode.Elements[nextMode.Elements.Length - 3].Visible = false;
                nextMode.Elements[nextMode.Elements.Length - 4].Visible = false;
                nextMode.Elements[4].Visible = true;
            }
            game.GoToMode(nextMode);
        }

        public static void StartGame (Game1 game, Mode mode, ButtonElement element)
        {
            Mode nextMode = (Mode)game.Modes["game"];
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
            for (int i = 1; i < 14; i++)
            {
                nextMode.Elements[i].Y = 2000;
            }
            /*gameElement.UpdateElementForFirstUsing(game, missionElement, tileSet, new Random(), SceneMethods.TutorialWinLoose);
            gameElement.ChangeHudIcons(game, nextMode);*/
            //HudUpdate
            game.GoToLoadingMode(new object[]{game,"game",gameElement, missionElement,tileSet}, Game1.LoadDataBeforeGame);
        }
        //
        public static void ShowTileInfo(Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode(mode.Name + "_info");
        }

        public static void ChangeBrushSize(Game1 game, Mode mode, ButtonElement element)
        {
            ((DrawTileElement)mode.Elements[0]).BrushSize++;
            if (((DrawTileElement)mode.Elements[0]).BrushSize > 4) ((DrawTileElement)mode.Elements[0]).BrushSize = 0;
            ((LabelElement)mode.Elements[21]).Text = (((DrawTileElement)mode.Elements[0]).BrushSize + 1).ToString();
        }

        public static void ChangeColorToGrass(Game1 game, Mode mode, ButtonElement element)
        {
            ((DrawTileElement)mode.Elements[0]).SetBrushFromName("grass");
            ((SpriteElement)mode.Elements[18]).Color = ((DrawTileElement)mode.Elements[0]).TileBrush.Color;
            ((ButtonElement)mode.Elements[20]).Text = game.Id2Str(((DrawTileElement)mode.Elements[0]).TileBrush.Name);
            Mode nextMode = (Mode)game.Modes[mode.Name + "_info"];
            ((LabelElement)nextMode.Elements[2]).Text = ((DrawTileElement)mode.Elements[0]).TileBrush.Name;
            ((LabelElement)nextMode.Elements[3]).Text = ((DrawTileElement)mode.Elements[0]).TileBrush.Name + "_description";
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

        //
        public static void Forfeit(Game1 game, Mode mode, ButtonElement element)
        {
            //OpenMainMode(game, mode, element);
            GameElement elem = (GameElement)mode.Parent.Elements[0];
            elem.Scene.RemoveAllWarlords();
            elem.ActionOnWin(game, mode.Parent, elem, Winner.No);
        }

        public static void GoToContext(Game1 game, Mode mode, ButtonElement element)
        {
            string menuName = mode.Name + "_context_menu";
            game.GoToMode(menuName);
        }
        //
        public static void OpenOptionsMode(Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode("settings");
        }

        public static void ChangeLanguage (Game1 game, Mode mode, ButtonElement element)
        {
            int number = int.Parse(element.Name)+1;
            if (number >= game.Languages.Count) number = 0;
            element.Name = number.ToString();
            element.Text = game.Id2Str(game.Languages[number]);
        }

        public static void ChangeResolution (Game1 game, Mode mode, ButtonElement element)
        {
            int number = int.Parse(element.Name) + 1;
            if (number > (((CheckBoxElement)mode.Elements[14]).Check?8:7)) number = 0;
            element.Name = number.ToString();
            if(((CheckBoxElement)mode.Elements[14]).Check)
            {
                game.Resolution= (Resolution)number;
            }
            else
            {
                game.WinResolution = (Resolution)number;
            }
            if (number == 8)
            {
                element.Text = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width + "x" +
                    GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height + " (" + game.Id2Str("yours") + ")";
            }
            else
            {
                element.Text = ((Resolution)number).ToString();
                element.Text = element.Text.Substring(1);
            }
            game.ChangeResolution();
        }

        public static void ChangeFullScreen (Game1 game, Mode mode, ButtonElement element)
        {
            CheckBoxElement elem = (CheckBoxElement)element;
            elem.Check = !elem.Check;
            int number = (int)(elem.Check ? game.Resolution : game.WinResolution);
            ((ButtonElement)mode.Elements[13]).Name = number.ToString();
            if (number == 8)
            {
                ((ButtonElement)mode.Elements[13]).Text = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width + "x" +
                    GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height + " (" + game.Id2Str("yours") + ")";
            }
            else
            {
                ((ButtonElement)mode.Elements[13]).Text = ((Resolution)number).ToString();
                ((ButtonElement)mode.Elements[13]).Text = ((ButtonElement)mode.Elements[13]).Text.Substring(1);
            }
            game.Fullscreen = !game.Fullscreen;
            game.ToggleFullScreen();
        }

        public static void ChangePostprocessing(Game1 game, Mode mode, ButtonElement element)
        {
            CheckBoxElement elem = (CheckBoxElement)element;
            elem.Check = !elem.Check;
        }

        public static void ChangeSpeed (Game1 game, Mode mode, SlideElement element)
        {

        }

        public static void ChangeMusicVolume(Game1 game, Mode mode, SlideElement element)
        {

        }

        public static void ChangeGeneralVolume(Game1 game, Mode mode, SlideElement element)
        {

        }
        //
        public static void ResetGame (Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToLoadingMode(new object[] { game, "main" }, Game1.ReloadLanguageAndGame);
            game.LanguageName = game.Languages[int.Parse(((ButtonElement)mode.Parent.Elements[11]).Name)];
            game.ResolutionToChange = game.Resolution;
            game.WinResolutionToChange = game.WinResolution;
            game.FullscreenToChange = game.Fullscreen;
            game.SaveConfig();
           /* ((ButtonElement)mode.Parent.Elements[11]).Name = languageNumber.ToString();
            ((ButtonElement)mode.Parent.Elements[11]).Text = game.Id2Str(game.LanguageName);
            ((CheckBoxElement)mode.Parent.Elements[14]).Check = game.Fullscreen;
            ((ButtonElement)mode.Parent.Elements[13]).Name = ((int)(game.Fullscreen ? game.Resolution : game.WinResolution)).ToString();
            ((ButtonElement)mode.Parent.Elements[13]).Text = game.GraphicsDevice.Viewport.Width + "x" + game.GraphicsDevice.Viewport.Height +
                (((game.Fullscreen ? game.Resolution : game.WinResolution) == Resolution.RYours) ?
                " (" + game.Id2Str("yours") + ")" :
                "");*/
        }

        public static void SkipReset (Game1 game, Mode mode, ButtonElement element)
        {
            game.Resolution = game.ResolutionToChange;
            game.WinResolution = game.WinResolutionToChange;
            if(game.Fullscreen!=game.FullscreenToChange)
            {
                game.ToggleFullScreen();
            }
            else
            {
                game.ChangeResolution();
            }
            game.Fullscreen = game.FullscreenToChange;
            int languageNumber = 0;
            for (int i = 0; i < game.Languages.Count; i++)
            {
                if (game.Languages[i] == game.LanguageName)
                {
                    languageNumber = i;
                    break;
                }
            }
            ((ButtonElement)mode.Parent.Elements[11]).Name = languageNumber.ToString();
            ((ButtonElement)mode.Parent.Elements[11]).Text = game.Id2Str(game.LanguageName);
            ((CheckBoxElement)mode.Parent.Elements[14]).Check = game.Fullscreen;
            ((ButtonElement)mode.Parent.Elements[13]).Name = ((int)(game.Fullscreen ? game.Resolution : game.WinResolution)).ToString();
            ((ButtonElement)mode.Parent.Elements[13]).Text = game.GraphicsDevice.Viewport.Width + "x" + game.GraphicsDevice.Viewport.Height +
                (((game.Fullscreen ? game.Resolution : game.WinResolution) == Resolution.RYours) ?
                " (" + game.Id2Str("yours") + ")" :
                "");
            game.SaveConfig();
            game.GoToMode("main");
        }

        public static void SaveAndReturn (Game1 game, Mode mode, ButtonElement element)
        {
            bool b = game.SaveConfig();
            if (b)
            {
                //game.LanguageName = game.LanguageToChange;
                //game.SaveConfig();
                //game.GoToMode("settings_reset_check");
                game.GoToLoadingMode(new object[] { game, "main" }, Game1.ReloadLanguageAndGame);
                game.LanguageName = game.Languages[int.Parse(((ButtonElement)mode.Elements[11]).Name)];
                game.ResolutionToChange = game.Resolution;
                game.WinResolutionToChange = game.WinResolution;
                game.FullscreenToChange = game.Fullscreen;
                game.SaveConfig();
            }
            else
            {
                game.GoToMode(mode.Parent);
            }
        }

        public static void GoToMain (Game1 game, Mode mode, ButtonElement element)
        {
            game.GoToMode("main");
        }

        public static void GoBack(Game1 game, Mode mode, ButtonElement element)
        {
            if(mode.Name == "mission_menu")
            {
                mode.Elements[6].Visible = false;
                mode.Elements[7].Visible = false;
            }
            game.GoToMode(mode.Parent);
        }

        public static void ExitGame(Game1 game, Mode mode, ButtonElement element)
        {
            game.Exit();
        }
    }
}
