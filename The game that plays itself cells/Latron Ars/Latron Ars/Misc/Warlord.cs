using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TGTPI.Engine
{
    struct TilePriotity
    {
        int warriorPriority;
        int archerPriority;
        int magePriority;
        int leftAddition;
        int rightAddition;
        int mainAddition;

        public int WarriorPriority { get { return warriorPriority; } }
        public int ArcherPriority { get { return archerPriority; } }
        public int MagePriority { get { return magePriority; } }
        public int LeftAddition { get { return leftAddition; } }
        public int RightAddition { get { return rightAddition; } }
        public int MainAddition { get { return mainAddition; } }

        public TilePriotity (int warrior, int archer, int mage, int left, int right, int main)
        {
            this.mainAddition = main;
            this.rightAddition = right;
            this.leftAddition = left;
            this.warriorPriority = warrior;
            this.archerPriority = archer;
            this.magePriority = mage;
        }
    }

    struct WarlordOrder
    {
        OrderType type;
        int targetX;
        int targetY;
        Squad actor;

        public OrderType Type { get { return type; } }
        public int TargetX { get { return targetX; } }
        public int TargetY { get { return targetY; } }
        public Squad Actor { get { return actor; } }

        public WarlordOrder (OrderType type, int targetX, int targetY, Squad actor)
        {
            this.type = type;
            this.targetX = targetX;
            this.targetY = targetY;
            this.actor = actor;
        }
    }

    class EnemySquad
    {
        Squad squad;
        float visibility;
        bool visibilitySpeed;

        public Squad Squad { get { return squad; } }
        public float Visibility { get { return visibility; } set { visibility = value>1?1:value<0?0:value; } }
        public bool VisibilitySpeed { get { return visibilitySpeed; } set { visibilitySpeed = value; } }

        public EnemySquad (Squad squad)
        {
            visibility = 0;
            visibilitySpeed = true;
            this.squad = squad;
        }

        public void IncreaseVisibility (int milliseconds)
        {
            Visibility += milliseconds / 200f;
        }

        public void DecreaseVisibility(int milliseconds)
        {
            Visibility -= milliseconds / 200f;
        }
    }

    class Warlord
    {
        const int genesCount = 5;
        //ГЕны определяют распределение сил в деке
        public delegate void AIUpdate(int step);
        public delegate int[,] AllocationMethod(float[] genes, int number, out int prior, out int middle, out int lowest);

        Thread threadAI;
        AIUpdate behavior;
        bool thinking;
        bool suspendThinking;
        bool beforeStart;

        Stack<WarlordOrder> orders = new Stack<WarlordOrder>(); 

        Color color;
        Texture2D replaceableTexture;

        Scene battleField;
        bool side;
        int limitPlus;

        List<Squad> squads = new List<Squad>();
        List<Squad> mainGroup = new List<Squad>();
        List<Squad> leftGroup = new List<Squad>();
        List<Squad> rightGroup = new List<Squad>();

        List<EnemySquad> visibleEnemies = new List<EnemySquad>();
        List<Point> searchedFields = new List<Point>();

        float[] genes;
        string raceCode;
        bool readyToSendArmy;
        AllocationMethod reservesCreator;
        AllocationMethod armyCreator;

        #region properties
        public bool BeforeStart { get { return beforeStart; } set { beforeStart = value; } }
        public AIUpdate Behavior { get { return behavior; } }
        public int LimitPlus { get { return limitPlus; } set { limitPlus = value; } }
        public bool SuspendThinking { get { return suspendThinking; } set { suspendThinking = value; } }
        public bool Thinking { get { return thinking; } set { thinking = value; } }
        public List<EnemySquad> VisibleEnemies { get { return visibleEnemies; } }
        public bool Side { get { return side; } }
        public string RaceCode { get { return raceCode; } }
        public Texture2D ReplaceableTexture { get { return replaceableTexture; } set { replaceableTexture = value; } }
        public Color Color { get { return color; } }
        public float[] Genes { get { return genes; } }
        public List<Squad> Squads { get { return squads; } }
        public List<Squad> LeftGroup { get { return leftGroup; } }
        public List<Squad> MainGroup { get { return mainGroup; } }
        public List<Squad> RightGroup { get { return rightGroup; } }
        public Scene BattleField { get { return battleField; } }
        #endregion

        public void SetGenes(float gen1, float gen2, float gen3, float gen4, float gen5)
        {
            this.genes = new float[] { gen1, gen2, gen3, gen4, gen5 };
        }

        public Warlord (Scene battleField, Color color, bool side, Tactics tactic,
            float[] tempGenes, string raceCode, AllocationMethod armyCreator, AllocationMethod reservesCreator)
        {
            this.armyCreator = armyCreator;
            this.reservesCreator = reservesCreator;
            this.readyToSendArmy = false;
            this.side = side;
            this.raceCode = raceCode;
            this.color = color;
            this.battleField = battleField;
            this.genes = new float[genesCount];
            for(int i = 0; i<Math.Min(tempGenes.Length,genesCount);i++)
            {
                this.genes[i] = tempGenes[i];
            }
            switch (tactic)
            {
                case Tactics.Order:
                    this.behavior = OrderUpdate;
                    break;
            }
            this.thinking = true;
            this.suspendThinking = false;
            
            this.threadAI = new Thread(new ThreadStart(OrderUpdate));
            threadAI.IsBackground = true;
            threadAI.Priority = ThreadPriority.Lowest;
            threadAI.Start();
        }
        //
        public int[] CalculateReserve(int number)
        {
            int prior;
            int medium;
            int lowest;
            int[,] places =  reservesCreator(genes, number, out prior, out medium, out lowest);
            int[] returned = new int[3];
            //int extra = 0;
            for(int i = 0; i<3;i++)
            {
                returned[i] = places[0, i] + places[1, i] + places[2, i];
              /*  extra += (returned[i] % 2);
                returned[i] /= 2;
                if(extra>=2)
                {
                    returned[i]++;
                    extra -= 2;
                }
                if(number>=8) returned[i]++;*/
            }
            return returned;
        }

        public static int[,] CalculateDummyAllocation(float[] genes, int number, out int prior, out int middle, out int lowest)
        {
            prior = 0;
            middle = 1;
            lowest = 2;
            return null;
        }

        public static int[,] CalculateAllocationStarter (float[] genes, int number, out int prior, out int middle, out int lowest)
        {
            int[] places = new int[]{(int)(genes[1]/Math.Max(0.01,genes[1]+genes[2]+genes[3])*number                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    ),
                    (int)(genes[2]/Math.Max(0.01,genes[1]+genes[2]+genes[3])*number),
                    (int)(genes[3]/Math.Max(0.01,genes[1]+genes[2]+genes[3])*number)};
            prior = 0;
            lowest = 0;
            for (int i = 1; i < 3; i++)
            {
                if (places[i] > places[prior])
                {
                    prior = i;
                }
                if (places[i] < places[lowest])
                {
                    lowest = i;
                }
            }
            if (lowest == prior)
            {
                lowest = 0 != prior ? 0 : 1;
            }
            middle = 0 != prior && 0 != lowest ? 0 : 1 != prior && 1 != lowest ? 1 : 2;
            int[,] fullPlaces = new int[3, 3];
            fullPlaces[0, prior] = 3;
            return fullPlaces;
        }

        public static int[,] CalculateAllocationDefault (float[] genes, int number, out int prior, out int middle, out int lowest)
        {
            int[] places = new int[]{(int)(genes[1]/Math.Max(0.01,genes[1]+genes[2]+genes[3])*number                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    ),
                    (int)(genes[2]/Math.Max(0.01,genes[1]+genes[2]+genes[3])*number),
                    (int)(genes[3]/Math.Max(0.01,genes[1]+genes[2]+genes[3])*number)};
            int extra = number - places[0] - places[1] - places[2];
            prior = 0;
            lowest = 0;
            for (int i = 1; i < 3; i++)
            {
                if (places[i] > places[prior])
                {
                    prior = i;
                }
                if (places[i] < places[lowest])
                {
                    lowest = i;
                }
            }
            if (lowest == prior)
            {
                lowest = 0 != prior ? 0 : 1;
            }
            middle = 0 != prior && 0 != lowest ? 0 : 1 != prior && 1 != lowest ? 1 : 2;
            while (extra > 0)
            {
                places[lowest]++;
                extra--;
                if (extra > 0)
                {
                    places[middle]++;
                    extra--;
                }
                if (extra > 0)
                {
                    places[prior]++;
                    extra--;
                }
            }
            int[,] fullPlaces = new int[3, 3];
            if (number >= 6)
            {
                int firstNumber = number / 3;
                int secondNumber = number % 3;
                #region division
                //Main
                if (firstNumber + secondNumber >= places[prior])
                {
                    fullPlaces[0, prior] = places[prior];
                    places[prior] = 0;
                    int another = firstNumber + secondNumber - fullPlaces[0, prior] - fullPlaces[0, middle] - fullPlaces[0, lowest];
                    fullPlaces[0, lowest] = another / 2;
                    places[lowest] -= another / 2;
                    fullPlaces[0, middle] = another - another / 2;
                    places[middle] -= (another - another / 2);
                }
                else
                {
                    fullPlaces[0, prior] = firstNumber + secondNumber - 2;
                    places[prior] -= (firstNumber + secondNumber - 2);
                    if (places[lowest] >= 1)
                    {
                        fullPlaces[0, lowest] = 1;
                        places[lowest]--;
                    }
                    else
                    {
                        fullPlaces[0, prior]++;
                        places[prior]--;
                    }
                    //
                    if (places[middle] >= 1)
                    {
                        fullPlaces[0, middle] = 1;
                        places[middle]--;
                    }
                    else
                    {
                        fullPlaces[0, middle]++;
                        places[middle]--;
                    }
                }
                //LeftRight
                int[,] remainedPlaces = new int[3, 2];
                for (int i = 0; i < 3; i++)
                {
                    remainedPlaces[i, 0] = places[i] / 2;
                    remainedPlaces[i, 1] = places[i] % 2;
                    fullPlaces[1, i] = remainedPlaces[i, 0];
                    fullPlaces[2, i] = remainedPlaces[i, 0];
                }
                bool queue = true;
                while (remainedPlaces[0, 1] + remainedPlaces[1, 1] + remainedPlaces[2, 1] > 0)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        if (remainedPlaces[i, 1] > 0)
                        {
                            fullPlaces[queue ? 1 : 2, i]++;
                            remainedPlaces[i, 1]--;
                            queue = !queue;
                        }
                    }
                }
                #endregion
            }
            else
            {
                for (int i = 0; i < 3;i++ )
                    fullPlaces[0, i] = places[i];
            }
            bool mono = true;
            for (int i = 0; i < 5;i++ )
            {
                if(genes[i]>0 && i!=prior+1)
                {
                    mono = false;
                }
            }
            if (mono)
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (j != prior && fullPlaces[i, j] > 0)
                        {
                            fullPlaces[i, prior] += fullPlaces[i, j];
                            fullPlaces[i, j] = 0;
                        }
                    }
                }
            }
            return fullPlaces;
        }

        public void AssembleArmy (int number, Player owner)
        {
            if (number > 0)
            {
                switch (this.raceCode)
                {
                    default:
                        int prior;
                        int middle;
                        int lowest;
                        int[,] fullPlaces = armyCreator(genes, number, out prior, out middle, out lowest);
                        if (fullPlaces != null)
                        {
                            number = 0;
                            for(int i = 0; i<3;i++)
                            {
                                for(int j=0; j<3;j++)
                                {
                                    number += fullPlaces[i, j];
                                }
                            }
                            //MainCr
                            int mainLine = battleField.Tiles.GetLength(0) / 5;
                            int secondLine = mainLine - 2;
                            int frontLine = mainLine + 2;
                            if (!side)
                            {
                                mainLine = battleField.Tiles.GetLength(0) - mainLine;
                                secondLine = battleField.Tiles.GetLength(0) - secondLine;
                                frontLine = battleField.Tiles.GetLength(0) - frontLine;
                            }
                            int dShift = battleField.Tiles.GetLength(1) / 3 > number ? 2 : 1;
                            int starterShift = (fullPlaces[0, 0] + fullPlaces[0, 1] + fullPlaces[0, 2]) % 2 > 0 ? 1 : 0;
                            int placeY = battleField.Tiles.GetLength(1) / 2;
                            int shift = 0;
                            int maxShift = 0;
                            bool s = true;
                            string name = prior == 0 ? owner.Reserve[0].Name : prior == 1 ? owner.Reserve[1].Name : owner.Reserve[2].Name;
                            CreateSquad(name, frontLine, placeY, side ? Directions.Right : Directions.Left, Role.Main);
                            bool mainLineBool = prior == 0;
                            for (int i = 1; i < fullPlaces[0, prior]; i++)
                            {
                                placeY += (s ? shift : -shift);
                                CreateSquad(name, mainLineBool ? mainLine : secondLine, placeY + starterShift,
                                    side ? Directions.Right : Directions.Left, Role.Main);
                                s = !s;
                                shift += dShift;
                            }
                            maxShift = shift;
                            placeY = battleField.Tiles.GetLength(1) / 2;
                            shift = 0;
                            s = true;
                            name = middle == 0 ? owner.Reserve[0].Name : middle == 1 ? owner.Reserve[1].Name : owner.Reserve[2].Name;
                            for (int i = 0; i < fullPlaces[0, middle]; i++)
                            {
                                placeY += (s ? shift : -shift);
                                CreateSquad(name, mainLineBool ? secondLine : mainLine, placeY + starterShift,
                                    side ? Directions.Right : Directions.Left, Role.Main);
                                s = !s;
                                shift += dShift;
                            }
                            name = lowest == 0 ? owner.Reserve[0].Name : lowest == 1 ? owner.Reserve[1].Name : owner.Reserve[2].Name;
                            for (int i = 0; i < fullPlaces[0, lowest]; i++)
                            {
                                placeY += (s ? shift : -shift);
                                CreateSquad(name, mainLineBool ? secondLine : mainLine, placeY + starterShift,
                                    side ? Directions.Right : Directions.Left, Role.Main);
                                s = !s;
                                shift += dShift;
                            }
                            if (shift > maxShift) maxShift = shift;
                            maxShift = maxShift / 2 + dShift * 2;
                            //LeftCr
                            placeY = battleField.Tiles.GetLength(1) / 2 - maxShift;

                            shift = 0;
                            for (int i = 0; i < fullPlaces[1, 1]; i++)
                            {
                                CreateSquad(owner.Reserve[1].Name, mainLine, placeY - shift, side ? Directions.Right : Directions.Left, Role.Left);
                                shift += dShift;
                            }
                            shift = 0;
                            for (int i = 0; i < fullPlaces[1, 0]; i++)
                            {
                                CreateSquad(owner.Reserve[0].Name, frontLine, placeY - shift, side ? Directions.Right : Directions.Left, Role.Left);
                                shift += dShift;
                            }
                            shift = 0;
                            for (int i = 0; i < fullPlaces[1, 2]; i++)
                            {
                                CreateSquad(owner.Reserve[2].Name, secondLine, placeY - shift, side ? Directions.Right : Directions.Left, Role.Left);
                                shift += dShift;
                            }
                            //RightCr
                            placeY = battleField.Tiles.GetLength(1) / 2 + maxShift;

                            shift = 0;
                            for (int i = 0; i < fullPlaces[2, 1]; i++)
                            {
                                CreateSquad(owner.Reserve[1].Name, mainLine, placeY + shift, side ? Directions.Right : Directions.Left, Role.Right);
                                shift += dShift;
                            }
                            shift = 0;
                            for (int i = 0; i < fullPlaces[2, 0]; i++)
                            {
                                CreateSquad(owner.Reserve[0].Name, frontLine, placeY + shift, side ? Directions.Right : Directions.Left, Role.Right);
                                shift += dShift;
                            }
                            shift = 0;
                            for (int i = 0; i < fullPlaces[2, 2]; i++)
                            {
                                CreateSquad(owner.Reserve[2].Name, secondLine, placeY + shift, side ? Directions.Right : Directions.Left, Role.Right);
                                shift += dShift;
                            }
                            if (leftGroup.Count > 0)
                            {
                                leftGroup[0].Ai.State = State.Find;
                            }
                            if (rightGroup.Count > 0)
                            {
                                rightGroup[0].Ai.State = State.Find;
                            }
                            if (mainGroup.Count > 0)
                            {
                                mainGroup[0].Ai.State = State.Find;
                            }
                        }
                        break;
                }
            }
        }

        public void AddNewSearchedPoint (int x, int y)
        {
            searchedFields.Add(new Point(x, y));
            if(searchedFields.Count>80)
            {
                searchedFields.RemoveAt(0);
            }
        }

        public void WarlordUpdate(float milliseconds)
        {
            //
            while(orders.Count>0)
            {
                WarlordOrder order = orders.Pop();
                switch(order.Type)
                {
                    case OrderType.Attack:
                        order.Actor.IssueAttackOrder(order.TargetX, order.TargetY);
                        break;
                    case OrderType.Move:
                        order.Actor.IssueMoveOrder(order.TargetX, order.TargetY);
                        break;
                    default:

                        break;
                }
            }
            //
            foreach (Squad squad in squads)
            {
                squad.Ai.Update();
                squad.Ai.Behavior(squad, milliseconds);
            }
            UpdateInvisibleList();
            for (int i = 0; i < visibleEnemies.Count;i++ )
            {
                if (i < visibleEnemies.Count && visibleEnemies[i] != null)
                {
                    visibleEnemies[i].Visibility += (visibleEnemies[i].VisibilitySpeed ? milliseconds : -milliseconds) / 400;
                    if (visibleEnemies[i].Visibility <= 0)
                    {
                        visibleEnemies.RemoveAt(i);
                        i--;
                    }
                }
            }
        }

        public Squad CreateSquad (Actor native, int x, int y, Directions direction, Role role)
        {
            return CreateSquad(native, x, y, direction, role, Squad.StandartDamage);
        }

        public Squad CreateSquad (Actor native, int x, int y, Directions direction, Role role, TileObject.DamagedEvent damagedEffect)
        {
            if (battleField.Tiles[x, y].TempObject == null)
            {
                int number = native.Number;
                Squad squad = new Squad(battleField, this, native, battleField.Tiles[x, y], number, direction, role, damagedEffect);
                squads.Add(squad);
                switch (role)
                {
                    case Role.Main:
                        mainGroup.Add(squad);
                        break;
                    case Role.Left:
                        leftGroup.Add(squad);
                        break;
                    case Role.Right:
                        rightGroup.Add(squad);
                        break;
                }
                battleField.Tiles[x, y].TempObject = squad;
                return squad;
            }
            else
            {
                return null;
            }
        }

        public Squad CreateSquad(string name, int x, int y, Directions direction, Role role)
        {
            return CreateSquad(name, x, y, direction, role, Squad.StandartDamage);
        }

        public Squad CreateSquad(string name, int x, int y, Directions direction, Role role, TileObject.DamagedEvent damagedEffect)
        {
            if (x<battleField.Tiles.GetLength(0) && x>=0 && 
                y<battleField.Tiles.GetLength(1) && y>=0 &&
                battleField.Tiles[x, y].TempObject == null)
            {
                int number = ((Actor)(battleField.Natives[name])).Number;
                Squad squad = new Squad(battleField, this, (Actor)(battleField.Natives[name]), battleField.Tiles[x, y], number, direction, role, 
                    damagedEffect);
                squads.Add(squad);
                switch (role)
                {
                    case Role.Main:
                        mainGroup.Add(squad);
                        break;
                    case Role.Left:
                        leftGroup.Add(squad);
                        break;
                    case Role.Right:
                        rightGroup.Add(squad);
                        break;
                }
                battleField.Tiles[x, y].TempObject = squad;
                return squad;
            }
            else
            {
                return null;
            }
        }

        #region AI
        void UpdateInvisibleList()
        {
            Warlord player = this==battleField.FirstLord?battleField.SecondLord:battleField.FirstLord;
            for (int i = 0; i < visibleEnemies.Count;i++ )
            {
                if(player.Squads.Find(x=>x==visibleEnemies[i].Squad)==null)
                {
                    visibleEnemies.RemoveAt(i);
                    i--;
                }
            }
                for (int i = 0; i < player.Squads.Count; i++)
                {
                    bool visible = false;
                    int visibilityRadius = 0;
                    //CheckVisRad
                    foreach (Actor act in player.Squads[i].Units)
                    {
                        if (act != null)
                        {
                            if ((15 - act.Stealth) > visibilityRadius)
                            {
                                visibilityRadius = 15 - act.Stealth;
                            }
                        }
                    }
                    //CalculateVisibility
                    for (int j = 0; j < squads.Count; j++)
                    {
                        float dist = Misc.DistanceBetween(player.Squads[i], squads[j]);
                        if (dist <= visibilityRadius)
                        {
                            visible = true;
                        }
                    }
                    //CheckList
                    EnemySquad thisSquad = visibleEnemies.Find(x => x != null && x.Squad == player.Squads[i]);
                    if (thisSquad == null)
                    {
                        if (visible)
                        {
                            visibleEnemies.Add(new EnemySquad(player.Squads[i]));
                        }
                    }
                    else
                    {
                        if (visible)
                        {
                            thisSquad.VisibilitySpeed = true;
                        }
                        else
                        {
                            thisSquad.VisibilitySpeed = false;
                        }
                    }
                }
        }

        public TilePriotity[,] CalculatePriorityMap(List<Squad> squads, List<Squad> enemySquads, List<EnemySquad> visibleEnemies,
            List<Point> searchedFields)
        {
            //CreateMap
            TilePriotity[,] map = new TilePriotity[battleField.Tiles.GetLength(0), battleField.Tiles.GetLength(1)];
            for (int x = 0; x < map.GetLength(0);x++ )
            {
                for(int y=0;y<map.GetLength(1);y++)
                {
                    int priority = 100;
                    //For searched
                    float rangeToSearched = 4080;
                    for(int i = 0; i<searchedFields.Count-1;i++)
                    {
                        if (i < searchedFields.Count)
                        {
                            float tempRange = 10*Math.Max(80, Misc.DistanceBetween(x, y, searchedFields[i].X, searchedFields[i].Y) * 20) +
                                Math.Min(80, searchedFields.Count - i);
                            if (rangeToSearched > tempRange)
                            {
                                rangeToSearched = tempRange; //- (tempRange<10 && (searchedFields.Count-i)<7?40:0);
                            }
                        }
                    }
                    priority += (int)rangeToSearched*5;
                    //For visibles
                    float minDistance = 6;
                    for (int i = 0; i < visibleEnemies.Count;i++ )
                    {
                        if(i<visibleEnemies.Count && visibleEnemies[i]!=null)
                        { 
                            float tempDistance = Misc.DistanceBetween(x, y, i<visibleEnemies.Count?visibleEnemies[i].Squad:visibleEnemies[0].Squad);
                            if(tempDistance<minDistance)
                            {
                                minDistance = tempDistance;
                            }
                        }
                    }
                    priority -= (int)minDistance*10;
                    priority *= 10;
                    //For enemies
                    Warlord enemy = this.BattleField.FirstLord!=this?this.BattleField.FirstLord:this.BattleField.SecondLord;
                    for (int i = 0; i < enemySquads.Count;i++ )
                    {
                        if(i<enemySquads.Count)
                        {
                            priority -= (int)Misc.DistanceBetween(x, y, enemySquads[i]);
                        }
                    }
                    //For types
                    priority += priority + (battleField.Tiles[x, y].Type == TileType.allMinus ? -20 : 0) +
                        (battleField.Tiles[x, y].Type == TileType.unbearable ? -100000 : 0);
                    map[x, y] = new TilePriotity(priority +
                        (battleField.Tiles[x, y].Type == TileType.warriorPlus ? 20 : 0), priority +
                        (battleField.Tiles[x, y].Type == TileType.archerPlus ? 20 : 0), priority +
                        (battleField.Tiles[x, y].Type == TileType.magePlus ? 20 : 0),
                        (battleField.Tiles.GetLength(1)-y)*4, y*4,
                        -Math.Abs(battleField.Tiles.GetLength(1)/2-y)*4);

                }
            }
            return map;
        }
        //
        bool CompareStrength (Squad attacker, Squad enemy)
        {
            int attackerValue = 0;
            for(int i = 0; i<attacker.Units.Length;i++)
            {
                if(attacker.Units[i]!=null)
                {
                    attackerValue+=attacker.Units[i].Value;
                }
            }
            int enemyValue = 0;
            for (int i = 0; i < enemy.Units.Length;i++ )
            {
                if (enemy.Units[i] != null)
                {
                    enemyValue += enemy.Units[i].Value;
                }
            }
            if (attacker.UnitClass == Class.Melee && enemy.UnitClass == Class.Mage
                || attacker.UnitClass == Class.Mage && enemy.UnitClass == Class.Archer
                || attacker.UnitClass == Class.Archer && enemy.UnitClass == Class.Melee) attackerValue *= 2;
            if (attacker.UnitClass == Class.Mage && enemy.UnitClass == Class.Melee
                || attacker.UnitClass == Class.Archer && enemy.UnitClass == Class.Mage
                || attacker.UnitClass == Class.Melee && enemy.UnitClass == Class.Archer) enemyValue *= 2;
            if (enemy.Ai.Target != attacker) enemyValue /= 4;
            /*if (attacker.UnitClass == Class.Melee)*/ attackerValue *= 10;
            return attackerValue >= enemyValue;
        }
        
        int GetValue(Squad squad, TilePriotity priorValue)
        {
            return (squad.UnitClass == Class.Melee ? priorValue.WarriorPriority :
                squad.UnitClass == Class.Archer ? priorValue.ArcherPriority :
                squad.UnitClass == Class.Mage ? priorValue.MagePriority :  0)+
                (squad.Ai.Role == Role.Left?priorValue.LeftAddition:
                squad.Ai.Role == Role.Main?priorValue.MainAddition:
                squad.Ai.Role == Role.Right?priorValue.RightAddition:0);
        }

        bool CheckForNearbyEnemies(Squad squad, int dist, List<EnemySquad> visibleEnemies)
        {
            Squad enemy = null;
            float distance = float.MaxValue;
            if (visibleEnemies.Count > 0)
            {
                readyToSendArmy = true;
            }
            for (int j = 0; j < visibleEnemies.Count; j++)
            {
                if (j < visibleEnemies.Count)// && visibleEnemies[j] != null)
                {
                    float tempDist = Misc.DistanceBetween(squad, visibleEnemies[j].Squad);
                    if (tempDist < distance)
                    {
                        distance = tempDist;
                        enemy = visibleEnemies[j].Squad;
                    }
                }
            }
            if (distance <= dist)
            {
                squad.Ai.Target = enemy;
                bool cd = false;
                if(squad.UnitClass!=Class.Melee)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        if (squad.Units[i] != null && squad.Units[i].Cd > 0.3) cd = true;
                    }
                }
                if (CompareStrength(squad, enemy) && !cd || squad.Owner.Squads.Count <= 2)
                {
                    squad.Ai.State = State.Beat;
                }
                else
                {
                    squad.Ai.State = State.Flee;
                    Squad helper = null;
                    distance = 10;
                    for (int j = 0; j < squads.Count; j++)
                    {
                        if (squads[j].Ai.State == State.Find || squads[j].Ai.State == State.Wait)
                        {
                            float tempDist = Misc.DistanceBetween(squad, squads[j]);
                            if (tempDist < distance)
                            {
                                helper = squads[j];
                                distance = tempDist;
                            }
                        }
                    }
                    if (helper != null)
                    {
                        helper.Ai.State = State.Help;
                        helper.Ai.Target = squad;
                    }
                }
                return true;
            }
            else return false;
        }

        WarlordOrder AttackPoint (Squad squad, TileObject target)
        {
            if ((squad.UnitClass == Class.Archer || squad.UnitClass == Class.Mage) && target.ToString()=="Squad")
            {
                Squad targetSquad = (Squad)target;
                if(targetSquad.Ai.TempAction == Actions.Move || 
                    (targetSquad.Ai.TempAction!=Actions.Attack &&
                    (targetSquad.Ai.X != targetSquad.Position.X ||
                    targetSquad.Position.Y!=targetSquad.Ai.Y)))
                {
                    float speed = -100;
                    for(int i = 0; i<3;i++)
                    {
                        if(((Squad)target).Units[i]!=null)
                        {
                            speed = ((Squad)target).Units[i].Speed;
                            break;
                        }
                    }
                    int shift = squad.UnitClass == Class.Archer?3:1;
                    if(speed>=0)
                    {
                        shift = (int)(speed / (squad.UnitClass == Class.Archer?120:180));
                    }
                    int x = targetSquad.Position.X;
                    int y = targetSquad.Position.Y;
                    switch (targetSquad.Direction)
                    {
                        case Directions.Down:
                            y += shift;
                            break;
                        case Directions.Left:
                            x -= shift;
                            break;
                        case Directions.Right:
                            x += shift;
                            break;
                        case Directions.Up:
                            y -= shift;
                            break;

                    }
                    return new WarlordOrder(OrderType.Attack,x, y,squad);
                }
                else
                {
                    return new WarlordOrder(OrderType.Attack, target.Position.X, target.Position.Y,squad);
                }
            }
            else
            {
                return new WarlordOrder(OrderType.Attack, target.Position.X, target.Position.Y, squad);
            }
        }

        TilePriotity[,] priorityMap;
        public void OrderUpdate(int step)
        {
            Warlord enemy = this == battleField.FirstLord ? battleField.SecondLord : battleField.FirstLord;
            int[] aliveFlangs = new int[3];
            aliveFlangs[0] = LeftGroup.Count;
            aliveFlangs[1] = MainGroup.Count;
            aliveFlangs[2] = RightGroup.Count;
            if(step==0)
            {
                    UpdateInvisibleList();
                    priorityMap = CalculatePriorityMap(squads, enemy.Squads,
                        visibleEnemies, searchedFields);
                    if (visibleEnemies.Count > 0)
                    {
                        readyToSendArmy = true;
                    }
            }
            else
            {
                int i = step-1;
                float proportion = squads[i].Ai.Role != Role.Summoned ? (float)aliveFlangs[(int)squads[i].Ai.Role] /
                    Math.Max(1, aliveFlangs[0] + aliveFlangs[1] + aliveFlangs[2]) : -1;
                switch (squads[i].Ai.State)
                {
                    case State.Find:
                        if (!CheckForNearbyEnemies(squads[i], 12, visibleEnemies))
                        {
                            Point preferedDirection = new Point(squads[i].Position.X, squads[i].Position.Y);
                            int dirValue = int.MinValue;
                            if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, 2, 0))
                            {
                                preferedDirection.X = squads[i].Position.X + 2;
                                preferedDirection.Y = squads[i].Position.Y;
                                dirValue = GetValue(squads[i],
                                    priorityMap[squads[i].Position.X + 2, squads[i].Position.Y]);// +
                                //Directions.Right==squads[i].Direction?40:0;
                            }
                            if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, -2, 0))
                            {
                                int tempValue = GetValue(squads[i],
                                    priorityMap[squads[i].Position.X - 2, squads[i].Position.Y]);// +
                                //Directions.Left == squads[i].Direction ? 40 : 0;
                                if (tempValue > dirValue)
                                {
                                    dirValue = tempValue;
                                    preferedDirection.X = squads[i].Position.X - 2;
                                    preferedDirection.Y = squads[i].Position.Y;
                                }
                            }
                            if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, 0, 2))
                            {
                                int tempValue = GetValue(squads[i],
                                    priorityMap[squads[i].Position.X, squads[i].Position.Y + 2]);// +
                                //Directions.Down == squads[i].Direction ? 40 : 0;
                                if (tempValue > dirValue)
                                {
                                    dirValue = tempValue;
                                    preferedDirection.X = squads[i].Position.X;
                                    preferedDirection.Y = squads[i].Position.Y + 2;
                                }
                            }
                            if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, 0, -2))
                            {
                                int tempValue = GetValue(squads[i],
                                    priorityMap[squads[i].Position.X, squads[i].Position.Y - 2]);// +
                                // Directions.Up == squads[i].Direction ? 40 : 0;
                                if (tempValue > dirValue)
                                {
                                    dirValue = tempValue;
                                    preferedDirection.X = squads[i].Position.X;
                                    preferedDirection.Y = squads[i].Position.Y - 2;
                                }
                            }
                            #region Unluck
                            if (preferedDirection.X == squads[i].Position.X &&
                                preferedDirection.Y == squads[i].Position.Y)
                            {
                                if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, 1, 0))
                                {
                                    preferedDirection.X = squads[i].Position.X + 1;
                                    preferedDirection.Y = squads[i].Position.Y;
                                    dirValue = GetValue(squads[i],
                                        priorityMap[squads[i].Position.X + 1, squads[i].Position.Y]);// +
                                    //Directions.Right==squads[i].Direction?40:0;
                                }
                                if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, -1, 0))
                                {
                                    int tempValue = GetValue(squads[i],
                                        priorityMap[squads[i].Position.X - 1, squads[i].Position.Y]);// +
                                    //Directions.Left == squads[i].Direction ? 40 : 0;
                                    if (tempValue > dirValue)
                                    {
                                        dirValue = tempValue;
                                        preferedDirection.X = squads[i].Position.X - 1;
                                        preferedDirection.Y = squads[i].Position.Y;
                                    }
                                }
                                if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, 0, 1))
                                {
                                    int tempValue = GetValue(squads[i],
                                        priorityMap[squads[i].Position.X, squads[i].Position.Y + 1]);// +
                                    //Directions.Down == squads[i].Direction ? 40 : 0;
                                    if (tempValue > dirValue)
                                    {
                                        dirValue = tempValue;
                                        preferedDirection.X = squads[i].Position.X;
                                        preferedDirection.Y = squads[i].Position.Y + 1;
                                    }
                                }
                                if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, 0, -1))
                                {
                                    int tempValue = GetValue(squads[i],
                                        priorityMap[squads[i].Position.X, squads[i].Position.Y - 1]);// +
                                    // Directions.Up == squads[i].Direction ? 40 : 0;
                                    if (tempValue > dirValue)
                                    {
                                        dirValue = tempValue;
                                        preferedDirection.X = squads[i].Position.X;
                                        preferedDirection.Y = squads[i].Position.Y - 1;
                                    }
                                }
                            }
                            #endregion
                            if (preferedDirection.X == squads[i].Position.X &&
                                preferedDirection.Y == squads[i].Position.Y)
                            {
                                squads[i].Ai.State = State.Wait;
                            }
                            else
                            {
                                orders.Push(new WarlordOrder(OrderType.Move, preferedDirection.X,
                                    preferedDirection.Y, squads[i]));
                            }
                        }
                        break;
                    case State.Beat:
                        if (visibleEnemies.Find(x => x.Squad == squads[i].Ai.Target) != null)
                        {
                            bool cd = false;
                            if (squads[i].UnitClass != Class.Melee)
                            {
                                for (int j = 0; j < 4; j++)
                                {
                                    if (squads[i].Units[j] != null && squads[i].Units[j].Cd > 0.3) cd = true;
                                }
                            }
                            if (cd)
                            {
                                squads[i].Ai.State = State.Flee;
                            }
                            else
                            {
                                orders.Push(AttackPoint(squads[i], squads[i].Ai.Target));
                            }
                        }
                        else
                        {
                            squads[i].Ai.State = State.Find;
                        }
                        break;
                    case State.Flee:
                        if (visibleEnemies.Find(x => x.Squad == squads[i].Ai.Target) != null &&
                            Misc.DistanceBetween(squads[i], squads[i].Ai.Target) < 8 &&
                            ((Squad)(squads[i].Ai.Target)).Ai.State == State.Beat)
                        {
                            orders.Push(new WarlordOrder(OrderType.Move, Math.Min(battleField.Tiles.GetLength(0) - 1,
                                Math.Max(0, -squads[i].Ai.Target.Position.X + 2 * squads[i].Position.X)),
                                Math.Min(battleField.Tiles.GetLength(1), Math.Max(0,
                                -squads[i].Ai.Target.Position.Y + 2 * squads[i].Position.Y)), squads[i]));

                            if (squads[i].Ai.X == squads[i].Position.X && squads[i].Ai.Y == squads[i].Position.Y)
                            {
                                squads[i].Ai.State = State.Beat;
                            }
                        }
                        else
                        {
                            squads[i].Ai.State = State.Find;
                        }
                        break;
                    case State.Help:
                        if (squads[i].Ai.Target != null &&
                            visibleEnemies.Find(x => x.Squad == ((Squad)squads[i].Ai.Target).Ai.Target) != null &&
                            ((Squad)(squads[i].Ai.Target)).Ai.State == State.Flee)
                        {
                            orders.Push(AttackPoint(squads[i], ((Squad)squads[i].Ai.Target).Ai.Target));
                        }
                        else
                        {
                            squads[i].Ai.State = State.Find;
                        }
                        break;
                    case State.Hold:
                        //CheckForNearbyEnemies(tempSquads[i], 4, tempVisibleEnemies);
                        //TODO selfcheck
                        if (squads[i].UnitClass != Class.Melee)
                        {
                            if (Misc.DistanceBetween(squads[i].Ai.Target, squads[i]) > 4)
                            {
                                squads[i].Ai.Target = null;
                                for (int j = 0; j < visibleEnemies.Count; j++)
                                {
                                    if (Misc.DistanceBetween(squads[i], visibleEnemies[j].Squad) <= 4)
                                    {
                                        squads[i].Ai.Target = visibleEnemies[j].Squad;
                                        break;
                                    }
                                }
                            }
                            if (squads[i].Ai.Target != null)
                            {
                                orders.Push(AttackPoint(squads[i], squads[i].Ai.Target));
                            }
                            else
                            {
                                orders.Push(new WarlordOrder(OrderType.Move, squads[i].Position.X,
                                    squads[i].Position.Y, squads[i]));
                            }
                        }
                        break;
                    case State.Wait:
                        CheckForNearbyEnemies(squads[i], 12, visibleEnemies);
                        break;
                    case State.MoveForward:
                        if (readyToSendArmy)
                        {
                            orders.Push(new WarlordOrder(OrderType.Move, battleField.Tiles.GetLength(0) / 7 *
                                (side ? 6 : 1), squads[i].Position.Y, squads[i]));
                            if (!CheckForNearbyEnemies(squads[i], 12, visibleEnemies) &&
                                (Math.Abs(squads[i].Position.X - battleField.Tiles.GetLength(0) / 7 * (side ? 6 : 1)) <= 5))
                            {
                                squads[i].Ai.State = State.Find;
                            }
                        }
                        break;
                }
            }
        }
        
        
        void OrderUpdate()
        {
            while (thinking)
            {
                if (battleField.FirstLord != null && battleField.SecondLord != null)
                {
                    if (!suspendThinking && !beforeStart)
                    {
                        bool b = true;
                        Warlord enemy = this == battleField.FirstLord ? battleField.SecondLord : battleField.FirstLord;
                        List<Squad> tempSquads = new List<Squad>();
                        List<Squad> tempEnemySquads = new List<Squad>();
                        List<EnemySquad> tempVisibleEnemies = new List<EnemySquad>();
                        List<Point> tempSearchedFields = new List<Point>();
                        try
                        {
                            tempSquads.AddRange(this.squads);
                            tempEnemySquads.AddRange(enemy.Squads);
                            tempVisibleEnemies.AddRange(this.visibleEnemies);
                            tempSearchedFields.AddRange(this.searchedFields);
                        }
                        catch
                        {
                            b = false;
                        }
                        Thread.Sleep(30);
                        if (b)
                        {
                            Stack<WarlordOrder> orders = new Stack<WarlordOrder>();
                            TilePriotity[,] priorityMap = CalculatePriorityMap(tempSquads, tempEnemySquads,
                                tempVisibleEnemies, tempSearchedFields);
                            //
                            int[] aliveFlangs = new int[3];
                            aliveFlangs[0] = LeftGroup.Count;
                            aliveFlangs[1] = MainGroup.Count;
                            aliveFlangs[2] = RightGroup.Count;
                            // continue;
                            Thread.Sleep(30);
                            if (tempVisibleEnemies.Count > 0)
                            {
                                readyToSendArmy = true;
                            }
                            for (int i = 0; i < tempSquads.Count; i++)
                            {
                                float proportion = tempSquads[i].Ai.Role != Role.Summoned ? (float)aliveFlangs[(int)tempSquads[i].Ai.Role] /
                                    Math.Max(1, aliveFlangs[0] + aliveFlangs[1] + aliveFlangs[2]) : -1;
                                //TODO main logic
                                switch (tempSquads[i].Ai.State)
                                {
                                    //TODO state logic
                                    case State.Find:
                                        if (!CheckForNearbyEnemies(tempSquads[i], 12, tempVisibleEnemies))
                                        {
                                            Point preferedDirection = new Point(tempSquads[i].Position.X, tempSquads[i].Position.Y);
                                            int dirValue = int.MinValue;
                                            if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, 2, 0))
                                            {
                                                preferedDirection.X = tempSquads[i].Position.X + 2;
                                                preferedDirection.Y = tempSquads[i].Position.Y;
                                                dirValue = GetValue(tempSquads[i],
                                                    priorityMap[tempSquads[i].Position.X + 2, tempSquads[i].Position.Y]);// +
                                                //Directions.Right==squads[i].Direction?40:0;
                                            }
                                            if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, -2, 0))
                                            {
                                                int tempValue = GetValue(tempSquads[i],
                                                    priorityMap[tempSquads[i].Position.X - 2, tempSquads[i].Position.Y]);// +
                                                //Directions.Left == squads[i].Direction ? 40 : 0;
                                                if (tempValue > dirValue)
                                                {
                                                    dirValue = tempValue;
                                                    preferedDirection.X = tempSquads[i].Position.X - 2;
                                                    preferedDirection.Y = tempSquads[i].Position.Y;
                                                }
                                            }
                                            if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, 0, 2))
                                            {
                                                int tempValue = GetValue(tempSquads[i],
                                                    priorityMap[tempSquads[i].Position.X, tempSquads[i].Position.Y + 2]);// +
                                                //Directions.Down == squads[i].Direction ? 40 : 0;
                                                if (tempValue > dirValue)
                                                {
                                                    dirValue = tempValue;
                                                    preferedDirection.X = tempSquads[i].Position.X;
                                                    preferedDirection.Y = tempSquads[i].Position.Y + 2;
                                                }
                                            }
                                            if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, 0, -2))
                                            {
                                                int tempValue = GetValue(tempSquads[i],
                                                    priorityMap[tempSquads[i].Position.X, tempSquads[i].Position.Y - 2]);// +
                                                // Directions.Up == squads[i].Direction ? 40 : 0;
                                                if (tempValue > dirValue)
                                                {
                                                    dirValue = tempValue;
                                                    preferedDirection.X = tempSquads[i].Position.X;
                                                    preferedDirection.Y = tempSquads[i].Position.Y - 2;
                                                }
                                            }
                                            #region Unluck
                                            if (preferedDirection.X == tempSquads[i].Position.X &&
                                                preferedDirection.Y == tempSquads[i].Position.Y)
                                            {
                                                if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, 1, 0))
                                                {
                                                    preferedDirection.X = tempSquads[i].Position.X + 1;
                                                    preferedDirection.Y = tempSquads[i].Position.Y;
                                                    dirValue = GetValue(tempSquads[i],
                                                        priorityMap[tempSquads[i].Position.X + 1, tempSquads[i].Position.Y]);// +
                                                    //Directions.Right==squads[i].Direction?40:0;
                                                }
                                                if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, -1, 0))
                                                {
                                                    int tempValue = GetValue(tempSquads[i],
                                                        priorityMap[tempSquads[i].Position.X - 1, tempSquads[i].Position.Y]);// +
                                                    //Directions.Left == squads[i].Direction ? 40 : 0;
                                                    if (tempValue > dirValue)
                                                    {
                                                        dirValue = tempValue;
                                                        preferedDirection.X = tempSquads[i].Position.X - 1;
                                                        preferedDirection.Y = tempSquads[i].Position.Y;
                                                    }
                                                }
                                                if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, 0, 1))
                                                {
                                                    int tempValue = GetValue(tempSquads[i],
                                                        priorityMap[tempSquads[i].Position.X, tempSquads[i].Position.Y + 1]);// +
                                                    //Directions.Down == squads[i].Direction ? 40 : 0;
                                                    if (tempValue > dirValue)
                                                    {
                                                        dirValue = tempValue;
                                                        preferedDirection.X = tempSquads[i].Position.X;
                                                        preferedDirection.Y = tempSquads[i].Position.Y + 1;
                                                    }
                                                }
                                                if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, 0, -1))
                                                {
                                                    int tempValue = GetValue(tempSquads[i],
                                                        priorityMap[tempSquads[i].Position.X, tempSquads[i].Position.Y - 1]);// +
                                                    // Directions.Up == squads[i].Direction ? 40 : 0;
                                                    if (tempValue > dirValue)
                                                    {
                                                        dirValue = tempValue;
                                                        preferedDirection.X = tempSquads[i].Position.X;
                                                        preferedDirection.Y = tempSquads[i].Position.Y - 1;
                                                    }
                                                }
                                            }
                                            #endregion
                                            if (preferedDirection.X == tempSquads[i].Position.X &&
                                                preferedDirection.Y == tempSquads[i].Position.Y)
                                            {
                                                tempSquads[i].Ai.State = State.Wait;
                                            }
                                            else
                                            {
                                                orders.Push(new WarlordOrder(OrderType.Move, preferedDirection.X,
                                                    preferedDirection.Y, tempSquads[i]));
                                            }
                                        }

                                        break;
                                    case State.Beat:
                                        if (tempVisibleEnemies.Find(x => x.Squad == tempSquads[i].Ai.Target) != null)
                                        {
                                            bool cd = false;
                                            if (tempSquads[i].UnitClass != Class.Melee)
                                            {
                                                for (int j = 0; j < 4; j++)
                                                {
                                                    if (tempSquads[i].Units[j] != null && tempSquads[i].Units[j].Cd > 0.3) cd = true;
                                                }
                                            }
                                            if (cd)
                                            {
                                                tempSquads[i].Ai.State = State.Flee;
                                            }
                                            else
                                            {
                                                orders.Push(AttackPoint(tempSquads[i], tempSquads[i].Ai.Target));
                                            }
                                        }
                                        else
                                        {
                                            tempSquads[i].Ai.State = State.Find;
                                        }
                                        break;
                                    case State.Flee:
                                        if (tempVisibleEnemies.Find(x => x.Squad == tempSquads[i].Ai.Target) != null &&
                                            Misc.DistanceBetween(tempSquads[i], tempSquads[i].Ai.Target) < 8 &&
                                            ((Squad)(tempSquads[i].Ai.Target)).Ai.State == State.Beat)
                                        {
                                            orders.Push(new WarlordOrder(OrderType.Move, Math.Min(battleField.Tiles.GetLength(0) - 1,
                                                Math.Max(0, -tempSquads[i].Ai.Target.Position.X + 2 * tempSquads[i].Position.X)),
                                                Math.Min(battleField.Tiles.GetLength(1), Math.Max(0,
                                                -tempSquads[i].Ai.Target.Position.Y + 2 * tempSquads[i].Position.Y)), tempSquads[i]));

                                            if (tempSquads[i].Ai.X == tempSquads[i].Position.X && tempSquads[i].Ai.Y == tempSquads[i].Position.Y)
                                            {
                                                tempSquads[i].Ai.State = State.Beat;
                                            }
                                        }
                                        else
                                        {
                                            tempSquads[i].Ai.State = State.Find;
                                        }
                                        break;
                                    case State.Help:
                                        if (tempSquads[i].Ai.Target != null &&
                                            tempVisibleEnemies.Find(x => x.Squad == ((Squad)tempSquads[i].Ai.Target).Ai.Target) != null &&
                                            ((Squad)(tempSquads[i].Ai.Target)).Ai.State == State.Flee)
                                        {
                                            orders.Push(AttackPoint(tempSquads[i], ((Squad)tempSquads[i].Ai.Target).Ai.Target));
                                        }
                                        else
                                        {
                                            tempSquads[i].Ai.State = State.Find;
                                        }
                                        break;
                                    case State.Hold:
                                        //CheckForNearbyEnemies(tempSquads[i], 4, tempVisibleEnemies);
                                        //TODO selfcheck
                                        if (tempSquads[i].UnitClass != Class.Melee)
                                        {
                                            if (Misc.DistanceBetween(tempSquads[i].Ai.Target, tempSquads[i]) > 4)
                                            {
                                                tempSquads[i].Ai.Target = null;
                                                for (int j = 0; j < tempVisibleEnemies.Count; j++)
                                                {
                                                    if (Misc.DistanceBetween(tempSquads[i], tempVisibleEnemies[j].Squad) <= 4)
                                                    {
                                                        tempSquads[i].Ai.Target = tempVisibleEnemies[j].Squad;
                                                        break;
                                                    }
                                                }
                                            }
                                            if (tempSquads[i].Ai.Target != null)
                                            {
                                                orders.Push(AttackPoint(tempSquads[i], tempSquads[i].Ai.Target));
                                            }
                                            else
                                            {
                                                orders.Push(new WarlordOrder(OrderType.Move, tempSquads[i].Position.X,
                                                    tempSquads[i].Position.Y, tempSquads[i]));
                                            }
                                        }
                                        break;
                                    case State.Wait:
                                        CheckForNearbyEnemies(tempSquads[i], 12, tempVisibleEnemies);
                                        break;
                                    case State.MoveForward:
                                        if (readyToSendArmy)
                                        {
                                            orders.Push(new WarlordOrder(OrderType.Move, battleField.Tiles.GetLength(0) / 7 *
                                                (side ? 6 : 1), tempSquads[i].Position.Y, tempSquads[i]));
                                            if (!CheckForNearbyEnemies(tempSquads[i], 12, tempVisibleEnemies) &&
                                                (Math.Abs(tempSquads[i].Position.X - battleField.Tiles.GetLength(0) / 7 * (side ? 6 : 1)) <= 5))
                                            {
                                                tempSquads[i].Ai.State = State.Find;
                                            }

                                        }
                                        break;
                                }
                                Thread.Sleep(6);
                            }
                            if (this.orders.Count == 0)
                            {
                                this.orders = orders;
                            }
                        }
                    }
                    else
                    {
                        Thread.Sleep(100);
                    }
                }
            }
        }
        #endregion
    }
}
