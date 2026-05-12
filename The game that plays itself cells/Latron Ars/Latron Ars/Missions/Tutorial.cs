using Microsoft.Xna.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TGTPI.Engine;

namespace TGTPI.Engine
{
    static partial class SceneMethods
    {

        //StartMethod
        public static void StartTestGame (Scene battleField)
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
           // battleField.FirstLord.AssembleArmy(battleField.FirstPlayer.ArmyCount, battleField.FirstPlayer);
           // battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
            battleField.FirstLord.CreateSquad("undead_warrior", 9, 17, Directions.Right, Role.Main);
            battleField.FirstLord.CreateSquad("undead_archer", 8, 15, Directions.Right, Role.Main);
            battleField.FirstLord.CreateSquad("undead_mage", 8, 19, Directions.Right, Role.Main);
            battleField.FirstLord.SetGenes(0, 0, 1, 0, 0);
           // battleField.FirstLord.AssembleArmy(3, battleField.FirstPlayer);
           // battleField.SecondLord.CreateSquad("order_archer", 25, 15, Directions.Left, Role.Main);
          //  battleField.SecondLord.CreateSquad("order_warrior", 25, 14, Directions.Left, Role.Main);
           // battleField.SecondLord.CreateSquad("order_warrior", 25, 16, Directions.Left, Role.Main);
           // battleField.FirstLord.Squads[0].Ai.State = State.Find;
            battleField.Flags = new int[1];
        }

        //
        public static void StartTutorialBattleGame(Scene battleField)
        {
            for (int x = 0; x < battleField.Tiles.GetLength(0); x++)
            {
                for (int y = 0; y < battleField.Tiles.GetLength(1); y++)
                {
                    if (x < 2 || x > battleField.Tiles.GetLength(0) - 3 || y < 2 || y > battleField.Tiles.GetLength(1) - 3)
                    {
                        battleField.SetTile(x, y, "tile_ruins_ceil");
                    }
                  /*  else if (x < 3 || x > battleField.Tiles.GetLength(0) - 4 || y < 3 || y > battleField.Tiles.GetLength(1) - 4)
                    {
                        battleField.SetTile(x, y, "tile_ruins");
                    }
                    else
                    {
                        battleField.SetTile(x, y, "tile_ground");
                    }*/
                }
            }
            //
            for (int i = 0; i < 3; i++)
            {
                if (battleField.FirstPlayer.Reserve[i] != null)
                {
                    battleField.FirstPlayer.Reserve[i].Number = 0;
                }
            }
            for (int i = 3; i < 5; i++)
            {
                battleField.FirstPlayer.Reserve[i] = null;
            }
            battleField.FirstLord.AssembleArmy(battleField.FirstPlayer.ArmyCount, battleField.FirstPlayer);
            battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
            battleField.FirstLord.SuspendThinking = true;
            battleField.Flags = new int[1];
            /*battleField.Messages.Add(new LogOnScene("tutorial_battle_script_start", true, Color.White, 6));
            battleField.PlaySound(-1,-1,-1, "new_message");*/
            battleField.Timers.Add(new Timer(1.6f, MessageTimer, new object[] {battleField, 10f, "tutorial_battle_script_start" }));
            battleField.Timers.Add(new Timer(7, TutorialBattleTimer0, new object[] { battleField }));
        }

        public static void StartTutorialDrawGame(Scene battleField)
        {
            int[] array = battleField.FirstLord.CalculateReserve(
                battleField.FirstPlayer.ArmyCount);
            for (int i = 0; i < 3; i++)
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
            for (int i = 3; i < 5; i++)
            {
                battleField.FirstPlayer.Reserve[i] = null;
            }
            battleField.FirstLord.AssembleArmy(battleField.FirstPlayer.ArmyCount, battleField.FirstPlayer);
            battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
           /* battleField.Messages.Add(new LogOnScene("tutorial_draw_script1", true, Color.White, 8));
            battleField.Messages.Add(new LogOnScene("tutorial_draw_script2", true, Color.White, 8));
            battleField.PlaySound(-1,-1,-1, "new_message");*/
            battleField.Timers.Add(new Timer(1.6f, MessageTimer, new object[] {battleField, 10f, "tutorial_draw_script" }));
            battleField.Timers.Add(new Timer(10f, TutorialBattleTimer2, new object[] { battleField }));
        }

        public static void StartTutorialReservesGame(Scene battleField)
        {
            int[] array = battleField.FirstLord.CalculateReserve(
                battleField.FirstPlayer.ArmyCount);
            for (int i = 0; i < 5; i++)
            {
                if (battleField.FirstPlayer.Reserve[i] != null)
                {
                    if (i < 3)
                    {
                        battleField.FirstPlayer.Reserve[i].Number = 0;
                    }
                    else
                    {
                        battleField.FirstPlayer.Reserve[i].Number =
                            Math.Max(1, battleField.FirstPlayer.ArmyCount / battleField.FirstPlayer.Reserve[i].MaxNumber);
                    }
                }
            }
            battleField.FirstLord.AssembleArmy(battleField.FirstPlayer.ArmyCount, battleField.FirstPlayer);
            battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
           /* battleField.Messages.Add(new LogOnScene("tutorial_reserves_script1", true, Color.White, 8));
            battleField.Messages.Add(new LogOnScene("tutorial_reserves_script2", true, Color.White, 8));
            battleField.PlaySound(-1,-1,-1, "new_message");*/
            battleField.Timers.Add(new Timer(1.6f, MessageTimer, new object[] {battleField,10f, "tutorial_reserves_script" }));
            battleField.Flags = new int[] { 2 };
        }

        public static void StartTutorialRealGame(Scene battleField)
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
            battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
            /*battleField.Messages.Add(new LogOnScene("tutorial_real_script", true, Color.White, 8));
            battleField.PlaySound(-1,-1,-1, "new_message");*/
            battleField.Timers.Add(new Timer(1.6f, MessageTimer, new object[] { battleField, 6f, "tutorial_real_script" }));
        }
        //UpdateMethod
        static void MessageTimer(object[] objs)
        {
            Scene battleField = (Scene)objs[0];
            float time = (float)objs[1];
            string[] messages = new string[objs.Length - 2];
            for (int i = 2; i < objs.Length;i++ )
            {
                messages[i - 2] = (string)objs[i];
            }
            for (int i = 0; i < messages.Length; i++)
            {
                battleField.Messages.Add(new LogOnScene(messages[i], true, Color.White, time,null));
            }
            battleField.PlaySound(-1, -1, -1, "new_message");
        }

        static void TutorialBattleTimer000 (object[] objs)
        {
            Scene battleField = (Scene)objs[0];
            battleField.SecondLord.CreateSquad(battleField.SecondPlayer.Reserve[2].Name, 30, 10, Directions.Left, Role.Summoned);
            battleField.SecondLord.CreateSquad(battleField.SecondPlayer.Reserve[2].Name, 30, 13, Directions.Left, Role.Summoned);
            battleField.SecondLord.CreateSquad(battleField.SecondPlayer.Reserve[2].Name, 30, 16, Directions.Left, Role.Summoned);
            battleField.SecondLord.CreateSquad(battleField.SecondPlayer.Reserve[2].Name, 30, 19, Directions.Left, Role.Summoned);
            battleField.FirstLord.SuspendThinking = false;
            battleField.SecondLord.SuspendThinking = false;
        }

        static void TutorialBattleTimer0 (object[] objs)
        {
            Scene battleField = (Scene)objs[0];
            battleField.Messages.Add(new LogOnScene("tutorial_battle_script_second", true, Color.White, 14, null));
            battleField.Timers.Add(new Timer(5, TutorialBattleTimer000, new object[] { battleField }));
        }

        static void TutorialBattleTimer1(object[] objs)
        {
            Scene battleField = (Scene)objs[0];
            battleField.Messages.Add(new LogOnScene("tutorial_battle_script_trap", true, Color.White, 12,null));
            battleField.PlaySound(-1,-1,-1, "new_message");
        }

        static void TutorialBattleTimer2(object[] objs)
        {
            Scene battleField = (Scene)objs[0];
            battleField.Messages.Clear();
            battleField.DeclareWinner(true);
        }

        static void TutorialBattleTimer3(object[] objs)
        {
            Scene battleField = (Scene)objs[0];
            if (battleField.SecondLord.Squads.Count > 0)
            {
                battleField.Messages.Add(new LogOnScene((string)objs[1], true, Color.White, 8,null));
                battleField.PlaySound(-1,-1,-1, "new_message");
                if ((bool)objs[2])
                {
                    if (battleField.FirstPlayer.Reserve[2].Number < 2) battleField.FirstPlayer.Reserve[2].Number = 2;
                }
                else
                {
                    battleField.FirstPlayer.Reserve[3].Number = 1;
                    battleField.FirstPlayer.Reserve[4].Number = 1;
                }
                int xl = 14;
                int yl = 14;
                while (battleField.Tiles[xl, yl].TempObject != null)
                {
                    xl++;
                    yl++;
                }
                battleField.RealCameraPositionX = 15 * Scene.tileSize/2;
                battleField.RealCameraPositionY = 15 * Scene.tileSize/2;
                ReserveUnit.SpawnScenarioUnit(battleField.FirstLord, xl, xl, battleField.FirstPlayer.Reserve[0].Name, Squad.StandartDamage);
            }
            battleField.Timers.Add(new Timer(1f, TutorialBattleTimer4, new object[] { battleField }));
        }
        
        static void TutorialBattleTimer4(object[] objs)
        {
            Scene battleField = (Scene)objs[0];
            battleField.Flags[0] = 2;
        }

        public static void TutorialBattleUpdate(Scene battleField)
        {
            switch(battleField.Flags[0])
            {
                case 0:
                    if(battleField.FirstLord.VisibleEnemies.Count>0)
                    {
                        battleField.Messages.Add(new LogOnScene("tutorial_battle_script_mages", true, Color.White, 11,null));
                        battleField.PlaySound(-1,-1,-1, "new_message");
                        battleField.RealCameraPositionX = 10.5f * Scene.tileSize;
                        battleField.RealCameraPositionY = 6.3f * Scene.tileSize;
                        battleField.Flags[0] = 1;
                    }
                    break;
                case 1:
                    if (battleField.SecondLord.Squads.Count==0)
                    {
                        battleField.Timers.Add(new Timer(0.5f, TutorialBattleTimer1, new object[] { battleField }));
                        for(int i = 0; i<battleField.FirstLord.Squads.Count;i++)
                        {
                            for (int k = 0; k < (i < 2 ? 1 : 2); k++)
                            {
                                int xl = -1;
                                int yl = -1;
                                for (int x = battleField.FirstLord.Squads[i].Position.X - 2; x <= battleField.FirstLord.Squads[i].Position.X + 2; x++)
                                {
                                    for (int y = battleField.FirstLord.Squads[i].Position.Y - 2; y <= battleField.FirstLord.Squads[i].Position.Y + 2; y++)
                                    {
                                        if (x >= 0 && y >= 0 && x < battleField.Tiles.GetLength(0) && y < battleField.Tiles.GetLength(1) &&
                                            !battleField.Tiles[x, y].Unbearable && battleField.Tiles[x, y].TempObject == null)
                                        {
                                            xl = x;
                                            yl = y;
                                            break;
                                        }
                                    }
                                    if (xl >= 0) break;
                                }
                                if (xl >= 0)
                                {
                                    ReserveUnit.SpawnScenarioUnit(battleField.SecondLord, xl, yl, battleField.SecondPlayer.Reserve[1].Name, Squad.StandartDamage);
                                }
                            }
                        }
                        battleField.FirstPlayer.Reserve[2].Number = 5;
                        battleField.Flags[0] = 4;
                        battleField.Timers.Add(new Timer(1f, TutorialBattleTimer4, new object[] { battleField }));
                    }
                    break;
                case 2:
                    if(battleField.SecondLord.Squads.Count==0)
                    {
                        battleField.Messages.Add(new LogOnScene("tutorial_battle_script_victory", true, Color.White, 6,null));
                        battleField.PlaySound(-1,-1,-1, "new_message");
                        battleField.Timers.Add(new Timer(4f, TutorialBattleTimer2, new object[] { battleField }));
                        battleField.Flags[0] = 4;
                    }
                    else if(battleField.FirstLord.Squads.Count==0)
                    {
                        battleField.Timers.Add(new Timer(0.5f, TutorialBattleTimer3, new object[] { battleField, "tutorial_battle_script_retell",true }));
                        battleField.PlaySound(-1,-1,-1, "new_message");
                        battleField.Flags[0] = 4;
                    }
                    break;
            }
        }

        public static void TutorialDrawUpdate(Scene battleField)
        {

        }

        public static void TutorialReservesUpdate(Scene battleField)
        {
            switch(battleField.Flags[0])
            {
                case 2:
                    if (battleField.SecondLord.Squads.Count == 0)
                    {
                        battleField.Messages.Add(new LogOnScene("tutorial_reserves_script_victory", true, Color.White, 6,null));
                        battleField.PlaySound(-1,-1,-1, "new_message");
                        battleField.Timers.Add(new Timer(4f, TutorialBattleTimer2, new object[] { battleField }));
                        battleField.Flags[0] = 4;
                    }
                    else if (battleField.FirstLord.Squads.Count == 0)
                    {
                        battleField.Timers.Add(new Timer(0.5f, TutorialBattleTimer3, new object[] { battleField, "tutorial_reserves_script_retell" ,false}));
                        battleField.PlaySound(-1,-1,-1, "new_message");
                        battleField.Flags[0] = 4;
                    }
                    break;
            }
        }
        //MissionSetGenerator
        public static MissionSet TutorialGenerator (Game1 game, MissionDifficulty difficulty, MissionSize size,
            int profileProgress)
        {
            Random r = new Random();
            MissionSet set = new MissionSet(new int[]{1,1,2,1}, 0, "tutorial");
            string[,] tileSet = new string[30, 30];
            for (int x = 0; x < 30; x++)
            {
                for (int y = 0; y < 30; y++)
                {
                    if (x < 1 || x > 28|| y < 1 || y > 28)
                    {
                        tileSet[x,y] = "ruins";
                    }
                    else
                    {
                        tileSet[x, y] = "ground";
                    }
                }
            }
            //MissionsContent
            Player secondPlayer;
            secondPlayer = new Player(Races.order.ToString(), new Color(255, 255, 0), Tactics.Order, null, 0,
                0, (ReserveUnit)game.Natives["res_order_warrior"], (ReserveUnit)game.Natives["res_order_archer"]
                , (ReserveUnit)game.Natives["res_order_mage"], (ReserveUnit)game.Natives["res_hero"], (ReserveUnit)game.Natives["res_cleric"], true,
                Warlord.CalculateAllocationDefault,Warlord.CalculateAllocationDefault);
            set.Missions[0][0] = new MissionsAndRequires(new Mission(
                "battle_tutorial", SceneMethods.CreateRandomScene, SceneMethods.StartTutorialBattleGame, SceneMethods.TutorialBattleUpdate, SceneMethods.TutorialWinLoose,
                tileSet, secondPlayer, 6, 10, new float[]{0,1,0,0,0}, new Color(0, 0, 255), new Rectangle[] { new Rectangle(4, 5, 6, 20) }, difficulty
                ), new int[] { },new Vector2(0.345f, 0.23f), "tutorial_selector",200);
            secondPlayer = new Player(Races.order.ToString(), new Color(255, 255, 0), Tactics.Order, null, 10,
                10, (ReserveUnit)game.Natives["res_order_warrior"], (ReserveUnit)game.Natives["res_order_archer"]
                , (ReserveUnit)game.Natives["res_order_mage"], null, null, true,
                Warlord.CalculateAllocationDefault, Warlord.CalculateAllocationDefault);
            tileSet = new string[30, 30];
            for (int x = 0; x < 30; x++)
            {
                for (int y = 0; y < 30; y++)
                {
                    tileSet[x, y] = "nothing";
                }
            }
            secondPlayer.SetGenes(0, 0.2f, 0.2f, 0.2f, 0);
            set.Missions[1][0] = new MissionsAndRequires(new Mission(
                "draw_tutorial", SceneMethods.CreateRandomScene, SceneMethods.StartTutorialDrawGame, SceneMethods.TutorialDrawUpdate, SceneMethods.TutorialWinLoose,
                tileSet, secondPlayer, 10, 10, new float[] { 0, 1, 1, 1, 0 }, new Color(0, 0, 255), new Rectangle[] { new Rectangle(4, 5, 6, 20) }, difficulty
                ), new int[] { 0 }, new Vector2(0.1f, 0.75f), "tutorial_selector",200);
            secondPlayer = new Player(Races.order.ToString(), new Color(255, 255, 0), Tactics.Order, null, 8,
                15, (ReserveUnit)game.Natives["res_order_warrior"], (ReserveUnit)game.Natives["res_order_archer"]
                , (ReserveUnit)game.Natives["res_order_mage"], null, null, true,
                Warlord.CalculateAllocationDefault, Warlord.CalculateAllocationDefault);
            set.Missions[2][0] = new MissionsAndRequires(new Mission(
                "reserves_tutorial", SceneMethods.CreateStandardScene, SceneMethods.StartTutorialReservesGame, SceneMethods.TutorialReservesUpdate, SceneMethods.TutorialWinLoose,
                tileSet, secondPlayer, 6, 10, new float[] { 0, 1, 0, 0, 0 }, new Color(0, 0, 255), new Rectangle[] { new Rectangle(4, 5, 6, 20) }, difficulty
                ), new int[] { 0 }, new Vector2(0.26f, 0.78f), "tutorial_selector",200);
            tileSet = new string[30, 30];
            for (int x = 0; x < 30; x++)
            {
                for (int y = 0; y < 30; y++)
                {
                     tileSet[x, y] = "nothing";
                }
            }
            Random rand = new Random(13556);
            for (int x = 0; x < 30; x++)
            {
                for (int y = 0; y < 30; y++)
                {
                    if (y < rand.Next(100) % 3 + 18 && y > rand.Next(100) % 3 + 12)
                    {
                        tileSet[x, y] = "ground";
                    }
                }
            }
            secondPlayer = new Player(Races.order.ToString(), new Color(255, 255, 0), Tactics.Order, null, 15,
                20, (ReserveUnit)game.Natives["res_order_warrior"], (ReserveUnit)game.Natives["res_order_archer"]
                , (ReserveUnit)game.Natives["res_order_mage"], (ReserveUnit)game.Natives["res_hero"], (ReserveUnit)game.Natives["res_cleric"], true,
                Warlord.CalculateAllocationDefault, Warlord.CalculateAllocationDefault);
            secondPlayer.SetGenes(0, 0, 1, 0, 0);
            set.Missions[3][0] = new MissionsAndRequires(new Mission(
                "real_tutorial", SceneMethods.CreateRandomScene, SceneMethods.StartTutorialRealGame, SceneMethods.StandartUpdate, SceneMethods.TutorialWinLoose,
                tileSet, secondPlayer, 6, 10, new float[] { 0, 1, 1, 1, 0 }, new Color(0, 0, 255), new Rectangle[] { new Rectangle(4, 5, 6, 20) }, difficulty
                ), new int[] { 0 }, new Vector2(0.513f, 0.83f), "tutorial_selector",200);
            secondPlayer = new Player("undead", new Color(255, 255, 0), Tactics.Order, null, 15,
                20, (ReserveUnit)game.Natives["res_undead_warrior"], (ReserveUnit)game.Natives["res_undead_archer"]
                , (ReserveUnit)game.Natives["res_undead_mage"], null,null, true,
                Warlord.CalculateAllocationDefault, Warlord.CalculateAllocationDefault);
            secondPlayer.SetGenes(0, 1, 1, 1, 0);
            set.Missions[2][1] = new MissionsAndRequires(new Mission(
                "defence", SceneMethods.CreateRandomScene, SceneMethods.StartTutorialRealGame, SceneMethods.StandartUpdate, SceneMethods.TutorialWinLoose,
                tileSet, secondPlayer, 10, 10, new float[] { 0, 1, 1, 1, 0 }, new Color(0, 0, 255), new Rectangle[] { new Rectangle(4, 5, 6, 20) }, difficulty
                ), new int[] { 0 }, new Vector2(0.512f, 0.283f), "hero_selector_empty",200);
            //
            return set;
        }
        //WinLooseMethod
        public static void TutorialWinLoose(Game1 game, Mode mode, GameElement element, Winner winner)
        {
            Mode customPlay = (Mode)game.Modes["game_play"];
            Mission mission = ((MissionInfoElement)mode.Elements[mode.Elements.Length - 1]).TempMission;
            ObserverElement observer = (ObserverElement)customPlay.Elements[6];
            switch (winner)
            {
                case Winner.First:
                    Mode winMenu = (Mode)game.Modes["game_win_menu"];
                    //((SpriteElement)winMenu.Elements[5]).Color = element.Player.Color;
                    game.PlaySound("victory", 1, 0);
                    game.GoToMode("game_endGame_menu");
                    mission.Completed = true;
                    break;
                case Winner.Second:
                    Mode looseMenu = (Mode)game.Modes["game_loose_menu"];
                    //((SpriteElement)looseMenu.Elements[4]).Color = element.Player.Color;
                    game.PlaySound("defeat", 1, 0);
                    game.GoToMode("game_endGame_menu");
                    break;
                default:
                    MenuActions.ReturnInPlayMode(game, mode, null);
                    //game.GoToMode("game_play");
                    break;
            }
            observer.UpdateSet();
        }

        public static void DummyWinLoose(Game1 game, Mode mode, GameElement element, Winner winner)
        {        }
    }
}
