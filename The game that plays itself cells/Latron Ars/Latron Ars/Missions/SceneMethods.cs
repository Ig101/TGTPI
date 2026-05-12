using Microsoft.Xna.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI.Engine
{
    static partial class SceneMethods
    {

        #region RandomGame
        public static Scene CreateRandomScene(Mission mission, Hashtable natives, ReserveUnit[] nativeReserve,
            string race, string[,] tileSet, Player secondPlayerConfig, int firstPlayerArmySize,
            int firstPlayerLimit, float[] firstPlayerGenes, Color firstPlayerColor, Random r)
        {
            //First
            Player firstPlayer = new Player(race, firstPlayerColor, Tactics.Order, r, firstPlayerArmySize,
                firstPlayerLimit, (ReserveUnit)nativeReserve[0], (ReserveUnit)nativeReserve[1],
                (ReserveUnit)nativeReserve[2], nativeReserve[3], nativeReserve[4], false,
                Warlord.CalculateAllocationStarter, Warlord.CalculateAllocationDefault);
            firstPlayer.TileSet = tileSet;
            firstPlayer.SetGenes(firstPlayerGenes[0], firstPlayerGenes[1], firstPlayerGenes[2], firstPlayerGenes[3], firstPlayerGenes[4]);
            //Second
            Player secondPlayer = new Player(secondPlayerConfig.Race, secondPlayerConfig.Color,
                secondPlayerConfig.Tactic, r, secondPlayerConfig.ArmyCount, secondPlayerConfig.Limit,
                secondPlayerConfig.Reserve[0], secondPlayerConfig.Reserve[1],
                secondPlayerConfig.Reserve[2], secondPlayerConfig.Reserve[3], secondPlayerConfig.Reserve[4], true,
                secondPlayerConfig.ArmyCreator, secondPlayerConfig.ReservesCreator);
            secondPlayer.SetGenes(secondPlayerConfig.GenesForWarlord[0], secondPlayerConfig.GenesForWarlord[1],
                secondPlayerConfig.GenesForWarlord[2], secondPlayerConfig.GenesForWarlord[3],
                secondPlayerConfig.GenesForWarlord[4]);
            //
            return new Scene(natives, firstPlayer, secondPlayer, mission, r.Next());
        }

        public static Scene CreateStandardScene(Mission mission, Hashtable natives, ReserveUnit[] nativeReserve,
            string race, string[,] tileSet, Player secondPlayerConfig, int firstPlayerArmySize,
            int firstPlayerLimit, float[] firstPlayerGenes, Color firstPlayerColor, Random r)
        {
            //First
            Player firstPlayer = new Player(race, firstPlayerColor, Tactics.Order, r, firstPlayerArmySize,
                firstPlayerLimit, (ReserveUnit)nativeReserve[0], (ReserveUnit)nativeReserve[1],
                (ReserveUnit)nativeReserve[2], nativeReserve[3], nativeReserve[4], false,
                Warlord.CalculateAllocationDefault, Warlord.CalculateAllocationDefault);
            firstPlayer.TileSet = tileSet;
            firstPlayer.SetGenes(firstPlayerGenes[0], firstPlayerGenes[1], firstPlayerGenes[2], firstPlayerGenes[3], firstPlayerGenes[4]);
            //Second
            Player secondPlayer = new Player(secondPlayerConfig.Race, secondPlayerConfig.Color,
                secondPlayerConfig.Tactic, r, secondPlayerConfig.ArmyCount, secondPlayerConfig.Limit,
                secondPlayerConfig.Reserve[0], secondPlayerConfig.Reserve[1],
                secondPlayerConfig.Reserve[2], secondPlayerConfig.Reserve[3], secondPlayerConfig.Reserve[4], true,
                secondPlayerConfig.ArmyCreator, secondPlayerConfig.ReservesCreator);
            secondPlayer.SetGenes(secondPlayerConfig.GenesForWarlord[0], secondPlayerConfig.GenesForWarlord[1],
                secondPlayerConfig.GenesForWarlord[2], secondPlayerConfig.GenesForWarlord[3],
                secondPlayerConfig.GenesForWarlord[4]);
            //
            return new Scene(natives, firstPlayer, secondPlayer, mission, r.Next());
        }

        public static void StartRandomGame(Scene battleField)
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
            for (int i = 0; i < 5; i++)
            {
                if (battleField.SecondPlayer.Reserve[i] != null)
                {
                    if (i < 3)
                    {
                        battleField.SecondPlayer.Reserve[i].Number = array[i];
                    }
                    else
                    {
                        battleField.SecondPlayer.Reserve[i].Number =
                            Math.Max(1, battleField.SecondPlayer.ArmyCount / battleField.SecondPlayer.Reserve[i].MaxNumber);
                    }
                }
            }
            battleField.SecondLord.AssembleArmy(battleField.SecondPlayer.ArmyCount, battleField.SecondPlayer);
            battleField.Flags = new int[1];
        }

        public static void StandartUpdate(Scene battleField)
        {
            if (battleField.FirstLord.Squads.Count == 0)
            {
                battleField.Messages.Clear();
                battleField.DeclareWinner(false);
            }
            else if (battleField.SecondLord.Squads.Count == 0)
            {
                battleField.Messages.Clear();
                battleField.DeclareWinner(true);
            }
        }

        public static void TestUpdate(Scene battleField)
        {

        }
        #endregion

        public static void CrusadeWinLoose(Game1 game, Mode mode, GameElement element, Winner winner)
        {
            Mode customPlay = (Mode)game.Modes["game_play"];
            Mission mission = ((MissionInfoElement)mode.Elements[mode.Elements.Length - 1]).TempMission;
            ObserverElement observer = (ObserverElement)customPlay.Elements[6];
            switch (winner)
            {
                case Winner.First:
                    game.PlaySound("victory", 1, 0);
                    game.GoToMode("game_endGame_menu");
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
