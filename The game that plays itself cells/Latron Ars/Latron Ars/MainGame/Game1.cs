using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TGTPI.Engine;

namespace TGTPI
{
    /// <summary>
    /// This is the main type for your game.
    /// </summary>
    public enum Font { Large, Medium, Small, System};
    public enum Resolution:int { R640x400, R640x480, R800x480, R800x600, R1024x768, R1280x720, R1280x768, R1366x768, RYours};
    
    struct Star
    {
        Point position;
        int side;
        Color color;

        public Point Position { get { return position; } }
        public int Side { get { return side; } }
        public Color Color { get { return color; } }

        public Star (Point pos, int side, Color color)
        {
            this.position = pos;
            this.side = side;
            this.color = color;
        }
    }

    struct ControlsState
    {
        Point mousePosition;
        bool leftButtonState;
        bool middleButtonState;
        bool rightButtonState;
        int wheelState;
        bool[] keysState;

        public Point MousePosition { get { return mousePosition; } }
        public bool LeftButtonState { get { return leftButtonState; } }
        public bool MiddleButtonState { get { return middleButtonState; } }
        public bool RightButtonState { get { return rightButtonState; } }
        public int WheelState { get { return wheelState; } }
        public bool[] KeysState { get { return keysState; } }

        public ControlsState (Point mousePosition, bool leftButtonState, bool middleButtonState, bool rightButtonState,
            int wheelState, bool[] keysState)
        {
            this.mousePosition = mousePosition;
            this.leftButtonState = leftButtonState;
            this.middleButtonState = middleButtonState;
            this.rightButtonState = rightButtonState;
            this.wheelState = wheelState;
            this.keysState = keysState;
        }
    }

    partial class Game1 : Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        Resolution resolution;
        Resolution winResolution;
        Resolution resolutionToChange;
        Resolution winResolutionToChange;
        bool fullscreenToChange;

        public bool Fullscreen { get { return fullScreen; } set { fullScreen = value; } }
        public bool FullscreenToChange { get { return fullscreenToChange; } set { fullscreenToChange = value; } }
        public Resolution ResolutionToChange { get { return resolutionToChange; } set { resolutionToChange = value; } }
        public Resolution WinResolutionToChange { get { return winResolutionToChange; } set { winResolutionToChange = value; } }
        public Resolution Resolution { get { return resolution; } set { resolution = value; } }
        public Resolution WinResolution { get { return winResolution; } set { winResolution = value; } }
        public string LanguageName { get { return languageName; } set { languageName = value; } }

        float sc;
        Matrix scale;
        Matrix scaleReverse;
        //
        float zoomDef = 1.0f;
        float zoom;
        bool misc;
        bool fullScreen;
        bool postprocessing;
        bool help;
        float speedUp;
        public float SpeedUp { get { return speedUp; } }
        public bool Help { get { return help; } set { help = value; } }
        int volume = 100;
        int soundVolume = 40;
        Keys[] keys;
        string languageName;
        
        bool healthBars = true;
        public bool HealthBars { get { return healthBars; } }
        public Random r = new Random();
        //
        int fps;
        float time;
        int fpsScreen;
        //
        Profile mainProfile;
        public Profile MainProfile { get { return mainProfile; } }
        //
        Mode tempMode;
        Mode targetMode;
        //
        ControlsState controlsPrevState;
        bool noMainAnimation;
        Rectangle screenBounds;
        public Rectangle ScreenBounds { get { return screenBounds; } }
        public List<string> Languages { get { return languages; } }
        //
        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
           // IsFixedTimeStep = false;
           // graphics.SynchronizeWithVerticalRetrace = false;
        }

        protected override void Initialize()
        {
            graphics.PreferMultiSampling = true;
            RasterizerState state = new RasterizerState();
            state.MultiSampleAntiAlias = true;
            state.CullMode = CullMode.CullCounterClockwiseFace;
            GraphicsDevice.RasterizerState = state;
            graphics.ApplyChanges();
            //
            LoadConfig();
            //
            controlsPrevState = new ControlsState(new Point(0, 0), false, false, false, 0, new bool[keys.Length]);
            int resol = fullScreen ? (int)resolution : (int)winResolution;
            graphics.PreferredBackBufferWidth =
                resol <= 1 ? 640 :
                resol == 2 || resol == 3 ? 800 :
                resol == 4 ? 1024 :
                resol == 5 || resol == 6 ? 1280 :
                resol == 7 ? 1366 :
                GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            graphics.PreferredBackBufferHeight =
                resol == 0 ? 400 :
                resol == 1 || resol == 2 ? 480 :
                resol == 3 ? 600 :
                resol == 4 || resol == 6 || resol == 7 ? 768 :
                resol == 5 ? 720 :
                GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
            graphics.ApplyChanges();
            //
            if (fullScreen) ToggleFullScreen();
            ChangeScale();
            Modes.Add("loadingScreen", new Mode(null, new HudElement[]{
                    new SpriteElement("loadingScreen", -160,-100,2880,1800,"loadingScreen",Color.White,new Rectangle(0,0,1415,849),
                        false,false),
                    new LoadingWheelElement("loading", 2400,1460,200,200,"loadingWheel",Color.White,1,Game1.LoadData,false,false),
                    new LabelElement("loading_name",40,1420,2560,"loading",true,false,new Color(255,243,113),Font.Large,false,false)
                    }, 5, "loadingScreen", Mode.BlackGlow, null, false));
            graphics.GraphicsDevice.SamplerStates[0] = new SamplerState()
            {
                AddressU = TextureAddressMode.Clamp,
                AddressV = TextureAddressMode.Clamp,
                Filter = TextureFilter.Anisotropic,
                MaxAnisotropy = 8
            };
            spriteBatch = new SpriteBatch(GraphicsDevice);
            GoToLoadingMode(new object[]{this,"main_modif"}, Game1.LoadData);
            misc = true;
            base.Initialize();
        }


        protected override void Update(GameTime gameTime)
        {
            if(IsActive)
            {
                MouseState mState = Mouse.GetState();
                KeyboardState kState = Keyboard.GetState();
                Vector2 mouseStateCorrected = new Vector2(mState.X - (GraphicsDevice.Viewport.Width - sc * 2560) / 2,
                    mState.Y - (GraphicsDevice.Viewport.Height - sc * 1600) / 2);
                Vector2 mousePos = Vector2.Transform(
                    new Vector2(mouseStateCorrected.X, mouseStateCorrected.Y), scaleReverse);
                bool[] keysState = new bool[keys.Length];
                for(int i =0; i<keys.Length;i++)
                {
                    keysState[i] = kState.IsKeyDown(keys[i]);
                }
                ControlsState controlsState = new ControlsState(new Point((int)mousePos.X, (int)mousePos.Y),
                    mState.LeftButton == ButtonState.Pressed, mState.MiddleButton == ButtonState.Pressed,
                    mState.RightButton == ButtonState.Pressed, mState.ScrollWheelValue, keysState);
                //
                tempMode.ModeUpdate(gameTime.ElapsedGameTime.Milliseconds);
                if(tempMode.AnimationProgress>=1)
                {
                    tempMode.Update(this, controlsState, controlsPrevState, gameTime.ElapsedGameTime.Milliseconds);
                }
                if(tempMode.AnimationProgress<=0)
                {
                    ChangeModeToTarget();
                }
                //
                controlsPrevState = controlsState;
            }
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Transparent);
            List<Mode> drawableModes = new List<Mode>();
            drawableModes.Add(tempMode);
            while(drawableModes[drawableModes.Count-1].Parent!=null)
            {
                drawableModes.Add(drawableModes[drawableModes.Count - 1].Parent);
            }
            tempMode.DrawPreActionsUpdate(this, Color.White);
          /*  Color shadingColor;
            if (targetMode != null && targetMode != tempMode.Parent && targetMode.Parent != tempMode)
            {
                shadingColor = new Color(tempMode.AnimationProgress*0.8f, 
                    tempMode.AnimationProgress*0.8f, tempMode.AnimationProgress*0.8f, 1);
            }
            else shadingColor = new Color(0.8f,0.8f,0.8f,1);*/
            bool noAnimation = false;
            bool[] noAnimations = new bool[drawableModes.Count];
            for (int i = 0; i < noAnimations.Length;i++ )
            {
                if (!noAnimation && (drawableModes[i] == targetMode || drawableModes[0].AnimationDirection))
                {
                    noAnimation = true;
                }
                noAnimations[i] = noAnimation ? noMainAnimation : false;
            }
            for (int i = drawableModes.Count - 1; i >= 0; i--)
            {
                drawableModes[i].Draw(this, i == 0, Color.White, noAnimations[i]);
            }
            if (misc && tempMode.Name!="loadingScreen")
            {
                BeginDrawing(SpriteSortMode.Immediate, null);
                fps++;
                time += gameTime.ElapsedGameTime.Milliseconds;
                if (time > 1000)
                {
                    fpsScreen = fps;
                    fps = 0;
                    time = 0;
                }
                DrawString(Font.Small, fpsScreen.ToString(), true, new Point(2460, 1500), 1000, Color.White);
                EndDrawing();
            }
            if (tempMode.CursorEnabled && textures["cursor"] != null)
            {
                spriteBatch.Begin();
                spriteBatch.Draw(((Texture2D)textures["cursor"]), 
                    new Vector2(Mouse.GetState().Position.X, Mouse.GetState().Position.Y),
                    new Rectangle(0, 0, 32, 32), Color.White,
                    (float)Math.PI * 12 / 9, new Vector2(32, 16), 0.5f, SpriteEffects.None, 0);
                spriteBatch.End();
            }
            if (tempMode == (Mode)modes["game_container"])
            {
                GameElement gameElement = (GameElement)tempMode.Elements[0];
                gameElement.PostProcessing = postprocessing;
                gameElement.Scene.RemoveAllWarlords();
                GoToMode("main");
                gameElement.Ignored = false;
            }
            base.Draw(gameTime);
        }

        #region ModesOperations
        void SetTempMode (Mode mode)
        {
            if(mode.Name == "loadingScreen")
            {
                LoadingWheelElement wheel = (LoadingWheelElement)mode.Elements[1];
                wheel.PreLoadingMethod(wheel.Objects);
            }
            tempMode = mode;
            if(tempMode.Action!=null) tempMode.Action(this, mode);
        }

        void ChangeModeToTarget()
        {
            bool b = true;
            Mode checkedMode = tempMode;
            while(checkedMode.Parent!=null)
            {
                b = b && checkedMode.Parent != targetMode;
                checkedMode = checkedMode.Parent;
            }
            if (b)
            {
                targetMode.AnimationDirection = true;
            }
            SetTempMode(targetMode);
            targetMode = null;
        }

        public void GoToLoadingMode (object[] objects, LoadingWheelElement.LoadingMethod method)
        {
            Mode loadingMode = (Mode)modes["loadingScreen"];
            LoadingWheelElement wheel = (LoadingWheelElement)loadingMode.Elements[1];
            wheel.Objects = objects;
            wheel.PreLoadingMethod = method;
            GoToMode(loadingMode);
        }

        public void GoToMode (Mode mode)
        {
            List<Mode> firstModes = new List<Mode>();
            Mode checkMode = tempMode;
            while(checkMode!=null)
            {
                firstModes.Add(checkMode);
                checkMode = checkMode.Parent;
            }
            noMainAnimation = false;
            checkMode = mode;
            while(checkMode!=null)
            {
                for(int i = 0; i<firstModes.Count;i++)
                {
                    if(firstModes[i] == checkMode)
                    {
                        noMainAnimation = true;
                        break;
                    }
                }
                if(noMainAnimation)
                {
                    break;
                }
                else
                {
                    checkMode = checkMode.Parent;
                }
            }
            if (mode.Parent == tempMode)
            {
                SetTempMode(mode);
                tempMode.AnimationDirection = true;
            }
            else
            {
                tempMode.AnimationDirection = false;
                targetMode = mode;
            }
        }

        public void GoToMode (string modeName)
        {
            GoToMode((Mode)modes[modeName]);
        }
        #endregion

        #region Config
        public void LoadOptionsMenu()
        {
            Mode settings = (Mode)Modes["settings"];
            //11
            ((ButtonElement)settings.Elements[11]).Text = Id2Str(languageName);
            int languageNumber = 0;
            for (int i = 0; i < languages.Count; i++)
            {
                if (languages[i] == languageName)
                {
                    languageNumber = i;
                    break;
                }
            }
            ((ButtonElement)settings.Elements[11]).Name = languageNumber.ToString();
            ((SlideElement)settings.Elements[12]).Position = speedUp - 1;
            ((ButtonElement)settings.Elements[13]).Name = ((int)(fullScreen ? resolution : winResolution)).ToString();
            ((ButtonElement)settings.Elements[13]).Text = GraphicsDevice.Viewport.Width + "x" + GraphicsDevice.Viewport.Height +
                (((fullScreen ? resolution : winResolution) == Resolution.RYours) ?
                " (" + Id2Str("yours") + ")" :
                "");
            ((CheckBoxElement)settings.Elements[14]).Check = fullScreen;
            ((CheckBoxElement)settings.Elements[15]).Check = postprocessing;
            ((SlideElement)settings.Elements[16]).Position = volume / 100f;
            ((SlideElement)settings.Elements[17]).Position = soundVolume / 100f;
            resolutionToChange = resolution;
            winResolutionToChange = winResolution;
            fullscreenToChange = fullScreen;
        }

        void LoadConfig()
        {
            #region Langs
            FileInfo[] files = new DirectoryInfo(Environment.CurrentDirectory + "\\langs").GetFiles();
            int k = 0;
            for (int i = 0; i < files.Length;i++ )
            {
                if(files[i].Extension == ".mrc")
                {
                    languages.Add(files[i].Name.Split(new char[]{'.'})[0]);
                    if (files[i].Name == "ru.mrc") languageName = languages[k];
                    k++;
                }
            }
            #endregion
            fullScreen = false;
            postprocessing = true;
            help = false;
            speedUp = 1f;
            base.Initialize();
            zoom = zoomDef;
            keys = new Keys[18];
            keys[0] = Keys.Enter;
            keys[1] = Keys.Escape;
            //MapAndMenuControl
            keys[2] = Keys.Left;
            keys[3] = Keys.Right;
            keys[4] = Keys.Up;
            keys[5] = Keys.Down;
            //Zoom
            keys[6] = Keys.Subtract;
            keys[7] = Keys.Add;
            //
            keys[8] = Keys.PrintScreen;
            //
            keys[9] = Keys.Q;
            keys[10] = Keys.E;
            keys[11] = Keys.R;
            keys[12] = Keys.T;
            keys[13] = Keys.F;
            keys[14] = Keys.A;
            keys[15] = Keys.D;
            keys[16] = Keys.W;
            keys[17] = Keys.S;
            //
            if (File.Exists(Environment.CurrentDirectory + "//langs//temp.mrc"))
            {
                byte[] strsB = Magic.Restore(Environment.CurrentDirectory + "//langs//temp.mrc");
                string[] strS = Encoding.GetEncoding(1251).GetString(strsB).Split(new char[] { '\0' });
                string[] strsS = strS[0].Split(new char[] { '\n' });
                foreach (string s in strsS)
                {
                    string[] strs = s.Split(new char[] { '@' });
                    if (strs.Length >= 2)
                    {
                        strings.Add(strs[0], strs[1]);
                    }
                }
            }
            resolution = Resolution.RYours;
            winResolution = Resolution.R800x480;
            if (File.Exists(Environment.CurrentDirectory + "//config.ini"))
            {
                StreamReader reader = new StreamReader(Environment.CurrentDirectory + "//config.ini", Encoding.UTF8);
                bool b;
                int fs;
                reader.ReadLine();
                string[] strs = reader.ReadLine().Split(new char[] { '=' });
                if (strs.Length == 2)
                {
                    b = int.TryParse(strs[1], out fs);
                    if (b) help = fs != 0;
                }
                strs = reader.ReadLine().Split(new char[] { '=' });
                if (strs.Length == 2)
                {
                    b = int.TryParse(strs[1], out fs);
                    if (b) misc = fs != 0;
                }
                strs = reader.ReadLine().Split(new char[] { '=' });
                if (strs.Length == 2)
                {
                    float fs2;
                    b = float.TryParse(strs[1], out fs2);
                    if (b) speedUp = fs2;
                }
                strs = reader.ReadLine().Split(new char[] { '=' });
                if (strs.Length == 2)
                {
                    b = int.TryParse(strs[1], out fs);
                    healthBars = (b && fs == 1);
                }
                strs = reader.ReadLine().Split(new char[] { '=' });
                if (strs.Length == 2)
                {
                    for(int i = 0; i<languages.Count;i++)
                    {
                        if(strs[1] == languages[i])
                        {
                            languageName = languages[i];
                            break;
                        }
                    }
                }
                strs = reader.ReadLine().Split(new char[] { '=' });
                if (strs.Length == 2)
                {
                    b = int.TryParse(strs[1], out fs);
                    if (b) winResolution = (Resolution)fs;
                }
                strs = reader.ReadLine().Split(new char[] { '=' });
                if (strs.Length == 2)
                {
                    b = int.TryParse(strs[1], out fs);
                    if (b) resolution = (Resolution)fs;
                }
                strs = reader.ReadLine().Split(new char[] { '=' });
                if (strs.Length == 2)
                {
                    b = int.TryParse(strs[1], out fs);
                    fullScreen = (b && fs == 1);
                }
                strs = reader.ReadLine().Split(new char[] { '=' });
                if (strs.Length == 2)
                {
                    b = int.TryParse(strs[1], out fs);
                    postprocessing = (b && fs == 1);
                }
                strs = reader.ReadLine().Split(new char[] { '=' });
                if (strs.Length == 2)
                {
                    b = int.TryParse(strs[1], out fs);
                    if (b)
                    {
                        volume = fs;
                    }
                }
                strs = reader.ReadLine().Split(new char[] { '=' });
                if (strs.Length == 2)
                {
                    b = int.TryParse(strs[1], out fs);
                    if (b)
                    {
                        soundVolume = fs;
                    }
                }
                reader.ReadLine();
                for (int i = 0; i < keys.Length; i++)
                {
                    string s = reader.ReadLine();
                    Keys key;
                    b = Enum.TryParse<Keys>(s, true, out key);
                    if (b)
                    {
                        keys[i] = key;
                    }
                }
                reader.Close();
            }            
        }

        public bool SaveConfig()
        {
            Mode settings = (Mode)Modes["settings"];
            bool crucial = false;
            if (languageName != languages[int.Parse(settings.Elements[11].Name)])
            {
                crucial = true;
                //languageName = languages[int.Parse(settings.Elements[11].Name)];
            }
            speedUp = ((SlideElement)settings.Elements[12]).Position + 1;
            if(resolutionToChange!=resolution)
            {
                crucial = true;
                //resolutionToChange = resolution;
            }
            if(winResolutionToChange!=winResolution)
            {
                crucial = true;
               // winResolutionToChange = winResolution;
            }
            if(fullscreenToChange!=fullScreen)
            {
                crucial = true;
                //fullscreenToChange = fullScreen;
            }
            postprocessing = ((CheckBoxElement)settings.Elements[15]).Check;
            volume = (int)(((SlideElement)settings.Elements[16]).Position * 100);
            soundVolume = (int)(((SlideElement)settings.Elements[17]).Position * 100);
            ((GameElement)((Mode)modes["game_container"]).Elements[0]).PostProcessing = postprocessing;
            try
            {
                StreamWriter write = new StreamWriter(Environment.CurrentDirectory + "\\config.ini", false, Encoding.UTF8);
                write.WriteLine("Vars:");
                write.WriteLine(" help=" + (help ? "1" : "0"));
                write.WriteLine(" misc=" + (misc ? "1" : "0"));
                write.WriteLine(" speedUp=" + speedUp.ToString());
                write.WriteLine(" healthBars=" + (healthBars ? "1" : "0"));
                write.WriteLine(" language=" + languageName);
                write.WriteLine(" winRes=" + winResolution);
                write.WriteLine(" fsRes=" + resolution);
                write.WriteLine(" fullscreen=" + (fullScreen ? "1" : "0"));
                write.WriteLine(" postprocessing=" + (postprocessing ? "1" : "0"));
                write.WriteLine(" musicVolume=" + volume.ToString());
                write.WriteLine(" soundVolume=" + soundVolume.ToString());

                write.WriteLine("Controlls:");
                for (int i = 0; i < keys.Length; i++)
                {
                    write.WriteLine(keys[i].ToString());
                }
                write.Close();
                /*if(graphics.IsFullScreen != fullScreen)
                {
                    ToggleFullScreen();
                }
                if (resolutionChanged)
                {
                    int resol = fullScreen ? (int)resolution : (int)winResolution;
                    graphics.PreferredBackBufferWidth =
                        resol <= 0 ? 640 :
                        resol == 1 || resol == 2 ? 800 :
                        resol == 3 ? 1024 :
                        resol == 4 || resol == 5 ? 1280 :
                        resol == 6 ? 1366 :
                        GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
                    graphics.PreferredBackBufferHeight =
                        resol == -1 ? 400 :
                        resol == 0 || resol == 1 ? 480 :
                        resol == 2 ? 600 :
                        resol == 3 || resol == 5 || resol == 6 ? 768 :
                        resol == 4 ? 720 :
                        GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
                    graphics.ApplyChanges();
                    ChangeScale();
                    resolutionChanged = false;
                }*/
            }
            catch
            {
                
            }
            return crucial;
        }
        #endregion

        public void ChangeScale ()
        {
            bool ar;
            if (ar = GraphicsDevice.Viewport.AspectRatio >= 1.6)
            {
                sc = GraphicsDevice.Viewport.Height / 1600f;
            }
            else
            {
                sc = GraphicsDevice.Viewport.Width / 2560f;
            }
            scale = Matrix.CreateScale(sc, sc, 0) * (ar ?
                Matrix.CreateTranslation((GraphicsDevice.Viewport.Width - sc * 2560) / 2, 0, 0) :
                Matrix.CreateTranslation(0, (GraphicsDevice.Viewport.Height - sc * 1600) / 2, 0));
            scaleReverse = Matrix.CreateScale(1 / sc, 1 / sc, 0);
            Point shift = new Point((int)(GraphicsDevice.Viewport.Width / sc - 2560) / 2, (int)(GraphicsDevice.Viewport.Height / sc - 1600) / 2);
            screenBounds = new Rectangle(-shift.X,-shift.Y,2560+shift.X*2,1600+shift.Y*2);
        }

        #region ResolutionOperations
        public void ChangeResolution()
        {
            int resol = (fullScreen ? (int)resolution : (int)winResolution)-1;
            graphics.PreferredBackBufferWidth =
                resol <= 0 ? 640 :
                resol == 1 || resol == 2 ? 800 :
                resol == 3 ? 1024 :
                resol == 4 || resol == 5 ? 1280 :
                resol == 6 ? 1366 :
                GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            graphics.PreferredBackBufferHeight =
                resol == -1 ? 400 :
                resol == 0 || resol == 1 ? 480 :
                resol == 2 ? 600 :
                resol == 3 || resol == 5 || resol == 6 ? 768 :
                resol == 4 ? 720 :
                GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
            graphics.ApplyChanges();
            ChangeScale();
        }

        public void ToggleFullScreen()
        {
            int resol = graphics.IsFullScreen ? (int)winResolution : (int)resolution;
            graphics.PreferredBackBufferWidth =
                resol <= 1 ? 640 :
                resol == 2 || resol == 3 ? 800 :
                resol == 4 ? 1024 :
                resol == 5 || resol == 6 ? 1280 :
                resol == 7 ? 1366 :
                GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            graphics.PreferredBackBufferHeight =
                resol == 0 ? 400 :
                resol == 1 || resol == 2 ? 480 :
                resol == 3 ? 600 :
                resol == 4 || resol == 6 || resol == 7 ? 768 :
                resol == 5 ? 720 :
                GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
            graphics.ToggleFullScreen();
            ChangeScale();
        }
        #endregion

        #region MainDrawMethods
        public void Blur(Texture2D input, float level, Rectangle rect, Color c)
        {
            blur.Parameters["level"].SetValue(level);
            RenderTarget2D targ = new RenderTarget2D(GraphicsDevice, input.Width, input.Height);
            GraphicsDevice.SetRenderTarget(targ);
            blur.Parameters["xOrY"].SetValue(true);
            spriteBatch.Begin(SpriteSortMode.Immediate, null, null, null, null, blur);
            spriteBatch.Draw(input, Vector2.Zero, new Color(255, 255, 255));
            spriteBatch.End();
            RenderTarget2D targ2 = new RenderTarget2D(GraphicsDevice, input.Width, input.Height);
            GraphicsDevice.SetRenderTarget(null);
            blur.Parameters["xOrY"].SetValue(false);
            spriteBatch.Begin(SpriteSortMode.Immediate, null, null, null, null, blur);
            spriteBatch.Draw(targ, rect, c);
            spriteBatch.End();
            targ.Dispose();
            targ2.Dispose();
        }

        public void BeginDrawingNoScale(SpriteSortMode sortMode, Effect effect)
        {
            spriteBatch.Begin(sortMode, null, null, null, null, effect);
        }

        public void BeginDrawing(SpriteSortMode sortMode, Effect effect)
        {
            spriteBatch.Begin(sortMode, null, null, null, null, effect, scale);
        }

        public void BeginDrawing(SpriteSortMode sortMode, Effect effect, Matrix matrix)
        {
            spriteBatch.Begin(sortMode, null, null, null, null, effect, scale*matrix);
        }

        public void BeginDrawing(SpriteSortMode sortMode, BlendState state, Effect effect)
        {
            spriteBatch.Begin(sortMode, state, null, null, null, effect, scale);
        }

        public void BeginDrawing(SpriteSortMode sortMode, BlendState state, Effect effect, Matrix matrix)
        {
            spriteBatch.Begin(sortMode, state, null, null, null, effect, scale * matrix);
        }

        public void EndDrawing()
        {
            spriteBatch.End();
        }

        public void DrawBorder (string textureName,float size, Rectangle place, Color color, float depth)
        {
            if (textureName != null)
            {
                Texture2D texture = (Texture2D)textures[textureName];
                int width = (int)(place.Width / 2 / size);
                int height = (int)(place.Height / 2 / size);
                Rectangle source = new Rectangle(0, texture.Height - height, width, height);
                spriteBatch.Draw(texture, new Rectangle(place.X, place.Y, place.Width / 2, place.Height / 2),
                    source, color, 0, Vector2.Zero, SpriteEffects.FlipVertically, 0);
                spriteBatch.Draw(texture, new Rectangle(place.X, place.Y + place.Height / 2, place.Width / 2, place.Height / 2),
                    source, color, 0, Vector2.Zero, SpriteEffects.None, 0);
                spriteBatch.Draw(texture, new Rectangle(place.X + place.Width, place.Y + place.Height / 2, place.Width / 2, place.Height / 2),
                    source, color, MathHelper.Pi, Vector2.Zero, SpriteEffects.None, 0);
                spriteBatch.Draw(texture, new Rectangle(place.X + place.Width / 2, place.Y + place.Height / 2, place.Width / 2, place.Height / 2),
                    source, color, 0, Vector2.Zero, SpriteEffects.FlipHorizontally, 0);
            }
        }

        public void DrawSprite(string textureName, Rectangle place, Color color,
            float angle, SpriteEffects effects, float depth)
        {
            if (textureName != null)
            {
                Texture2D texture = (Texture2D)textures[textureName];
                spriteBatch.Draw(texture, place, new Rectangle(0, 0, texture.Width, texture.Height),
                    color, angle, new Vector2(texture.Width / 2, texture.Height / 2), effects, depth);
            }
        }

        public void DrawSprite(string textureName, Rectangle place, Rectangle area, Color color, 
            float angle, Vector2 origin, SpriteEffects effects, float depth)
        {
            if(textureName!=null)
                spriteBatch.Draw((Texture2D)textures[textureName], place, area, color, angle, origin, effects, depth);
        }

        public void DrawSprite(Texture2D texture, Rectangle place, Color color,
            float angle, SpriteEffects effects, float depth)
        {
            spriteBatch.Draw(texture, place, new Rectangle(0, 0, texture.Width, texture.Height),
                color, angle, new Vector2(texture.Width / 2, texture.Height / 2), effects, depth);
        }

        public void DrawSprite(Texture2D texture, Rectangle place, Rectangle area, Color color,
            float angle, Vector2 origin, SpriteEffects effects, float depth)
        {
            spriteBatch.Draw(texture, place, area, color, angle, origin, effects, depth);
        }

        public void DrawSprite (Sprite sprite, int x, int y, float size, Color color, float angle, float depth, float alpha)
        {
            OuterSprite outerSprite;
            if((outerSprite = (OuterSprite)outerSprites[sprite.Name])!=null && outerSprite.Objects!=null)
            {
                Directions direction;
                if(angle>=0 && angle<MathHelper.PiOver2)
                {
                    direction = Directions.Right;
                }
                else if(angle>=MathHelper.PiOver2 && angle<MathHelper.Pi)
                {
                    direction = Directions.Up;
                }
                else if(angle<0 && angle>=-MathHelper.PiOver2)
                {
                    direction = Directions.Down;
                }
                else direction = Directions.Left;
                float spriteAngle;
                switch(direction)
                {
                    case Directions.Right:
                        spriteAngle = angle;
                        break;
                    case Directions.Up:
                        spriteAngle = MathHelper.Pi - angle;
                        break;
                    case Directions.Down:
                        spriteAngle = angle;
                        break;
                    default:
                        if(angle>0)
                        {
                            spriteAngle = MathHelper.PiOver2 - angle;
                        }
                        else
                        {
                            spriteAngle = MathHelper.Pi - angle;
                        }
                        break;
                }
                //spriteAngle = 0;
                bool mirror = (direction == Directions.Left || direction == Directions.Up);
                bool side = (direction == Directions.Right || direction == Directions.Up);
                for(int i = 0; i<outerSprite.Objects.Length;i++)
                {
                    AnimationObject part = outerSprite.Objects[i];
                    FrameInfo frame = part.Animations[(int)sprite.Animation].Frames[(int)sprite.Frame];
                    if (frame.Hiden)
                    {
                        Matrix matrix;
                        PositionParametres parametres = part.RotationImpact ?
                            outerSprite.GetPresolvedParametres((int)sprite.Animation, (int)sprite.Frame, i, outerSprite.Objects,
                            spriteAngle, out matrix)
                            : frame.PresolvedParametres;
                        //
                        Texture2D texture = (Texture2D)textures[part.TextureName];
                        spriteBatch.Draw(texture, parametres.Translation * new Vector2(mirror ? -size : size, size) + new Vector2(x, y),
                            new Rectangle(0, 0, texture.Width, texture.Height),
                            part.Colorisation ? new Color((byte)(color.R*alpha),(byte)(color.G*alpha),(byte)(color.B*alpha),(byte)(alpha*255))
                            : new Color(alpha,alpha,alpha,alpha), 
                            mirror ? -parametres.Rotation : parametres.Rotation,
                            new Vector2(texture.Width / 2, texture.Height / 2), parametres.Scale * size,
                            mirror ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                            depth - (side ? part.Depth : part.BackDepth) / 100);
                    }
                }
            }
            else
            {
                Texture2D texture;
                if ((texture = (Texture2D)textures[sprite.Name]) != null)
                {
                    int width = texture.Width;
                    int height = texture.Height;
                    spriteBatch.Draw(texture, new Vector2(x, y), new Rectangle(0, 0, width, height),
                     new Color((byte)(color.R * alpha), (byte)(color.G * alpha), (byte)(color.B * alpha), (byte)(alpha * 255))
                     , angle, new Vector2(width / 2, height*0.9f),
                    size, SpriteEffects.None, depth);
                }
            }
        }

        public void DrawString(Font strFont, string text, bool align, Point pos, int width, Color color)
        {
            SpriteFont font;
            switch (strFont)
            {
                case Font.System:
                    font = smallestHudFont;
                    break;
                case Font.Small:
                    font = smallHudFont;
                    break;
                case Font.Medium:
                    font = lesserHudFont;
                    break;
                default:
                    font = hudFont;
                    break;
            }
            string[] strings = text.Split(new char[] { ' ' });
            List<string> newStrings = new List<string>();
            int height = (int)(font.MeasureString(text).Y);
            string temp = "";
            foreach (string str in strings)
            {
                if ((font.MeasureString(temp + str)).X > width)//(temp.Length+str.Length+1>(rect.Width/(float)(size)))
                {
                    newStrings.Add(temp);
                    temp = str;
                }
                else
                {
                    temp += " " + str;
                }
            }
            if (temp != "") newStrings.Add(temp);
            for (int i = 0; i < newStrings.Count; i++)
            {
                if (align)
                {
                    spriteBatch.DrawString(font, newStrings[i], new Vector2(pos.X, pos.Y + (int)(i * height)), color, 0, Vector2.Zero,
                        1, SpriteEffects.None, 1);
                }
                else
                {
                    spriteBatch.DrawString(font, newStrings[i],
                        new Vector2(pos.X + (width - font.MeasureString(newStrings[i]).X) / 2
                        , pos.Y + (int)(i * height)), color, 0, Vector2.Zero,
                        1, SpriteEffects.None, 1);
                }
            }
        }

        public void PlaySound (string soundName, float volume, float angle)
        {

        }
        #endregion

        public string GetTempModeName ()
        {
            return tempMode.Name;
        }

        public Mode GetTempMode()
        {
            return tempMode;
        }
    }
}
