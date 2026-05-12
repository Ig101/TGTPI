using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI.Engine
{
    static partial class SceneMethods
    {
        //
        public static void StartTask4(Scene battleField)
        {
            int[] array = battleField.FirstLord.CalculateReserve(
                battleField.FirstPlayer.ArmyCount);
            for (int i = 0; i < 5; i++)
            {
                if (battleField.FirstPlayer.Reserve[i] != null)
                {
                    if (i < 3)
                    {
                        battleField.FirstPlayer.Reserve[i].Number = array[i];
                    }
                    else
                    {
                        battleField.FirstPlayer.Reserve[i].Number =
                            Math.Max(1, battleField.FirstPlayer.ArmyCount / battleField.FirstPlayer.Reserve[i].MaxNumber);
                    }
                }
            }
            battleField.FirstLord.AssembleArmy(battleField.FirstPlayer.ArmyCount, battleField.FirstPlayer);
            //
            //battleField.SecondLord.Genes[1]
            array = battleField.SecondLord.CalculateReserve(battleField.SecondPlayer.ArmyCount);
            battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
            battleField.Flags = new int[1];
            for (int x = 23; x < battleField.Tiles.GetLength(0)-1; x++)
            {
                for (int y = 1; y < battleField.Tiles.GetLength(1)-1; y++)
                {
                    if (x < 2 || x > battleField.Tiles.GetLength(0) - 3 || y < 2 || y > battleField.Tiles.GetLength(1) - 3)
                    {
                        battleField.SetTile(x, y, "tile_forge_ceil");
                    }
                }
            }
        }

        //
        public static void Task1Update(Scene battleField)
        {
            if (battleField.FirstLord.Squads.Count == 0)
            {
                battleField.Messages.Clear();
                battleField.DeclareWinner(false);
            }
            switch(battleField.Flags[0])
            {
                case 0:
                    //Check
                    if (battleField.SecondLord.Squads.Count == 0)
                    {
                        battleField.Flags[0]++;
                    }
                    break;
                case 1:
                    //Summon
                    battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
                    battleField.PlaySound(-1, -1, -1, "undead_wave");
                    battleField.Timers.Add(new Timer(0.5f, MessageTimer, new object[] { battleField, 6f, "task1_warning" }));
                 /*   for (int i = 0; i < battleField.SecondLord.Squads.Count;i++ )
                    {
                        int xCor = (int)((battleField.SecondLord.Squads[i].Position.X + 0.5f) * Scene.tileSize);
                        int yCor = (int)((battleField.SecondLord.Squads[i].Position.Y + 0.5f) * Scene.tileSize);
                        battleField.CreateEffect(xCor, yCor, 0, 0.9f,
                            (Sprite)battleField.Natives["digging_effect"], 0.3f, 0, battleField.SecondLord, false);
                    }*/
                    battleField.Flags[0]++;
                    break;
                case 2:
                    //Check
                    if (battleField.SecondLord.Squads.Count == 0)
                    {
                        battleField.Flags[0]++;
                    }
                    break;
                case 3:
                    //Summon
                    battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
                    battleField.PlaySound(-1, -1, -1, "undead_wave");
                  /*  for (int i = 0; i < battleField.SecondLord.Squads.Count;i++ )
                    {
                        int xCor = (int)((battleField.SecondLord.Squads[i].Position.X + 0.5f) * Scene.tileSize);
                        int yCor = (int)((battleField.SecondLord.Squads[i].Position.Y + 0.5f) * Scene.tileSize);
                        battleField.CreateEffect(xCor, yCor, 0, 0.9f,
                            (Sprite)battleField.Natives["digging_effect"], 0.3f, 0, battleField.SecondLord, false);
                    }*/
                    battleField.Flags[0]++;
                    break;
                default:
                    StandartUpdate(battleField);
                    break;
            }
        }

        public static void Task2Update(Scene battleField)
        {
            if (battleField.FirstLord.Squads.Count == 0)
            {
                battleField.Messages.Clear();
                battleField.DeclareWinner(false);
            }
            switch (battleField.Flags[0])
            {
                case 0:
                    //Check
                    if (battleField.SecondLord.Squads.Count == 0)
                    {
                        battleField.Flags[0]++;
                    }
                    break;
                case 1:
                    //Summon
                    battleField.SecondLord.SetGenes(0, 1, 1, 0, 0);
                    battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
                    battleField.PlaySound(-1, -1, -1, "undead_wave");
                    /*   for (int i = 0; i < battleField.SecondLord.Squads.Count;i++ )
                       {
                           int xCor = (int)((battleField.SecondLord.Squads[i].Position.X + 0.5f) * Scene.tileSize);
                           int yCor = (int)((battleField.SecondLord.Squads[i].Position.Y + 0.5f) * Scene.tileSize);
                           battleField.CreateEffect(xCor, yCor, 0, 0.9f,
                               (Sprite)battleField.Natives["digging_effect"], 0.3f, 0, battleField.SecondLord, false);
                       }*/
                    battleField.Flags[0]++;
                    break;
                case 2:
                    //Check
                    if (battleField.SecondLord.Squads.Count == 0)
                    {
                        battleField.Flags[0]++;
                    }
                    break;
                case 3:
                    //Summon
                    battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
                    battleField.PlaySound(-1, -1, -1, "undead_wave");
                    /*  for (int i = 0; i < battleField.SecondLord.Squads.Count;i++ )
                      {
                          int xCor = (int)((battleField.SecondLord.Squads[i].Position.X + 0.5f) * Scene.tileSize);
                          int yCor = (int)((battleField.SecondLord.Squads[i].Position.Y + 0.5f) * Scene.tileSize);
                          battleField.CreateEffect(xCor, yCor, 0, 0.9f,
                              (Sprite)battleField.Natives["digging_effect"], 0.3f, 0, battleField.SecondLord, false);
                      }*/
                    battleField.Flags[0]++;
                    break;
                default:
                    StandartUpdate(battleField);
                    break;
            }
        }

        public static void Task3Update(Scene battleField)
        {
            if (battleField.FirstLord.Squads.Count == 0)
            {
                battleField.Messages.Clear();
                battleField.DeclareWinner(false);
            }
            switch (battleField.Flags[0])
            {
                case 0:
                    //Check
                    if (battleField.SecondLord.Squads.Count == 0)
                    {
                        battleField.Flags[0]++;
                    }
                    break;
                case 1:
                    //Summon
                    battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
                    battleField.PlaySound(-1, -1, -1, "undead_wave");
                    /*   for (int i = 0; i < battleField.SecondLord.Squads.Count;i++ )
                       {
                           int xCor = (int)((battleField.SecondLord.Squads[i].Position.X + 0.5f) * Scene.tileSize);
                           int yCor = (int)((battleField.SecondLord.Squads[i].Position.Y + 0.5f) * Scene.tileSize);
                           battleField.CreateEffect(xCor, yCor, 0, 0.9f,
                               (Sprite)battleField.Natives["digging_effect"], 0.3f, 0, battleField.SecondLord, false);
                       }*/
                    battleField.Flags[0]++;
                    break;
                case 2:
                    //Check
                    if (battleField.SecondLord.Squads.Count == 0)
                    {
                        battleField.Flags[0]++;
                    }
                    break;
                case 3:
                    //Summon
                    battleField.SecondLord.SetGenes(0, 0, 0, 1, 0);
                    battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
                    battleField.PlaySound(-1, -1, -1, "undead_wave");
                    /*  for (int i = 0; i < battleField.SecondLord.Squads.Count;i++ )
                      {
                          int xCor = (int)((battleField.SecondLord.Squads[i].Position.X + 0.5f) * Scene.tileSize);
                          int yCor = (int)((battleField.SecondLord.Squads[i].Position.Y + 0.5f) * Scene.tileSize);
                          battleField.CreateEffect(xCor, yCor, 0, 0.9f,
                              (Sprite)battleField.Natives["digging_effect"], 0.3f, 0, battleField.SecondLord, false);
                      }*/
                    battleField.Flags[0]++;
                    break;
                case 4:
                    //Check
                    if (battleField.SecondLord.Squads.Count == 0)
                    {
                        battleField.Flags[0]++;
                    }
                    break;
                case 5:
                    //Summon
                    battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
                    battleField.PlaySound(-1, -1, -1, "undead_wave");
                    /*  for (int i = 0; i < battleField.SecondLord.Squads.Count;i++ )
                      {
                          int xCor = (int)((battleField.SecondLord.Squads[i].Position.X + 0.5f) * Scene.tileSize);
                          int yCor = (int)((battleField.SecondLord.Squads[i].Position.Y + 0.5f) * Scene.tileSize);
                          battleField.CreateEffect(xCor, yCor, 0, 0.9f,
                              (Sprite)battleField.Natives["digging_effect"], 0.3f, 0, battleField.SecondLord, false);
                      }*/
                    battleField.Flags[0]++;
                    break;
                default:
                    StandartUpdate(battleField);
                    break;
            }
        }

        public static void Task4Update(Scene battleField)
        {
            if (battleField.FirstLord.Squads.Count == 0)
            {
                battleField.Messages.Clear();
                battleField.DeclareWinner(false);
            }
            switch (battleField.Flags[0])
            {
                case 0:
                    //Check
                    if (battleField.SecondLord.Squads.Count == 0)
                    {
                        battleField.Flags[0]++;
                    }
                    break;
                case 1:
                    //Summon
                    battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
                    battleField.PlaySound(-1, -1, -1, "forge_construction");
                    battleField.Flags[0]++;
                    break;
                case 2:
                    //Check
                    if (battleField.SecondLord.Squads.Count == 0)
                    {
                        battleField.Flags[0]++;
                    }
                    break;
                case 3:
                    //Summon
                    if (battleField.Tiles[26, 17].TempObject == null)
                    {
                        battleField.SecondLord.CreateSquad("crusher", 26, 17, Directions.Left, Role.Main);
                    }
                    else
                    {
                        bool b = false;
                        for(int x = -1; x<=1;x++)
                        {
                            for(int y=-1;y<=1;y++)
                            {
                                if(battleField.Tiles[26+x, 17+y].TempObject != null)
                                {
                                    battleField.SecondLord.CreateSquad("crusher", 26+x, 17+y, Directions.Left, Role.Main);
                                    b = true;
                                    break;
                                }
                            }
                            if (b) break;
                        }
                    }
                    battleField.SecondLord.AssembleArmy(3, battleField.SecondPlayer);
                    battleField.PlaySound(-1, -1, -1, "forge_construction");
                    battleField.Flags[0]++;
                    break;
                default:
                    if (battleField.SecondLord.Squads.Count == 0)
                    {
                        battleField.Timers.Add(new Timer(0.2f, MessageTimer, new object[] { battleField, 6f, "task4_warning" }));
                        battleField.Timers.Add(new Timer(6f, TutorialBattleTimer2, new object[] { battleField }));
                        /*battleField.Messages.Clear();
                        battleField.DeclareWinner(true);*/
                    }
                    break;
            }
        }



        ///////
        public static void Task4WinLoose(Game1 game, Mode mode, GameElement element, Winner winner)
        {
            Mode customPlay = (Mode)game.Modes["game_play"];
            Mission mission = ((MissionInfoElement)mode.Elements[mode.Elements.Length - 1]).TempMission;
            ObserverElement observer = (ObserverElement)customPlay.Elements[6];
            switch (winner)
            {
                case Winner.First:
                    game.PlaySound("victory", 1, 0);
                    if (game.MainProfile.Race.AdditionUnits.Find(x => x == "mortar") != null)
                    {
                        game.GoToMode("game_endGame_menu");
                    }
                    else
                    {
                        Mode rewardMenu = (Mode)game.Modes["game_play_reward_menu"];
                        ((LabelElement)rewardMenu.Elements[2]).Text = "mortar";
                        ((LabelElement)rewardMenu.Elements[4]).Text = "mortar_reward";
                        ((SpriteElement)rewardMenu.Elements[3]).SpriteName = "icon_menu_mortar";
                        game.MainProfile.Race.AdditionUnits.Add("mortar");
                        game.GoToMode("game_endGame_menu_reward");
                    }
                    game.MainProfile.Crusades[game.MainProfile.TempCrusade].Progress++;
                    break;
                case Winner.Second:
                    game.PlaySound("defeat", 1, 0);
                    game.GoToMode("game_endGame_menu");
                    game.MainProfile.Crusades[game.MainProfile.TempCrusade].DeathNumber++;
                    break;
                default:
                    game.MainProfile.Crusades[game.MainProfile.TempCrusade].DeathNumber++;
                    MenuActions.ReturnInPlayMode(game, mode, null);
                    break;
            }
            observer.UpdateSet();
        }
    }
}
