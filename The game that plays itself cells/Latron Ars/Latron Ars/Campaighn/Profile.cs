using Microsoft.Xna.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI.Engine
{

    struct RaceInfo
    {
        Races race;
        string[] mainUnits;
        List<string> additionUnits;

        public string[] MainUnits { get { return mainUnits; } }
        public Races Race { get { return race; } }
        public List<string> AdditionUnits { get { return additionUnits; } }

        public RaceInfo(Races race, string[] mainUnits)
        {
            this.mainUnits = mainUnits;
            this.race = race;
            this.additionUnits = new List<string>();
        }
    }

    class Crusade
    {
        public delegate Mission MissionCreator(Game1 game, Crusade crusade);

        MissionDifficulty difficulty;
        int seed;
        int progress;
        MissionCreators creator;
        int deathNumber;

        public int DeathNumber { get { return deathNumber; } set { deathNumber = value; } }
        public MissionCreator Creator {get{
            switch(creator)
            {
                default:
                    return Profile.GenerateMissionFromSeedAndProgress;
            }
        }}
        public MissionCreators CreatorNative { get { return creator; } set { creator = value; } }
        public MissionDifficulty Difficulty { get { return difficulty; } set { difficulty = value; } }
        public int Seed { get { return seed; } set { seed = value; } }
        public int Progress { get { return progress; } set {
            progress = value>Profile.maxProgress?Profile.maxProgress:value<-1?-1:value; } }

        public Crusade (MissionDifficulty difficulty, int seed, int progress, MissionCreators creator, int deathNumber)
        {
            this.difficulty = difficulty;
            this.seed = seed;
            this.progress = progress;
            this.creator = creator;
            this.deathNumber = deathNumber;
        }
    }

    class Profile
    {
        List<Crusade> crusades;
        int tempCrusade;
        MissionSet missionsSet;
        RaceInfo race;
        MissionDifficulty maxDifficulty;

        public MissionDifficulty MaxDifficulty { get { return maxDifficulty; } set { maxDifficulty = value; } }
        public List<Crusade> Crusades { get { return crusades; } }
        public int TempCrusade { get { return tempCrusade; } set { tempCrusade = value; } }
        public RaceInfo Race { get { return race; } set { race = value; } }
        public MissionSet MissionsSet { get { return missionsSet; } set { missionsSet = value; } }

        public Profile ()
        {
            crusades = new List<Crusade>();
            this.race = new RaceInfo(Races.order, new string[] { "order_warrior", "order_archer", "order_mage" });
        }

        public void ChangeProfileParametres(Game1 game)
        {
            //LabelElement record = (LabelElement)((Mode)game.Modes["game_play"]).Elements[10];
            //record.Text = progress.ToString();
            SaveProfile(game, "C:\\Users\\Ig101\\Documents\\My Games\\Agribattle\\");
        }

        /// <summary>
        /// difficulty
        /// tempCrusade
        /// addition1;addition2...
        /// tempaddition1;tempaddition2
        /// completed1;completed2...
        /// 1 crus
        /// 2 crus
        /// 3 crus
        /// 4 crus
        /// 5 crus
        /// </summary>
        public void SaveProfile(Game1 game, string path)
        {
            string profileInfo = ((int)maxDifficulty).ToString()+"@"+tempCrusade.ToString()+"@";
            for(int i = 0; i<race.AdditionUnits.Count;i++)
            {
                profileInfo += race.AdditionUnits[i] + (i < race.AdditionUnits.Count - 1 ? ";" : "@");
            }
            MissionInfoElement info = (MissionInfoElement)((Mode)game.Modes["game_container"]).Elements[1];
            profileInfo += (info.FirstPlayerReserves[3] != null ? info.FirstPlayerReserves[3].Name : "nan") + ";" +
                (info.FirstPlayerReserves[4] != null ? info.FirstPlayerReserves[4].Name : "nan") + "@";
            for(int x = 0; x<missionsSet.Missions.Length;x++)
            {
                for(int y = 0; y<missionsSet.Missions[x].Length;y++)
                {
                    bool last = x == missionsSet.Missions.Length - 1 && y == missionsSet.Missions[x].Length - 1;
                    profileInfo += x.ToString() + ":" + y.ToString() + ":" + 
                        (missionsSet.Missions[x][y].Mission.Completed ? "1" : "0") + (last?"":";");
                }
            }
            for(int i = 0; i<crusades.Count;i++)
            {
                profileInfo += "@" + ((int)crusades[i].Difficulty).ToString() + ";" + crusades[i].Seed.ToString() + ";" + crusades[i].Progress.ToString() +
                    ";" + ((int)crusades[i].CreatorNative).ToString() + ";" + crusades[i].DeathNumber.ToString();
            }
            byte[] bytes = Encoding.UTF8.GetBytes(profileInfo);
            if(!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            Magic.Act(path+"profile.mrc", bytes);
        }

        public static Profile LoadProfile (Game1 game, Random rand, string path)
        {
            Profile profile;
            if (File.Exists(path + "profile.mrc"))
            {
                byte[] bytes = Magic.Restore(path+"profile.mrc");
                string profileInfo = Encoding.UTF8.GetString(bytes);
                string[] parts = profileInfo.Split(new char[] { '@' });
                profile = new Profile();
                profile.MaxDifficulty = (MissionDifficulty)int.Parse(parts[0]);
                profile.TempCrusade = int.Parse(parts[1]);
                profile.MissionsSet = SceneMethods.TutorialGenerator(game, MissionDifficulty.normal, MissionSize.sole, 0);
                string[] additions = parts[2].Split(new char[] { ';' });
                for(int i = 0; i<additions.Length;i++)
                {
                    profile.Race.AdditionUnits.Add(additions[i]);
                }
                additions = parts[3].Split(new char[] { ';' });
                //
                Mode observerMode = (Mode)game.Modes["game_play"];
                MissionInfoElement info = (MissionInfoElement)((Mode)game.Modes["game_container"]).Elements[1];
                ObserverElement observer = (ObserverElement)observerMode.Elements[6];
                info.FirstPlayerReserves[3] = additions[0] == "nan" ? null :
                    (ReserveUnit)game.Natives["res_" + additions[0]];
                info.FirstPlayerReserves[4] = additions[1] == "nan" ? null :
                    (ReserveUnit)game.Natives["res_" + additions[1]];
                observer.AdditionUnit1 = additions[0] == "nan" ? "" : additions[0];
                observer.AdditionUnit2 = additions[1] == "nan" ? "" : additions[1];
                ((SpriteButtonElement)observerMode.Elements[4]).SpriteName = "icon_menu_" +
                    (observer.AdditionUnit1 == "" ? "nothing" : observer.AdditionUnit1);
                ((SpriteButtonElement)observerMode.Elements[5]).SpriteName = "icon_menu_" +
                    (observer.AdditionUnit2 == "" ? "nothing" : observer.AdditionUnit2);
                Mode missionMenu = (Mode)game.Modes["game_play_mission_menu"];
                ((SpriteButtonElement)missionMenu.Elements[6]).SpriteName = "icon_menu_" +
                    (observer.AdditionUnit1 == "" ? "nothing" : observer.AdditionUnit1);
                ((SpriteButtonElement)missionMenu.Elements[7]).SpriteName = "icon_menu_" +
                    (observer.AdditionUnit2 == "" ? "nothing" : observer.AdditionUnit2);
                //
                string[] missions = parts[4].Split(new char[] { ';' });
                for(int i = 0; i<missions.Length;i++)
                {
                    string[] missionInfo = missions[i].Split(new char[] { ':' });
                    profile.MissionsSet.Missions[int.Parse(missionInfo[0])][int.Parse(missionInfo[1])].Mission.Completed =
                        missionInfo[2] == "1";
                }
                for(int i = 5;i<parts.Length;i++)
                {
                    string[] crusadeInfo = parts[i].Split(new char[] { ';' });
                    profile.Crusades.Add(new Crusade((MissionDifficulty)(int.Parse(crusadeInfo[0])),
                        int.Parse(crusadeInfo[1]), int.Parse(crusadeInfo[2]), (MissionCreators)(int.Parse(crusadeInfo[3])), 
                        int.Parse(crusadeInfo[4])));
                }
            }
            else
            {
                profile = new Profile();
                profile.Race.AdditionUnits.Add("hero");
                profile.Race.AdditionUnits.Add("cleric");
                profile.MissionsSet = SceneMethods.TutorialGenerator(game, MissionDifficulty.normal, MissionSize.sole, 0);
                profile.Crusades.Add(new Crusade(MissionDifficulty.normal, rand.Next() - 10000000, 0, MissionCreators.simple,0));
                profile.TempCrusade = 0;
                profile.MaxDifficulty = MissionDifficulty.normal;
            }
            //HueSaturationSetting
            //56
            //100
            //-45
            profile.MissionsSet.Missions[2][1].TextureName = "hero_selector_"+(profile.Crusades.Count>0?
                profile.Crusades[profile.TempCrusade].Difficulty.ToString():"empty");
            if (profile.Crusades.Count > 0)
            {
                profile.MissionsSet.Missions[2][1].Mission = profile.Crusades[profile.TempCrusade].
                Creator(game, profile.Crusades[profile.TempCrusade]);
            }
            profile.ChangeProfileParametres(game);
            return profile;
        }

        #region BigMethodOfGenerating
        public const int maxProgress = 3;

        public static Mission GenerateMissionFromSeedAndProgress(Game1 game, Crusade crusade)
        {
            string[,] tileSet = new string[30, 30];
            for (int x = 0; x < 30; x++)
            {
                for (int y = 0; y < 30; y++)
                {
                    tileSet[x, y] = "nothing";
                }
            }
            Player secondPlayer;
            switch(crusade.Progress)
            { 
                case -1:
                    #region TestMission
                    secondPlayer = new Player("undead", new Color(255, 0, 0), Tactics.Order, null, 0,
                        30, (ReserveUnit)game.Natives["res_undead_warrior"], (ReserveUnit)game.Natives["res_undead_archer"]
                        , (ReserveUnit)game.Natives["res_undead_mage"], (ReserveUnit)game.Natives["res_crusher"], (ReserveUnit)game.Natives["res_mortar"], true,
                        Warlord.CalculateAllocationDefault, Warlord.CalculateAllocationDefault);
                    secondPlayer.SetGenes(0, 0, 0, 1, 0);
                    return new Mission(
                        "test_mission", SceneMethods.CreateRandomScene, SceneMethods.StartTestGame, SceneMethods.TestUpdate, SceneMethods.CrusadeWinLoose,
                        tileSet, secondPlayer, 0, 10, new float[] { 0, 1, 0, 0, 0 }, new Color(255, 0, 0), 
                        new Rectangle[] { new Rectangle(4, 5, 6, 20) }, crusade.Difficulty
                        );
                    #endregion
                case 0:
                    #region Mission1
                    secondPlayer = new Player("undead", new Color(255, 0, 0), Tactics.Order, null, 10,
                        30, (ReserveUnit)game.Natives["res_undead_warrior"], (ReserveUnit)game.Natives["res_undead_archer"]
                        , (ReserveUnit)game.Natives["res_undead_mage"], null,null, true,
                        Warlord.CalculateAllocationDefault, Warlord.CalculateAllocationDefault);
                    secondPlayer.SetGenes(0, 0, 0, 1, 0);
                    return new Mission(
                        "mission_1", SceneMethods.CreateRandomScene, SceneMethods.StartRandomGame, SceneMethods.Task1Update, SceneMethods.CrusadeWinLoose,
                        tileSet, secondPlayer, 12, 10, new float[] { 0, 1, 0, 0, 0 }, new Color(0, 0, 255), 
                        new Rectangle[] { new Rectangle(4, 5, 6, 20) }, crusade.Difficulty
                        );
                    #endregion
                case 1:
                #region Mission2
                    secondPlayer = new Player("undead", new Color(255, 0, 0), Tactics.Order, null, 14,
                        30, (ReserveUnit)game.Natives["res_undead_warrior"], (ReserveUnit)game.Natives["res_undead_archer"]
                        , (ReserveUnit)game.Natives["res_undead_mage"], null, null, true,
                        Warlord.CalculateAllocationDefault, Warlord.CalculateAllocationDefault);
                    secondPlayer.SetGenes(0, 1, 0, 0, 0);
                    return new Mission(
                        "mission_2", SceneMethods.CreateRandomScene, SceneMethods.StartRandomGame, SceneMethods.Task2Update, SceneMethods.CrusadeWinLoose,
                        tileSet, secondPlayer, 27, 10, new float[] { 0, 1, 1, 1, 0}, new Color(0, 0, 255), 
                        new Rectangle[] { new Rectangle(4, 5, 6, 20) }, crusade.Difficulty
                        );
                #endregion
                case 2:
                #region Mission3
                    secondPlayer = new Player("undead", new Color(255, 0, 0), Tactics.Order, null, 12,
                        30, (ReserveUnit)game.Natives["res_undead_warrior"], (ReserveUnit)game.Natives["res_undead_archer"]
                        , (ReserveUnit)game.Natives["res_undead_mage"], null, null, true,
                        Warlord.CalculateAllocationDefault, Warlord.CalculateAllocationDefault);
                    secondPlayer.SetGenes(0, 1, 0, 0, 0);
                    return new Mission(
                        "mission_3", SceneMethods.CreateRandomScene, SceneMethods.StartRandomGame, SceneMethods.Task3Update, SceneMethods.CrusadeWinLoose,
                        tileSet, secondPlayer, 20, 10, new float[] { 0, 1, 1, 0, 0}, new Color(0, 0, 255), 
                        new Rectangle[] { new Rectangle(4, 5, 6, 20) }, crusade.Difficulty
                        );
                #endregion

                case 3:
                    #region Mission4Forge
                    tileSet = new string[30, 30];
                    for (int x = 0; x < 30; x++)
                    {
                        for (int y = 0; y < 30; y++)
                        {
                            if (x < 21)
                            {
                                tileSet[x, y] = "nothing";
                            }
                            else
                            {
                                if(x==21 && (y<10 || y>20))
                                {
                                    tileSet[x, y] = "forge_ceil";
                                }
                                else
                                {
                                    tileSet[x, y] = "forge";
                                }
                            }
                        }
                    }
                    secondPlayer = new Player("undead", new Color(255, 0, 0), Tactics.Order, null, 16,
                        30, (ReserveUnit)game.Natives["res_undead_warrior"], (ReserveUnit)game.Natives["res_undead_archer"]
                        , (ReserveUnit)game.Natives["res_undead_mage"], (ReserveUnit)game.Natives["res_crusher"], null, true,
                        Warlord.CalculateAllocationDefault, Warlord.CalculateAllocationDefault);
                    secondPlayer.SetGenes(0, 0, 1, 0, 0);
                    return new Mission(
                        "mission_4", SceneMethods.CreateRandomScene, SceneMethods.StartTask4, SceneMethods.Task4Update, SceneMethods.Task4WinLoose,
                        tileSet, secondPlayer, 18, 10, new float[] { 0, 0, 0.5f, 1f, 0 }, new Color(0, 0, 255),
                        new Rectangle[] { new Rectangle(4, 5, 6, 20) }, crusade.Difficulty
                        );
                    #endregion

            }
            return null;
        }
        #endregion
    }
}
