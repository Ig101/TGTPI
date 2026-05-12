using Microsoft.Xna.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI.Engine
{
    class Mission
    {
        public delegate void PreSceneAction(Scene battlefield);
        public delegate Scene CreateMissionScene(Mission mission, Hashtable natives, ReserveUnit[] nativeReserve,
            string race, string[,] tileSet, Player secondPlayerConfig, int firstPlayerArmySize,
            int firstPlayerLimit, float[] firstPlayerGenes, Color firstPlayerColor, Random r);

        string[,] tileSet;
        PreSceneAction action;
        PreSceneAction updateAction;
        CreateMissionScene sceneCreator;
        GameElement.WinLooseAction winLooseAction;
        Player secondPlayerConfig;
        int firstPlayerArmySize;
        int firstPlayerLimit;
        float[] firstPlayerGenes;
        Color firstPlayerColor;
        Rectangle[] armyPositions;
        MissionDifficulty difficulty;

        string name;
        bool completed;

        public GameElement.WinLooseAction WinLooseAction { get { return winLooseAction; } }
        public float[] FirstPlayerGenes { get { return firstPlayerGenes; } }
        public MissionDifficulty Difficulty { get { return difficulty; } }
        public Rectangle[] ArmyPositions { get { return armyPositions; } }
        public Color FirstPlayerColor { get { return firstPlayerColor; } }
        public int FirstPlayerArmySize { get { return firstPlayerArmySize; } }
        public int FirstPlayerLimit { get { return firstPlayerLimit; } }
        public bool Completed { get { return completed; } set { completed = value; } }
        public Player SecondPlayerConfig { get { return secondPlayerConfig; } }
        public string[,] TileSet { get { return tileSet; } }
        public string Name { get { return name; } }
        public CreateMissionScene SceneCreator { get { return sceneCreator; } }
        public PreSceneAction Action { get { return action; } }
        public PreSceneAction UpdateAction { get { return updateAction; } }

        public Mission (string name, CreateMissionScene sceneCreator, 
            PreSceneAction action, PreSceneAction updateAction, GameElement.WinLooseAction winLooseAction,
            string[,] tileSet, Player secondPlayerConfig,
            int firstPlayerArmySize, int firstPlayerLimit, float[] firstPlayerGenes, 
            Color firstPlayerColor, Rectangle[] armyPositions, MissionDifficulty difficulty)
        {
            this.winLooseAction = winLooseAction;
            this.firstPlayerGenes = firstPlayerGenes;
            this.difficulty = difficulty;
            this.armyPositions = armyPositions;
            this.firstPlayerColor = firstPlayerColor;
            this.firstPlayerLimit = firstPlayerLimit;
            this.firstPlayerArmySize = firstPlayerArmySize;
            this.name = name;
            this.sceneCreator = sceneCreator;
            this.action = action;
            this.updateAction = updateAction;
            this.tileSet = tileSet;
            this.secondPlayerConfig = secondPlayerConfig;
            this.secondPlayerConfig.TileSet = tileSet;
        }
    }

    
}
