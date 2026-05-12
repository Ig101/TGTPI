using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TGTPI.Engine;

namespace TGTPI
{
    struct MatrixColorCombo
    {
        Color color;
        Matrix matrix;

        public Color Color { get { return color; } }
        public Matrix Matrix { get { return matrix; } }

        public MatrixColorCombo (Matrix matrix, Color color)
        {
            this.matrix = matrix;
            this.color = color;
        }
    }

    class Mode
    {
        public delegate MatrixColorCombo GetAnimationTransformation(float animationProgress, Color fonColor);
        public delegate void ActionOnOpening(Game1 game, Mode mode);

        ActionOnOpening action;
        GetAnimationTransformation animationMatrix;
        Mode parent;
        HudElement[] elements;
        int tempElement;
        string name;

        float animationProgress;
        float animationSpeed;
        bool animationDirection;

        bool cursorEnabled;
        float mouseUse;

        bool keyboardUse;
        float stepInterval;

        public ActionOnOpening Action { get { return action; } }
        public bool KeyboardUse { get { return keyboardUse; } }
        public float StepInterval { get { return stepInterval; } }
        public float MouseUse { get { return mouseUse; } }
        public int TempElement { get { return tempElement; } set { tempElement = value; } }
        public string Name { get { return name; } }
        public bool CursorEnabled { get { return cursorEnabled; } set{cursorEnabled=value;}}
        public Mode Parent { get { return parent; } }
        public HudElement[] Elements { get { return elements; } }
        public float AnimationProgress { get { return animationProgress; } }
        public float AniationSpeed { get { return animationSpeed; } }
        public bool AnimationDirection { get { return animationDirection; } set { 
            animationDirection = value; 
            if(animationDirection)
            {
                animationProgress = 0.0001f;
            }
            else
            {
                animationProgress = 0.9999f;
            }
        } }

        public Mode (Mode parent, HudElement[] elements, float animationSpeed, string name, GetAnimationTransformation matrix,
            ActionOnOpening action, bool keyboardUse)
        {
            this.action = action;
            this.keyboardUse = keyboardUse;
            this.animationMatrix = matrix;
            this.parent = parent;
            this.elements = elements;
            this.name = name;
            this.AnimationDirection = true;
            this.cursorEnabled = true;
            this.animationSpeed = animationSpeed;
            while(elements[tempElement].Ignored && tempElement<elements.Length-1)
            {
                tempElement++;
            }
        }

        public void ZeroStepInterval ()
        {
            this.stepInterval = 0;
        }

        public void SetStepInterval()
        {
            this.stepInterval = 0.2f;
        }

        public void StepBetweenElements (bool direction, bool through)
        {
            int element = tempElement;
            do
            {
                element+= direction?1:-1;
                if (element >= elements.Length) element = 0;
                if (element < 0) element = elements.Length - 1;
            }
            while (element != tempElement && elements[element].Ignored);
            tempElement = element;
            if(!through) this.stepInterval = 0.2f;
        }

        public void ModeUpdate(float milliseconds)
        {
            milliseconds /= 1000;
            this.animationProgress += animationSpeed * milliseconds * (animationDirection ? 1 : -1);
            if (this.animationProgress > 1f) this.animationProgress = 1f;
            if (this.animationProgress < 0f) this.animationProgress = 0f;
            mouseUse -= milliseconds;
            if (mouseUse < 0) mouseUse = 0;
            stepInterval -= milliseconds;
            if (stepInterval < 0) stepInterval = 0;
        }

        public void Update(Game1 game, ControlsState tempState, ControlsState prevState, float milliseconds)
        {           
            bool updated = false;
            if (tempState.MousePosition != prevState.MousePosition ||
                tempState.LeftButtonState != prevState.LeftButtonState ||
                tempState.MiddleButtonState != prevState.MiddleButtonState ||
                tempState.RightButtonState != prevState.RightButtonState ||
                tempState.WheelState != prevState.WheelState) mouseUse = 0.2f;
            if (mouseUse > 0 && !tempState.LeftButtonState && !tempState.KeysState[0])
            {
                for (int i = elements.Length - 1; i >= 0; i--)
                {
                    elements[i].PassiveUpdate(game, this, tempState, prevState, milliseconds);
                    if (!updated && !elements[i].Ignored && elements[i].Visible && tempState.MousePosition.X >= elements[i].X-20 &&
                        tempState.MousePosition.Y >= elements[i].Y-20 &&
                        tempState.MousePosition.X <= elements[i].X + elements[i].Width+20 &&
                        tempState.MousePosition.Y <= elements[i].Y + elements[i].Height+20)
                    {
                        elements[i].Update(game, this, tempState, prevState, milliseconds);
                        tempElement = i;
                        updated = true;
                    }
                }
                if (!updated) 
                {
                    if (!keyboardUse)
                    {
                        tempElement = 0;
                        while (elements[tempElement].Ignored && tempElement < elements.Length - 1)
                        {
                            tempElement++;
                        }
                    }
                    if (keyboardUse) 
                        elements[tempElement].Update(game, this, tempState, prevState, milliseconds);
                }
            }
            else
            {
                for (int i = elements.Length - 1; i >= 0; i--)
                {
                    elements[i].PassiveUpdate(game, this, tempState, prevState,milliseconds);
                }
                //
                if (keyboardUse || //(tempState.LeftButtonState) ||
                    tempState.MousePosition.X >= elements[tempElement].X - 20 &&
                    tempState.MousePosition.Y >= elements[tempElement].Y - 20 &&
                    tempState.MousePosition.X <= elements[tempElement].X + elements[tempElement].Width + 20 &&
                    tempState.MousePosition.Y <= elements[tempElement].Y + elements[tempElement].Height + 20)
                {
                    elements[tempElement].Update(game, this, tempState, prevState, milliseconds);
                }
            }
        }

        public void Draw(Game1 game, bool mainMode, Color fonColor, bool noAnimation)
        {
            float animationProgress = mainMode? this.animationProgress : noAnimation?1:game.GetTempMode().animationProgress;
            MatrixColorCombo matrixColor = animationMatrix(animationProgress, fonColor);
            if(!mainMode && animationProgress<0.6f)
            {
                string s = "";
            }
            bool changeMatrix;
            if(matrixColor.Matrix == new Matrix())
            {
                game.BeginDrawing(SpriteSortMode.Immediate,null);
                changeMatrix = false;
            }
            else
            {
                game.BeginDrawing(SpriteSortMode.Immediate, null, matrixColor.Matrix);
                changeMatrix = true;
            }
            for(int i = 0; i<elements.Length;i++)
            {
                if (elements[i].Visible)
                {
                    bool animationShow = ((elements[i].IgnoreAnimation && animationDirection) && noAnimation ||
                        (elements[i].IgnoreBackAnimation && !animationDirection));
                    if (animationShow && changeMatrix)
                    {
                        game.EndDrawing();
                        game.BeginDrawing(SpriteSortMode.Immediate, null);
                    }
                    elements[i].Draw(game, matrixColor.Matrix, !animationShow?matrixColor.Color:Color.White);
                    if (animationShow && changeMatrix)
                    {
                        game.EndDrawing();
                        game.BeginDrawing(SpriteSortMode.Immediate, null, matrixColor.Matrix);
                    }
                }
            }
            game.EndDrawing();
        }

        public void DrawPreActionsUpdate (Game1 game, Color fonColor)
        {
            for (int i = 0; i < elements.Length; i++)
            {
                elements[i].DrawPreActionsUpdate(game, fonColor);
            }
        }

        //
        public static MatrixColorCombo Nothing (float animationProgress, Color color)
        {
            return new MatrixColorCombo(new Matrix(), color);
        }

        public static MatrixColorCombo BlackGlow(float animationProgress, Color color)
        {
            return new MatrixColorCombo(new Matrix(), new Color((byte)(color.R*animationProgress),
                (byte)(color.G*animationProgress),(byte)(color.B*animationProgress)));
        }

        public static MatrixColorCombo SizeGlow(float animationProgress, Color color)
        {
            return new MatrixColorCombo(Matrix.CreateScale(animationProgress), color);
            /*return new MatrixColorCombo(new Matrix(), Color.Multiply(color, animationProgress));*/
        }
        //
        public static void UpdateMain (Game1 game, Mode mode)
        {
            Mode loading = (Mode)game.Modes["loadingScreen"];
            ((SpriteElement)loading.Elements[0]).SpriteName = null;
            loading.Elements[2].Visible = false;
        }

        public static void UpdateCustomSettingsMenu (Game1 game, Mode mode)
        {
            ObserverElement observer = (ObserverElement)mode.Elements[mode.Elements.Length - 2];
            MissionInfoElement info = (MissionInfoElement)mode.Elements[mode.Elements.Length - 3];
            observer.Difficulty = MissionDifficulty.normal;
            observer.Size = MissionSize.fast;
            //
            info.PlayerRace = game.MainProfile.Race.Race;
            info.FirstPlayerReserves[0] = new ReserveUnit((ReserveUnit)game.Natives["res_" + game.MainProfile.Race.MainUnits[0]]);
            info.FirstPlayerReserves[1] = new ReserveUnit((ReserveUnit)game.Natives["res_" + game.MainProfile.Race.MainUnits[1]]);
            info.FirstPlayerReserves[2] = new ReserveUnit((ReserveUnit)game.Natives["res_" + game.MainProfile.Race.MainUnits[2]]);
            info.FirstPlayerReserves[3] = null;
            info.FirstPlayerReserves[4] = null;
            //
            for(int i =7; i<9;i++)
            {
                ((ButtonElement)mode.Elements[i]).Action(game, mode, (ButtonElement)mode.Elements[i]);
            }
            observer.GenerateNewSet(game, observer.Difficulty, observer.Size,
                game.MainProfile.Crusades[game.MainProfile.TempCrusade].Progress);
        }

        public static void UpdateCustomPlayMenu (Game1 game, Mode mode)
        {
            ObserverElement observer = (ObserverElement)mode.Elements[mode.Elements.Length - 3];
            int maxMissions = 0;
            int missions = 0;
            for (int i = 0; i < observer.TempSet.Missions.Length;i++ )
            {
                for(int j = 0; j<observer.TempSet.Missions[i].Length;j++)
                {
                    maxMissions++;
                    if (observer.TempSet.Missions[i][j].Mission.Completed) missions++;
                }
            }
            switch (observer.CampState)
            {
                case CampaighnStatus.Defeat:
                    mode.DrawPreActionsUpdate(game, Color.White);
                    Mode defeatMode = (Mode)game.Modes["custom_play_defeat_menu"];
                    ((LabelElement)defeatMode.Elements[5]).Text = missions + "/" + maxMissions;
                    game.GoToMode("custom_play_defeat_menu");
                    break;
                case CampaighnStatus.Victory:
                    mode.DrawPreActionsUpdate(game, Color.White);
                    Mode victoryMode = (Mode)game.Modes["custom_play_victory_menu"];
                    ((LabelElement)victoryMode.Elements[5]).Text = missions + "/" + maxMissions;
                    game.GoToMode("custom_play_victory_menu");
                    break;
            }
        }

      /*  public static void UpdateCampaighnMenu(Game1 game, Mode mode)
        {
            for(int i = 5; i<12;i++)
            {
                mode.Elements[i].Visible = game.MainProfile.MissionsSets[i - 5].Unlocked;
            }
        }*/

        public static void UpdateCampaighnPlayMenu(Game1 game, Mode mode)
        {
            for(int i = 7;i<12;i++)
            {
                SpriteButtonElement element = (SpriteButtonElement)mode.Elements[i];
                element.Visible = true;
                if (game.MainProfile.TempCrusade == i - 7 && game.MainProfile.Crusades.Count>0)
                {
                    element.SpriteName = "crusade_remove_icon_" + game.MainProfile.Crusades[game.MainProfile.TempCrusade].Difficulty.ToString();
                    element.Name = "remove_" + (i - 7).ToString();
                }
                else if (i - 7 < game.MainProfile.Crusades.Count)
                {
                    element.SpriteName = "crusade_goto_icon_" + game.MainProfile.Crusades[game.MainProfile.TempCrusade].Difficulty.ToString();
                    element.Name = "goto_" + (i - 7).ToString();
                }
                else if (i - 7 <= game.MainProfile.Crusades.Count)
                {
                    element.SpriteName = "crusade_add_icon";
                    element.Name = "add_" + (i - 7).ToString();
                }
                else
                {
                    element.Visible = false;
                }
            }
        }

        public static void UpdateTutorialPlayMenu(Game1 game, Mode mode)
        {
            UpdateCampaighnPlayMenu(game, mode);
            //tutorial change
            ObserverElement observer = (ObserverElement)mode.Elements[6];
            Mode missionMode = (Mode)game.Modes["game_play_mission_menu"];
            mode.Elements[mode.Elements.Length - 2].Visible = false;
            if(observer.TempSet.Missions[0][0].Mission.Completed == false)
            {
                mode.Elements[4].Visible = false;
                mode.Elements[5].Visible = false;
                mode.Elements[mode.Elements.Length - 3].Visible = true;
                mode.Elements[mode.Elements.Length - 4].Visible = true;
                mode.Elements[mode.Elements.Length - 5].Visible = true;
                ((LabelElement)mode.Elements[mode.Elements.Length - 3]).Text = "mission_choice_hint";
                for (int i = 7; i < 12; i++)
                {
                     mode.Elements[i].Visible = false;
                }
            }
            else if(observer.TempSet.Missions[1][0].Mission.Completed == false)
            {
                missionMode.Elements[6].Visible = false;
                missionMode.Elements[7].Visible = false;
                mode.Elements[4].Visible = false;
                mode.Elements[5].Visible = false;
                mode.Elements[mode.Elements.Length - 3].Visible = true;
                mode.Elements[mode.Elements.Length - 4].Visible = true;
                mode.Elements[mode.Elements.Length - 5].Visible = true;
                ((LabelElement)mode.Elements[mode.Elements.Length - 3]).Text = "profile_choice_hint";
            }
            else if(observer.TempSet.Missions[2][0].Mission.Completed == false)
            {
                missionMode.Elements[6].Visible = true;
                missionMode.Elements[7].Visible = true;
                mode.Elements[4].Visible = true;
                mode.Elements[5].Visible = true;
                mode.Elements[mode.Elements.Length - 3].Visible = false;
                mode.Elements[mode.Elements.Length - 4].Visible = false;
                mode.Elements[mode.Elements.Length - 5].Visible = false;
            }
            else
            {
                missionMode.Elements[6].Visible = true;
                missionMode.Elements[7].Visible = true;
                mode.Elements[4].Visible = true;
                mode.Elements[5].Visible = true;
                mode.Elements[mode.Elements.Length - 3].Visible = false;
                mode.Elements[mode.Elements.Length - 4].Visible = false;
                mode.Elements[mode.Elements.Length - 5].Visible = false;
            }
        }
    }
}
