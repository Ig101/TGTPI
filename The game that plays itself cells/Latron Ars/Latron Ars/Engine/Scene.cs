using Microsoft.Xna.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI.Engine
{

    struct SoundInfo
    {
        /*
         steel_cut
         steel_pierce
         magic_splash
         */
        int x;
        int y;
        int z;
        float level;
        string name;

        public int X { get { return x; } }
        public int Y { get { return y; } }
        public int Z { get { return z; } }
        public float Level { get { return level; } }
        public string Name { get { return name; } }

        public SoundInfo(int x, int y, int z, float level, string name)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.level = level;
            this.name = name;
        }
    }

    class Scene
    {
        public const int tileSize = 200;

        MissionDifficulty difficulty;
        public Random rand = new Random();
        Random gameRandom;

        PathFinding pathFinder;
        Hashtable natives = new Hashtable();
        Tile[,] tiles;

        List<GameObject> objects = new List<GameObject>();
        List<Actor> units = new List<Actor>();
        List<Missle> missles = new List<Missle>();
        List<SpecEffect> effects = new List<SpecEffect>();
        List<VertexPattern> patterns = new List<VertexPattern>();
        List<Particle> particles = new List<Particle>();

        Stack<SoundInfo> soundsQueue = new Stack<SoundInfo>();
        List<LogOnScene> messages = new List<LogOnScene>();

        Player firstPlayer;
        Player secondPlayer;
        Warlord firstLord {get{return firstPlayer.Warlord;}}
        Warlord secondLord { get { return secondPlayer.Warlord; } }
        float realCameraPositionX;
        float realCameraPositionY;
        float realZoom;

        Mission.PreSceneAction updateAction;
        int[] flags;

        List<Timer> timers = new List<Timer>();
        //WarlordsThinkingQueue thinkingQueue;
        //
        Winner winner = Winner.No;

        #region properties
        public float RealZoom { get { return realZoom; } set { realZoom = value; } }
        public float RealCameraPositionX { get { return realCameraPositionX; } set { realCameraPositionX = value; } }
        public float RealCameraPositionY { get { return realCameraPositionY; } set { realCameraPositionY = value; } }
        public MissionDifficulty Difficulty { get { return difficulty; } }
        public Stack<SoundInfo> SoundsQueue { get { return soundsQueue; } }
        public List<LogOnScene> Messages { get { return messages; } }
        public int[] Flags { get { return flags; } set { flags = value; } }
        public Winner Winner { get { return winner; } }
        public PathFinding PathFinder { get { return pathFinder; } }
        public Tile[,] Tiles { get { return tiles; } }
        public List<SpecEffect> Effects { get { return effects; } }
        public List<Timer> Timers { get { return timers; } }
        public Hashtable Natives { get { return natives; } }
        public List<Particle> Particles { get { return particles; } }
        public List<GameObject> Objects {get{return objects;}}
        public List<Actor> Units { get { return units; } }
        public List<Missle> Missles { get { return missles; } }
        public List<VertexPattern> Patterns { get { return patterns; } }
        public Warlord FirstLord { get { return firstLord; } }
        public Warlord SecondLord { get { return secondLord; } }
        public Player FirstPlayer { get { return firstPlayer; } }
        public Player SecondPlayer { get { return secondPlayer; } }
        #endregion

        public Tile GetTile (float x, float y)
        {
            if(x<0 || y<0 || x/tileSize>=tiles.GetLength(0) || y/tileSize>=tiles.GetLength(1)) return null;
            return tiles[(int)x / tileSize, (int)y / tileSize];
        }

        void BlurLandscape (int[,] heights, bool direction, int level, int x, int y)
        {
            if (!tiles[x, y].Flat)
            {
                int height = heights[x, y];
                float sum = 0f;
                float exp_value = -1.125f;
                float sqrt_value = 1.1968268412042980338198381798031f / 2;
                for (int i = 1; i < level; i++)
                {
                    float currentScale = (float)Math.Exp(exp_value * i * i);
                    int nx = 0;
                    int ny = 0;
                    if (direction)
                    {
                        nx = i;
                    }
                    else
                    {
                        ny = i;
                    }
                    if (x + nx >= 0 && x + nx < tiles.GetLength(0) && y + ny >= 0 && y + ny < tiles.GetLength(1))
                    {
                        height += (int)(currentScale * ((heights[x + nx, y + ny])));
                        sum += currentScale / 2;
                    }
                    if (x - nx >= 0 && x - nx < tiles.GetLength(0) && y - ny >= 0 && y - ny < tiles.GetLength(1))
                    {
                        height += (int)(currentScale * ((heights[x - nx, y - ny])));
                        sum += currentScale / 2;
                    }
                }
                float correction = 1f / sqrt_value - 2f * sum;
                height = (int)(height * correction);
                if ((height < 0) == (heights[x, y] >= 0))
                {
                    height = heights[x, y] >= 0 ? 0 : -1;
                }
                int maxDiff = 0;
                for (int x1 = -1; x1 <= 1; x1++)
                {
                    for (int y1 = -1; y1 <= 1; y1++)
                    {
                        if (x + x1 >= 0 && x + x1 < tiles.GetLength(0) && y + y1 >= 0 && y + y1 < tiles.GetLength(1) &&
                            Math.Abs(height - heights[x + x1, y + y1]) > Math.Abs(maxDiff))
                        {
                            maxDiff = height - heights[x + x1, y + y1];
                        }
                    }
                }
                if (Math.Abs(maxDiff) >= 35)
                {
                    height += (maxDiff > 0 ? 35 : -35) - maxDiff;
                }
                heights[x, y] = height;
            }
        }

        void RandomizeLandscape ()
        {
            int[,] heightMap = new int[tiles.GetLength(0), tiles.GetLength(1)];
            for (int x = 0; x < tiles.GetLength(0); x++)
            {
                for (int y = 0; y < tiles.GetLength(1); y++)
                {
                    heightMap[x, y] = (int)tiles[x, y].Height;
                }
            }
            //Random
            for(int i = 0; i<Math.Min(tiles.GetLength(0),tiles.GetLength(1))*2;i++)
            {
                int x = rand.Next(tiles.GetLength(0) - 1);
                int y = rand.Next(tiles.GetLength(1) - 1);
                if (!tiles[x, y].Flat)
                {
                    int height = (int)(heightMap[x, y] * (rand.NextDouble() * 0.6 + 0.7));
                    if ((height < 0) == (heightMap[x, y] >= 0))
                    {
                        height = heightMap[x, y] >= 0 ? 0 : -1;
                    }
                    heightMap[x, y] = height;
                }
                else
                {
                    int height = (int)(heightMap[x, y] * (rand.NextDouble() * 0.1 + 0.95));
                    if ((height < 0) == (heightMap[x, y] >= 0))
                    {
                        height = heightMap[x, y] >= 0 ? 0 : -1;
                    }
                    heightMap[x, y] = height;
                }
            }
            //Blur
            for(int x = 0; x<tiles.GetLength(0);x++)
            {
                for(int y=0; y<tiles.GetLength(1);y++)
                {
                    BlurLandscape(heightMap, true, 3, x, y);
                }
            }
            for (int x = 0; x < tiles.GetLength(0); x++)
            {
                for (int y = 0; y < tiles.GetLength(1); y++)
                {
                    BlurLandscape(heightMap, false, 3, x, y);
                }
            }
            //
            for (int x = 0; x < tiles.GetLength(0); x++)
            {
                for (int y = 0; y < tiles.GetLength(1); y++)
                {
                    if(tiles[x,y].Height>0 && heightMap[x,y]<0)
                    {
                        tiles[x, y].Height = 1;
                    }
                    else if (tiles[x, y].Height < 0 && heightMap[x, y] >= 0)
                    {
                        tiles[x, y].Height = -1;
                    }
                    else
                    {
                        tiles[x, y].Height = heightMap[x, y];
                    }
                    if (tiles[x, y].Height == 0) tiles[x, y].Height = 1;
                    if (tiles[x, y].Height < 0 && tiles[x, y].Height > -4) tiles[x, y].Height = -4;
                   // if (tiles[x, y].Name == "hill" && tiles[x, y].Height < 40) tiles[x, y].Height = 40;
                }
            }
        }

        public bool SetTile(int x, int y, string name)
        {
            if(x<0 || y<0 || x>=tiles.GetLength(0) || y>=tiles.GetLength(1))
            {
                return false;
            }
            tiles[x, y] = new Tile((Tile)natives[name],x,y, rand.Next(3));
            if(x==0 || y==0 || x == tiles.GetLength(0)-1 || y == tiles.GetLength(1)-1)
            {
                tiles[x, y].Unbearable = true;
            }
            return true;
        }

        void DecorOnTilesCreation ()
        {
            bool forest = false;
            int deltaZ;
            for(int x = 0; x<tiles.GetLength(0);x++)
            {
                for(int y = 0; y<tiles.GetLength(1);y++)
                {
                    GameObject obj;
                    switch (tiles[x,y].Name)
                    {
                        case "magic":
                            if ((tiles[x, y - 1].Name == "magic" && tiles[x-1, y].Name == "magic" && tiles[x-1, y-1].Name == "magic") &&
                                rand.NextDouble()<0.2)
                            {
                                obj = new GameObject(this, (int)((x+0.1) * tileSize), (int)((y+0.1) * tileSize),
                                -MathHelper.PiOver4, (GameObject)natives["crystal"], (float)rand.NextDouble()*0.2f+0.5f, Color.White);
                                  obj.Sprite.Name += ((rand.Next(100)%2)).ToString();
                                deltaZ = 10 - (int)obj.GetZ();
                                obj.Z += deltaZ;
                                obj.ViewZ = obj.Z;
                                objects.Add(obj);
                            }
                            break;
                        case "forest":
                            forest = true;
                            break;
                        case "ruins":
                            if ((tiles[x, y - 1].Height < tiles[x,y].Height+7 && 
                                tiles[x - 1, y].Height < tiles[x,y].Height+7  &&
                                tiles[x - 1, y - 1].Height < tiles[x,y].Height+7 ) &&
                                (tiles[x, y - 1].Name != "ruins" || tiles[x-1, y].Name != "ruins" || tiles[x-1, y-1].Name != "ruins"))
                            {
                                obj = new GameObject(this, (int)((x+0.1) * tileSize), (int)((y+0.1) * tileSize),
                                    -MathHelper.PiOver4, (GameObject)natives["column"], 0.8f, Color.White);
                                //  obj.Sprite.Name += ((rand.Next(100)%6)/5).ToString();
                                deltaZ = 10 - (int)obj.GetZ();
                                obj.Z += deltaZ;
                                obj.ViewZ = obj.Z;
                                objects.Add(obj);
                            }
                           if (tiles[x, y + 1].Height < tiles[x, y].Height +7 &&
                                (y + 1 == tiles.GetLength(1) || tiles[x, y + 1].Name != "ruins"))
                            {
                                obj = new GameObject(this, (int)((x+0.1) * tileSize), (int)((y+0.9) * tileSize),
                                    -MathHelper.PiOver4, (GameObject)natives["column"], 0.8f,Color.White);
                              //  obj.Sprite.Name += ((rand.Next(100) % 6) / 5).ToString();
                                deltaZ = 10 - (int)obj.GetZ();
                                obj.Z += deltaZ;
                                obj.ViewZ = obj.Z;
                                objects.Add(obj);
                            }
                            if (tiles[x + 1, y].Height < tiles[x, y].Height + 7 && 
                                (x + 1 == tiles.GetLength(0) || tiles[x + 1, y].Name != "ruins"))
                            {
                                obj = new GameObject(this, (int)((x+0.9) * tileSize), (int)((y+0.1) * tileSize),
                                    -MathHelper.PiOver4, (GameObject)natives["column"], 0.8f,Color.White);
                              //  obj.Sprite.Name += ((rand.Next(100) % 6) / 5).ToString();
                                deltaZ = 10 - (int)obj.GetZ();
                                obj.Z += deltaZ;
                                obj.ViewZ = obj.Z;
                                objects.Add(obj);
                            }
                            if (tiles[x+1,y+1].Height<tiles[x,y].Height+7 && ((x + 1 == tiles.GetLength(0) && y + 1 == tiles.GetLength(1)) ||
                                tiles[x + 1, y + 1].Name != "ruins"))
                            {
                                obj = new GameObject(this, (int)((x + 0.9) * tileSize), (int)((y+0.9) * tileSize),
                                    -MathHelper.PiOver4, (GameObject)natives["column"], 0.8f,Color.White);
                               // obj.Sprite.Name += ((rand.Next(100) % 6) / 5).ToString();
                                deltaZ = 10 - (int)obj.GetZ();
                                obj.Z += deltaZ;
                                obj.ViewZ = obj.Z;
                                objects.Add(obj);
                            }
                            break;
                    }
                }
            }
            #region ForestPattern
            if(forest)
            {
                patterns.Add(new VertexPattern(VertexPatternType.forest, new object[]{tiles,objects}, rand));
            }
            #endregion
            #region ColumnCorrector
            List<List<GameObject>> objectsGroups = new List<List<GameObject>>();
            foreach(GameObject obj in objects)
            {
                if(obj.Sprite.Name == "column")
                {
                    bool b = false;
                    foreach(List<GameObject> objGroup in objectsGroups)
                    {
                        for(int i = 0; i<objGroup.Count;i++)
                        {
                            if(objGroup[i]!=null)
                            {
                                if(Misc.DistanceBetween(obj,objGroup[i])<Scene.tileSize/3)
                                {
                                    objGroup.Add(obj);
                                    b = true;
                                    break;
                                }
                            }
                        }
                        if (b) break;
                    }
                    if(!b)
                    {
                        List<GameObject> objs = new List<GameObject>();
                        objs.Add(obj);
                        objectsGroups.Add(objs);
                    }
                }
            }
            foreach(List<GameObject> objGroup in objectsGroups)
            {
                Vector2 sum = Vector2.Zero;
                foreach (GameObject obj in objGroup)
                {
                    sum += new Vector2(obj.X, obj.Y);
                }
                sum /= objGroup.Count;
                foreach (GameObject obj in objGroup)
                {
                    obj.X = sum.X;
                    obj.Y = sum.Y;
                }
                for(int i = 1; i<objGroup.Count;i++)
                {
                    objects.Remove(objGroup[i]);
                }
            }
            #endregion
        }

        public Scene (Hashtable natives, Player firstPlayer, Player secondPlayer, Mission mission, int seed)
        {
            this.difficulty = mission.Difficulty;
            winner = Winner.No;
            this.firstPlayer = firstPlayer;
            this.secondPlayer = secondPlayer;
            gameRandom = new Random(seed);
            pathFinder = new PathFinding();
            this.natives = natives;
            this.tiles = new Tile[mission.TileSet.GetLength(0)+4, mission.TileSet.GetLength(1)+4];
            for(int x=0;x<tiles.GetLength(0);x++)
            {
                for(int y=0;y<tiles.GetLength(1);y++)
                {
                    if(x<2 || x>tiles.GetLength(0)-3 || y<2 || y>tiles.GetLength(1)-3)
                    {
                        SetTile(x, y, "tile_hill");
                    }
                    else
                    {
                        if (firstPlayer.TileSet[x - 2, y - 2] != "nothing")
                        {
                            SetTile(x, y, "tile_" + firstPlayer.TileSet[x - 2, y - 2]);
                        }
                        else if (secondPlayer.TileSet[x - 2, y - 2] != "nothing")
                        {
                            SetTile(x, y, "tile_" + secondPlayer.TileSet[x - 2, y - 2]);
                        }
                        else SetTile(x, y, "tile_grass");
                    }
                }
            }
            RandomizeLandscape();
            DecorOnTilesCreation();
            foreach (GameObject obj in objects)
            {
                obj.Update(10000);
            }
            firstPlayer.CreateWarlordObject(this, true);
            secondPlayer.CreateWarlordObject(this, false);
            if (mission.Action != null) mission.Action(this);
            this.updateAction = mission.UpdateAction;
            //thinkingQueue = new WarlordsThinkingQueue(firstLord, secondLord);
        }

        public void RemoveAllWarlords ()
        {
            FirstLord.Thinking = false;
            SecondLord.Thinking = false;
        }

        public Scene (Hashtable natives, Tile[,] tiles)
        {
            this.natives = natives;
            this.tiles = tiles;
        }

        #region WinCondition
        void DeclareWinnerAfterTimer (object[] objs)
        {
            this.winner = (bool)objs[0] ? Winner.First : Winner.Second;
        }

        public void DeclareWinner(bool side)
        {
            timers.Add(new Timer(0.4f, DeclareWinnerAfterTimer, new object[] { side }));
        }
        #endregion

        #region Update
        public void UpdateParticles (float milliseconds, int cameraX, int cameraY, float zoom, Hashtable outerSprites)
        {
            for (int i = 0; i < particles.Count;i++ )
            {
                if(!particles[i].Update(milliseconds))
                {
                    particles.RemoveAt(i);
                    i--;
                }
            }
                foreach (Missle obj in missles)
                {
                    int x = (int)(((obj.X - obj.Y) - cameraX + cameraY - 2) * zoom) + 1280;
                    int y = (int)(((obj.X + obj.Y) * 0.454f - obj.GetZ() * 3 - cameraY - cameraX - 17) * zoom) + 800;
                    if (obj.Sprite.Emitters != null)
                        foreach (ParticleEmitter emitter in obj.Sprite.Emitters)
                        {
                            if (!emitter.Hiden[(int)obj.Sprite.Animation][(int)obj.Sprite.Frame])
                            {
                                emitter.Update(milliseconds, this, obj.Sprite, (OuterSprite)outerSprites[obj.Sprite.Name]);
                            }
                        }
                }
            foreach (Actor obj in units)
            {
                int x = (int)(((obj.X - obj.Y) - cameraX + cameraY - 2) * zoom) + 1280;
                int y = (int)(((obj.X + obj.Y) * 0.454f - obj.GetZ() * 3 - cameraY - cameraX - 17) * zoom) + 800;
                if(obj.Sprite.Emitters!=null)
                    foreach (ParticleEmitter emitter in obj.Sprite.Emitters)
                    {
                        if (!emitter.Hiden[(int)obj.Sprite.Animation][(int)obj.Sprite.Frame])
                        {
                            emitter.Update(milliseconds, this, obj.Sprite, (OuterSprite)outerSprites[obj.Sprite.Name]);
                        }
                    }
            }
            foreach (GameObject obj in objects)
            {
                int x = (int)(((obj.X - obj.Y) - cameraX + cameraY - 2) * zoom) + 1280;
                int y = (int)(((obj.X + obj.Y) * 0.454f - obj.GetZ() * 3 - cameraY - cameraX - 17) * zoom) + 800;
                if (obj.Sprite.Emitters != null)
                    foreach (ParticleEmitter emitter in obj.Sprite.Emitters)
                    {
                        if (!emitter.Hiden[(int)obj.Sprite.Animation][(int)obj.Sprite.Frame])
                        {
                            emitter.Update(milliseconds,this, obj.Sprite, (OuterSprite)outerSprites[obj.Sprite.Name]);
                        }
                    }
            }
            foreach (SpecEffect obj in effects)
            {
                int x = (int)(((obj.X - obj.Y) - cameraX + cameraY - 2) * zoom) + 1280;
                int y = (int)(((obj.X + obj.Y) * 0.454f - obj.GetZ() * 3 - cameraY - cameraX - 17) * zoom) + 800;
                if (obj.Sprite.Emitters != null)
                    foreach (ParticleEmitter emitter in obj.Sprite.Emitters)
                    {
                        if (!emitter.Hiden[(int)obj.Sprite.Animation][(int)obj.Sprite.Frame])
                        {
                            emitter.Update(milliseconds, this, obj.Sprite, (OuterSprite)outerSprites[obj.Sprite.Name]);
                        }
                    }
            }
        }
        
        public void Update(float milliseconds)
        {
           /* if(thinkingQueue!=null)
            {
                thinkingQueue.Update();
            }*/
            for (int i = 0; i < messages.Count;i++ )
            {
                if(i==0)
                {
                    messages[i].UpdateProgress(milliseconds);
                }
                messages[i].Update(milliseconds);
                if(messages[i].RemainedTime<=0)
                {
                    messages.RemoveAt(i);
                    i--;
                }
            }
            for (int i = 0; i < timers.Count; i++)
            {
                timers[i].Time -= milliseconds / 1000;
                switch (timers[i].ToString())
                {
                    case "Periodic":
                        ((PeriodicTimer)timers[i]).Action(timers[i].Objects, milliseconds);
                        if (timers[i].Time <= 0 || ((PeriodicTimer)timers[i]).Condition(timers[i].Objects))
                        {
                            timers.RemoveAt(i);
                            i--;
                        }
                        break;
                    default:
                        if (timers[i].Time <= 0)
                        {
                            timers[i].Act(timers[i].Objects);
                            timers.RemoveAt(i);
                            i--;
                        }
                        break;
                }
            }
            #region GC
            //((Sprite)natives["water"]).Update(milliseconds, 0.25f);
            for (int i = 0; i < objects.Count;i++ )
            {
                objects[i].Update(milliseconds);
                if (!objects[i].Alive)
                {
                    objects.RemoveAt(i);
                    i--;
                }
            }
            for (int i = 0; i < missles.Count; i++)
            {
                missles[i].Update(milliseconds);
                missles[i].Sprite.Update(milliseconds, 1);
                missles[i].MoveIt(milliseconds);
                if (!missles[i].Alive)
                {
                    missles.RemoveAt(i);
                    i--;
                }
            }
            for (int i = 0; i < units.Count; i++)
            {
                units[i].MoveIt(milliseconds);
                units[i].Update(milliseconds);
                units[i].Sprite.Update(milliseconds,
                    units[i].Sprite.Animation == Animation.Move || units[i].Sprite.Animation == Animation.MoveCd ? units[i].SpeedMod : 1);
                if (!units[i].Alive)
                {
                    bool b = true;
                    for (int k = 0; k < units[i].TempSquad.Units.Length;k++ )
                    {
                        if(units[i] == units[i].TempSquad.Units[k])
                        {
                            units[i].TempSquad.Units[k] = null;
                        }
                        else if (units[i].TempSquad.Units[k]!=null)
                        {
                            b = false;
                        }
                    }
                    if(b)
                    {
                        units[i].TempSquad.Owner.Squads.Remove(units[i].TempSquad);
                        units[i].TempSquad.Owner.LeftGroup.Remove(units[i].TempSquad);
                        units[i].TempSquad.Owner.MainGroup.Remove(units[i].TempSquad);
                        units[i].TempSquad.Owner.RightGroup.Remove(units[i].TempSquad);
                        for(int x = -1; x<=1;x++)
                        {
                            for(int y = -1;y<=1;y++)
                            {
                                if(tiles[units[i].TempSquad.Position.X+x,units[i].TempSquad.Position.Y+y].TempObject == units[i].TempSquad)
                                {
                                    tiles[units[i].TempSquad.Position.X + x, units[i].TempSquad.Position.Y + y].TempObject = null;
                                }
                            }
                        }
                    }
                    if(units[i].DeathEffect!=null) units[i].DeathEffect(units[i]);
                    units[i].TempSquad = null;
                    units.RemoveAt(i);
                    i--;
                }
            }
            if(firstLord!=null)
            {
                firstLord.WarlordUpdate(milliseconds);
            }
            if (secondLord != null)
            {
                secondLord.WarlordUpdate(milliseconds);
            }
            for (int i = 0; i < effects.Count; i++)
            {
                if(effects[i].TimeToEnd>-100) effects[i].TimeToEnd -= milliseconds / 1000f;
                if (effects[i].TimeToEnd <= 0 && effects[i].TimeToEnd > -100) effects[i].Alive = false;
                if (!effects[i].Alive)
                {
                    effects.RemoveAt(i);
                    i--;
                }
                else
                {
                    effects[i].Update(milliseconds);
                    effects[i].Sprite.Update(milliseconds,1);
                }
            }
            #endregion
            if(updateAction!=null) updateAction(this);
        }
        #endregion

        #region Deaths
        public void DestroyObjectWithoutCorpse (GameObject missle)
        {
            missle.Alive = false;
        }

        public void DestroyObjectWithCorpse (Actor actor)
        {
            PlaySound(actor, actor.DeathSound);
            CreateCorpse(actor, (int)actor.X, (int)actor.Y, (int)actor.Z, actor.Angle);
            actor.Alive = false;
        }

        #endregion

        #region Creations
        public bool CreateCorpse(out SpecEffect effect, GameObject native, int x, int y, int z, float angle)
        {
            SpecEffect nativeEffect = (SpecEffect)natives[native.Name+"_corpse"];
            if(nativeEffect == null)
            {
                effect=null;
                return false;
            }
            effect = new SpecEffect(this, x, y, z, angle, nativeEffect.Size, nativeEffect.Sprite,
                nativeEffect.TimeToEnd,((Actor)native).Owner,true);
            effects.Add(effect);
            return true;
        }

        public bool CreateCorpse(GameObject native, int x, int y, int z, float angle)
        {
            SpecEffect effect;
            return CreateCorpse(out effect, native, x, y, z, angle);
        }

        public bool CreateEffect(out SpecEffect effect, int x, int y, int z, float size, Sprite sprite,
            float timeToEnd, float angle, Warlord owner, bool alphaDecrease)
        {
            effect = new SpecEffect(this, x, y, z, angle, size, sprite, timeToEnd,owner, alphaDecrease);
            effects.Add(effect);
            return true;
        }

        public bool CreateEffect(int x, int y, int z, float size, Sprite sprite,
            float timeToEnd, float angle, Warlord owner, bool alphaDecrease)
        {
            SpecEffect effect;
            return CreateEffect(out effect, x, y, z, size, sprite, timeToEnd, angle,owner, alphaDecrease);
        }

        public bool CreateMissle (out Missle missle, int x, int y, float angle, Missle native, Actor master)
        {
            missle = new Missle(this, x, y, angle, native, master);
            missles.Add(missle);
            return true;
        }

        public bool CreateMissle(int x, int y, float angle, Missle native, Actor master)
        {
            Missle missle;
            return CreateMissle(out missle, x, y, angle, native, master);
        }
        #endregion

        public void PlaySound (int x, int y, int z, float level, string name)
        {
            soundsQueue.Push(new SoundInfo(x, y, z, level, name));
        }

        public void PlaySound (GameObject obj, float level, string name)
        {
            PlaySound((int)obj.X, (int)obj.Y, (int)obj.ViewZ, level, name);
        }

        public void PlaySound (GameObject obj, string name)
        {
            PlaySound(obj, 1, name);
        }
        
        public void PlaySound (int x, int y, int z, string name)
        {
            PlaySound(x, y, z, 1, name);
        }
    }
}
