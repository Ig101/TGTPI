using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI.Engine
{
    class ReserveUnit
    {
        public delegate void Action(Warlord owner, int x, int y, string name, TileObject.DamagedEvent damagedEffect);

        string name;
        string iconName;
        int number;
        int maxNumber;
        Action actionOnPlay;
        TypeOfReserve type;
        TileObject.DamagedEvent damagedEffect;

        public TileObject.DamagedEvent DamagedEffect { get { return damagedEffect; } set { damagedEffect = value; } }
        public TypeOfReserve Type { get { return type; } }
        public string Name { get { return name; } }
        public string IconName { get { return iconName; } }
        public int Number { get { return number; } set { number = value; } }
        public int MaxNumber { get { return maxNumber; } }
        public Action ActionOnPlay { get { return actionOnPlay; } }

        //Object
        public ReserveUnit(ReserveUnit native, int number)
        {
            this.damagedEffect = native.DamagedEffect;
            this.type = native.Type;
            this.actionOnPlay = native.ActionOnPlay;
            this.number = number;
            this.maxNumber = native.MaxNumber;
            this.iconName = native.IconName;
            this.name = native.Name;
        }

        public ReserveUnit(ReserveUnit native)
        {
            this.damagedEffect = native.DamagedEffect;
            this.type = native.Type;
            this.actionOnPlay = native.ActionOnPlay;
            this.number = native.MaxNumber;
            this.maxNumber = native.MaxNumber;
            this.iconName = native.IconName;
            this.name = native.Name;
        }

        //Native
        public ReserveUnit(string name, string iconName, int maxNumber, Action action, TypeOfReserve type, TileObject.DamagedEvent damagedEffect)
        {
            this.damagedEffect = damagedEffect;
            this.type = type;
            this.name = name;
            this.iconName = iconName;
            this.maxNumber = maxNumber;
            this.actionOnPlay = action;
        }

        //
        public static Directions CalculatePreferableDirection (List<EnemySquad> visibles, bool side, int x, int y)
        {
            float maxRange = float.MaxValue;
            Point tempPoint = new Point(0, 0);
            for (int i = 0; i < visibles.Count;i++ )
            {
                float tempRange = Misc.DistanceBetween(x, y, visibles[i].Squad);
                if(tempRange<maxRange)
                {
                    tempPoint = new Point(visibles[i].Squad.Position.X, visibles[i].Squad.Position.Y);
                    maxRange = tempRange;
                }
            }
            if (maxRange <= 5)
            {
                float angle = Misc.AngleBetween(x, y, tempPoint.X, tempPoint.Y);
                if(angle<-MathHelper.Pi+MathHelper.PiOver4 || angle>MathHelper.Pi-MathHelper.PiOver4)
                {
                    return Directions.Left;
                }
                else if (angle<-MathHelper.PiOver4)
                {
                    return Directions.Up;
                }
                else if (angle<MathHelper.PiOver4)
                {
                    return Directions.Right;
                }
                else
                {
                    return Directions.Down;
                }
            }
            else
            {
                return side ? Directions.Right : Directions.Left;
            }
        }
        //
        public static void SpawnUnitTimer (object[] objects, float milliseconds)
        {
            Warlord owner = (Warlord)objects[0];
            int x = (int)objects[1];
            int y = (int)objects[2];
            string name = (string)objects[3];
            bool unbearablePrevState = (bool)objects[4];
            int heightPrevState = (int)objects[5];
            bool direction = (bool)objects[6];
            bool changeToGrass = (bool)objects[8];
            TileObject.DamagedEvent damagedEffect = (TileObject.DamagedEvent)objects[7];
            if(direction)
            {
                owner.BattleField.Tiles[x, y].Height -= (0.15f * milliseconds);
                if(heightPrevState - owner.BattleField.Tiles[x, y].Height > 70)
                {
                    Actor native = (Actor)owner.BattleField.Natives[name];
                    string tileName = "tile_ground";
                    objects[6] = false;
                    owner.BattleField.Tiles[x, y].Unbearable = unbearablePrevState;
                    float height = owner.BattleField.Tiles[x, y].Height;
                    if(changeToGrass) owner.BattleField.SetTile(x, y, tileName);
                    owner.BattleField.Tiles[x, y].Height = height;
                    owner.LimitPlus--;
                    owner.CreateSquad((Actor)owner.BattleField.Natives[name], x, y,
                        CalculatePreferableDirection(owner.VisibleEnemies, owner.Side, x, y), Role.Summoned, damagedEffect);
                    
                }
            }
            else
            {
                owner.BattleField.Tiles[x, y].Height += (0.15f * milliseconds);
                if(owner.BattleField.Tiles[x, y].Height>=heightPrevState)
                {
                    owner.BattleField.Tiles[x, y].Height = heightPrevState;
                }
            }
        }

        public static bool SpawnUnitCondition (object[] objects)
        {
            Warlord owner = (Warlord)objects[0];
            int x = (int)objects[1];
            int y = (int)objects[2];
            string name = (string)objects[3];
            bool unbearablePrevState = (bool)objects[4];
            int heightPrevState = (int)objects[5];
            bool direction = (bool)objects[6];
            if(direction == false && owner.BattleField.Tiles[x,y].Height == heightPrevState)
            {
                return true;
            }
            return false;
        }

        public static void SpawnOrderUnit(Warlord owner, int x, int y, string name, TileObject.DamagedEvent damagedEffect)
        {
            owner.LimitPlus++;
            owner.BattleField.Timers.Add(new PeriodicTimer(50000f, SpawnUnitTimer, SpawnUnitCondition, new object[] 
            { owner, x, y, name, owner.BattleField.Tiles[x,y].Unbearable, Math.Max(1,(int)owner.BattleField.Tiles[x,y].Height),true, 
                damagedEffect, owner.BattleField.Tiles[x,y].Height<=0 }));
            owner.BattleField.Tiles[x, y].Unbearable = true;
        }

        public static void SpawnScenarioUnit (Warlord owner, int x, int y, string name, TileObject.DamagedEvent damagedEffect)
        {
            owner.LimitPlus++;
            owner.BattleField.Timers.Add(new PeriodicTimer(50000f, SpawnUnitTimer, SpawnUnitCondition, new object[] 
            { owner, x, y, name, owner.BattleField.Tiles[x,y].Unbearable, Math.Max(1,(int)owner.BattleField.Tiles[x,y].Height),true, 
                damagedEffect, owner.BattleField.Tiles[x,y].Height<=0 }));
            owner.BattleField.Tiles[x, y].Unbearable = true;
        }
        //
        public static void SpawnClericTimer(object[] objects, float milliseconds)
        {
            Warlord owner = (Warlord)objects[0];
            int x = (int)objects[1];
            int y = (int)objects[2];
            string name = (string)objects[3];
            bool unbearablePrevState = (bool)objects[4];
            int heightPrevState = (int)objects[5];
            bool direction = (bool)objects[6];
            bool changeToGrass = (bool)objects[8];
            TileObject.DamagedEvent damagedEffect = (TileObject.DamagedEvent)objects[7];
            if (direction)
            {
                owner.BattleField.Tiles[x, y].Height -= (0.15f * milliseconds);
                if (heightPrevState - owner.BattleField.Tiles[x, y].Height > 70)
                {
                    Actor native = (Actor)owner.BattleField.Natives[name];
                    string tileName = "tile_ground";
                    objects[6] = false;
                    owner.BattleField.Tiles[x, y].Unbearable = unbearablePrevState;
                    float height = owner.BattleField.Tiles[x, y].Height;
                    if (changeToGrass) owner.BattleField.SetTile(x, y, tileName);
                    owner.BattleField.Tiles[x, y].Height = height;
                    owner.LimitPlus--;
                    owner.CreateSquad((Actor)owner.BattleField.Natives[name], x, y,
                        CalculatePreferableDirection(owner.VisibleEnemies, owner.Side, x, y), Role.Summoned, damagedEffect);
                    //CreateEffectsAndHeal
                    int xCor = (int)((x + 0.5f) * Scene.tileSize);
                    int yCor = (int)((y + 0.5f) * Scene.tileSize);
                    owner.BattleField.CreateEffect(xCor, yCor, 100,
                        1f, (Sprite)owner.BattleField.Natives["bell_effect"], 0.7f, 0, owner, true);
                    owner.BattleField.PlaySound(xCor, yCor, 100, "big_bell_ring");
                    for(int i = -2; i<=2;i++)
                    {
                        for (int j = -2; j<=2;j++)
                        {
                            if(Math.Abs(i)+Math.Abs(j)<4 && (i!=0 || j!=0) && x+i>=0 && y+j>=0 &&
                                x + i < owner.BattleField.Tiles.GetLength(0) && y + j < owner.BattleField.Tiles.GetLength(1))
                            {
                                TileObject tempTile = owner.BattleField.Tiles[x + i, y + j].TempObject;
                                if(tempTile!=null && tempTile.Owner == owner)
                                {
                                    tempTile.OnDamage(-10000, AttackType.Universal, tempTile);
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                owner.BattleField.Tiles[x, y].Height += (0.15f * milliseconds);
                if (owner.BattleField.Tiles[x, y].Height >= heightPrevState)
                {
                    owner.BattleField.Tiles[x, y].Height = heightPrevState;
                }
            }
        }

        public static void SpawnCleric(Warlord owner, int x, int y, string name, TileObject.DamagedEvent damagedEffect)
        {
            owner.LimitPlus++;
            owner.BattleField.Timers.Add(new PeriodicTimer(50000f, SpawnClericTimer, SpawnUnitCondition, new object[] 
            { owner, x, y, name, owner.BattleField.Tiles[x, y].Unbearable, (int)owner.BattleField.Tiles[x, y].Height, true, damagedEffect, 
                owner.BattleField.Tiles[x, y].Height <= 0 }));
            owner.BattleField.Tiles[x, y].Unbearable = true;
        }
    }

    class Player
    {
        public Random r;
        public delegate void AIMode();

        AIMode mode;
        bool aiControl;

        bool controlled;

        Warlord warlord;
        string[,] tileSet;
        string race;
        Color color;
        Tactics tactic;
        int armyCount;
        //
        int limit;
        ReserveUnit[] reserve;
        //
        bool allowed;
        Point tempPosition;
        //
        TileObject tempObject;
        float[] genes;
        Warlord.AllocationMethod armyCreator;
        Warlord.AllocationMethod reservesCreator;
        //
        public Warlord.AllocationMethod ReservesCreator { get { return reservesCreator; } }
        public Warlord.AllocationMethod ArmyCreator { get { return armyCreator; } }
        public int Limit { get { return limit; } set { limit = value; } }
        public ReserveUnit[] Reserve { get { return reserve; } }
        public TileObject TempObject { get { return tempObject; } set { tempObject = value; } }
        public bool Allowed { get { return allowed; } set { allowed = value; } }
        public Point TempPosition { get { return tempPosition; } set { tempPosition = value; } }
        public bool Controlled { get { return controlled; } set { controlled = value; } }
        public bool AIControl { get { return aiControl; } }
        public int ArmyCount { get { return armyCount; } set { armyCount = value; } }
        public Color Color { get { return color; } set { color = value; } }
        public Tactics Tactic { get { return tactic; } set { tactic=value;} }
        public Warlord Warlord { get { return warlord; } }
        public string[,] TileSet { get { return tileSet; } set { tileSet = value; } }
        public float[] GenesForWarlord { get { return CalculateGenes(); }}
        public string Race { get { return race; } set { race = value; } }

        public Player (string race, Color color, Tactics tactic, Random r, int armySize, int limit, 
            ReserveUnit warrior, ReserveUnit archer, ReserveUnit mage, ReserveUnit ex1, ReserveUnit ex2, 
            bool aiControl, Warlord.AllocationMethod armyCreator, Warlord.AllocationMethod reservesCreator)
        {
            //
            this.armyCreator = armyCreator;
            this.reservesCreator = reservesCreator;
            controlled = true;
            this.aiControl = aiControl;
            this.mode = null;
            this.r = r;
            this.race = race;
            this.tactic = tactic;
            this.color = color;
            this.warlord = null;
            this.tileSet = new string[30, 30];
            for (int x = 0; x < 30; x++)
            {
                for (int y = 0; y < 30; y++)
                {
                    tileSet[x, y] = "nothing";
                }
            }
            this.armyCount = armySize;
            //int[,] array = warlord.CalculateReserve(armySize);
            this.reserve = new ReserveUnit[] { warrior==null?null:new ReserveUnit(warrior), 
                archer == null?null:new ReserveUnit(archer), 
                mage == null?null:new ReserveUnit(mage), 
                ex1 == null?null:new ReserveUnit(ex1), 
                ex2==null?null:new ReserveUnit(ex2) };
            this.limit = limit;
        }

        public void SetGenes(float gen1, float gen2, float gen3, float gen4, float gen5)
        {
            this.genes = new float[] { gen1, gen2, gen3, gen4, gen5 };
        }

        float[] CalculateGenes()
        {
            if (this.genes != null) return this.genes;
            else
            {
                int sum = tileSet.GetLength(0) * tileSet.GetLength(1);
                int[] intGenes = new int[5];
                foreach (string name in tileSet)
                {
                    switch (name)
                    {
                        case "grass":
                            intGenes[0]++;
                            break;
                        case "ruins":
                            intGenes[1]++;
                            break;
                        case "forest":
                            intGenes[2]++;
                            break;
                        case "magic":
                            intGenes[3]++;
                            break;
                        case "shallow":
                            intGenes[4]++;
                            break;
                    }
                }
                float[] genes = new float[5];
                for (int i = 0; i < 5; i++)
                {
                    genes[i] = (float)intGenes[i] / sum;
                }
                return genes;
            }
        }

        public void CreateWarlordObject(Scene battleField, bool side)
        {
            warlord = new Warlord(battleField, color, side, tactic, GenesForWarlord, race,armyCreator,reservesCreator);
        }
        //
        public void PlayReserve(int number, int x, int y)
        {
            if (warlord.Squads.Count<limit && reserve[number].Number > 0)
            {
                reserve[number].ActionOnPlay(warlord, x, y, reserve[number].Name,reserve[number].DamagedEffect);
                reserve[number].Number--;
            }
        }
    }
}
