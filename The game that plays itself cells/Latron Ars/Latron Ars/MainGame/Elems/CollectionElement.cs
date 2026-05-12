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
    class CollectionElement<T>:HudElement
    {
        public delegate string GetName(T obj);
        public delegate void PressOnElement(Game1 game, Mode mode, CollectionElement<T> element, int x);

        GetName getNameMethod;
        PressOnElement pressAction;
        List<T> elements = new List<T>();
        LabelElement connectedLabel;
        int[] lockedElements;
        int tempElement;
        int selectedElement;
        int pressedElement;
        bool way;

        int iconsSide;
        string prefixForIcons;
        Color color;
        Color selectedColor;
        Color pressedColor;
        Color lockedColor;
        Color tempColor;

        public int IconsSide { get { return iconsSide; } }
        public string PrefixForIcons { get { return prefixForIcons; } }
        public Color Color { get { return color; } }
        public Color SelectedColor { get { return selectedColor; } }
        public Color PressedColor { get { return pressedColor; } }
        public Color LockedColor { get { return lockedColor; } }
        public Color TempColor { get { return tempColor; } }
        public GetName GetNameMethod { get { return getNameMethod; } }
        public PressOnElement PressAction { get { return pressAction; } }
        public List<T> Elements { get { return elements; } }
        public LabelElement ConnectedLabel { get { return connectedLabel; } }
        public int[] LockedElements { get { return lockedElements; } }
        public int TempElement { get { return tempElement; } set { tempElement = value; } }
        public int SelectedElement { get { return selectedElement; } set { selectedElement = value; } }
        public int PressedElement { get { return pressedElement; } set { pressedElement = value; } }
        public bool Way { get { return way; } set { way = value; } }

        public CollectionElement(string name, int x, int y, int width, int height, bool ignored, 
            string prefixForIcons, Color color, Color selectedColor, Color pressedColor, Color lockedColor, Color tempColor,
            GetName getNameMethod, PressOnElement pressedAction, LabelElement connectedLabel, int numOfLockedElements, int iconsSide,
            bool ignoreBackAnimation, bool ignoreAnimation)
            :base(name,x,y,width,height,ignored,ignoreBackAnimation,ignoreAnimation)
        {
            this.iconsSide = iconsSide;
            this.prefixForIcons = prefixForIcons;
            this.color = color;
            this.selectedColor = selectedColor;
            this.pressedColor = pressedColor;
            this.lockedColor = lockedColor;
            this.tempColor = tempColor;
            this.getNameMethod = getNameMethod;
            this.pressAction = pressedAction;
            this.connectedLabel = connectedLabel;
            this.lockedElements = new int[numOfLockedElements];
            this.selectedElement = -1;
            this.tempElement = -1;
            this.pressedElement = -1;
        }

        public override void PassiveUpdate(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
           /* selectedElement = -1;
            if (!state.LeftButtonState && !state.KeysState[0]) pressedElement = -1;*/
            if(mode.MouseUse>0 && !base.CheckMousePositionInElement(state.MousePosition) && pressedElement==-1)
            {
                selectedElement = -1;
            }
            if(connectedLabel!=null)
            {
                if (selectedElement >= 0)
                {
                    connectedLabel.Text = getNameMethod(elements[selectedElement]);
                    if (connectedLabel.Text == "nothing") connectedLabel.Text = "";
                }
                else
                {
                    connectedLabel.Text = "";
                }
            }
        }

        public override void Update(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            //if (mode.MouseUse <= 0 && selectedElement < 0) selectedElement = 0;
            int elementsPerLine = Width / iconsSide;
            int wholeNumber = elementsPerLine * (Height / iconsSide);
            Point correctedMousePos = base.TransformPointToElementCoords(state.MousePosition);
            if(pressedElement>=0)
            {
                if((way && !state.LeftButtonState && prevState.LeftButtonState) ||
                    (!way && !state.KeysState[0] && prevState.KeysState[0]))
                {
                    int xShift = pressedElement % elementsPerLine;
                    int yShift = pressedElement / elementsPerLine;
                    if (way && correctedMousePos.X >= xShift * iconsSide && correctedMousePos.X <= (xShift + 1) * iconsSide &&
                            correctedMousePos.Y >= yShift * iconsSide && correctedMousePos.Y <= (yShift + 1) * iconsSide)
                    {
                        pressAction(game, mode, this, pressedElement);
                    }
                    pressedElement = -1;
                    //selectedElement = -1;
                }
            }
            else
            {
                if (mode.MouseUse > 0)
                {
                    selectedElement = -1;
                    for (int i = 0; i < Math.Min(elements.Count, wholeNumber); i++)
                    {
                        int xShift = i % elementsPerLine;
                        int yShift = i / elementsPerLine;
                        if (correctedMousePos.X >= xShift * iconsSide && correctedMousePos.X <= (xShift + 1) * iconsSide &&
                            correctedMousePos.Y >= yShift * iconsSide && correctedMousePos.Y <= (yShift + 1) * iconsSide)
                        {
                            selectedElement = i;
                        }
                    }
                }
                if ((way = state.LeftButtonState && !prevState.LeftButtonState) ||
                    (mode.KeyboardUse && state.KeysState[0] && !prevState.KeysState[0]))
                {
                    pressedElement = selectedElement;
                }
            }
            if(mode.MouseUse<=0 && mode.KeyboardUse)
            {
                if (!state.KeysState[5] && !state.KeysState[4] && !state.KeysState[3] && !state.KeysState[2])
                {
                    mode.ZeroStepInterval();
                }
                else if (state.KeysState[5] && mode.StepInterval <= 0)
                {
                    selectedElement += selectedElement>=0?elementsPerLine:0;
                    mode.SetStepInterval();
                    if (selectedElement >= wholeNumber || selectedElement >= elements.Count || selectedElement<0)
                    {
                        selectedElement = -1;
                        mode.StepBetweenElements(true, false);
                    }
                }
                else if (state.KeysState[4] && mode.StepInterval <= 0)
                {
                    selectedElement -= elementsPerLine;
                    mode.SetStepInterval();
                    if (selectedElement < 0)
                    {
                        selectedElement = -1;
                        mode.StepBetweenElements(false, false);
                    }
                }
                else if (state.KeysState[2] && mode.StepInterval <= 0)
                {
                    mode.SetStepInterval();
                    int line = selectedElement / elementsPerLine;
                    if (selectedElement == 0) selectedElement = Math.Min(elements.Count,elementsPerLine) - 1;
                    else
                    {
                        selectedElement--;
                        int secondLine = selectedElement / elementsPerLine;
                        if (secondLine < line) selectedElement += elementsPerLine;
                    }
                }
                else if (state.KeysState[3] && mode.StepInterval <= 0)
                {
                    int line = selectedElement / elementsPerLine;
                    mode.SetStepInterval();
                    selectedElement++;
                    int secondLine = selectedElement / elementsPerLine;
                    if (selectedElement >= elements.Count) selectedElement = line * elementsPerLine;
                    else if (secondLine > line) selectedElement -= elementsPerLine;
                }
            }
        }

        public override void Draw(Game1 game, Matrix animation, Microsoft.Xna.Framework.Color fonColor)
        {
            int elementsPerLine = Width / iconsSide;
            int wholeNumber = elementsPerLine * (Height / iconsSide);
            for(int i = 0; i<Math.Min(elements.Count,wholeNumber);i++)
            {
                int xShift = i % elementsPerLine;
                int yShift = i / elementsPerLine;
                Color c = new Color(fonColor.R*color.R/255,fonColor.G*color.G/255,fonColor.B*color.B/255,fonColor.A*color.A/255);
                if(pressedElement == i)
                {
                    c = new Color(fonColor.R * pressedColor.R/255, fonColor.G * pressedColor.G/255, 
                        fonColor.B * pressedColor.B/255, fonColor.A * pressedColor.A/255);
                }
                else if(selectedElement == i)
                {
                    c = new Color(fonColor.R * selectedColor.R/255, fonColor.G * selectedColor.G/255, 
                        fonColor.B * selectedColor.B/255, fonColor.A * selectedColor.A/255);
                }
                if (tempElement == i)
                {
                    c.R = (byte)(c.R * tempColor.R/255);
                    c.G = (byte)(c.G * tempColor.G / 255);
                    c.B = (byte)(c.B * tempColor.B / 255);
                }
                else
                {
                    for (int j = 0; j < lockedElements.Length; j++)
                    {
                        if (i == lockedElements[j])
                        {
                            c.R = (byte)(c.R * lockedColor.R / 255);
                            c.G = (byte)(c.G * lockedColor.G / 255);
                            c.B = (byte)(c.B * lockedColor.B / 255);
                        }
                    }
                }
                game.DrawSprite(prefixForIcons + getNameMethod(elements[i]), new Rectangle(X+xShift*iconsSide+5, Y+yShift*iconsSide+5, iconsSide-10, iconsSide-10), 
                    new Rectangle(0,0,128,128), c, 0, Vector2.Zero, SpriteEffects.None, 0);
                /*game.DrawSprite("icon_menu_border", new Rectangle(X + xShift * iconsSide, Y + yShift * iconsSide, iconsSide, iconsSide),
                    new Rectangle(0, 0, 128, 128), color, 0, Vector2.Zero, SpriteEffects.None, 0);*/
            }

        }

        public override void DrawPreActionsUpdate(Game1 game, Microsoft.Xna.Framework.Color fonColor)
        {

        }

        public override void SetElement(int variable)
        {
            if (variable < 0) variable = 0;
            int elementsPerLine = Width / iconsSide;
            int wholeNumber = Math.Min(elements.Count,elementsPerLine * (Height / iconsSide));
            if (variable >= wholeNumber) variable = wholeNumber - 1;
            selectedElement = variable;
        }

        public override string ToString()
        {
            return "Collection";
        }


        public static string GetReserveName (ReserveUnit reserve)
        {
            return reserve == null ? "nothing" : reserve.Name;
        }

        public static void PressOnReserveToChoose (Game1 game, Mode mode, CollectionElement<ReserveUnit> collection, int element)
        {
            MissionInfoElement mission = (MissionInfoElement)((Mode)game.Modes["game_container"]).Elements[1];
            string additionNumber = ((LabelElement)mode.Elements[mode.Elements.Length - 1]).Text;
            if (collection.Elements[collection.PressedElement] == null)
            {
                Mode gameMode = (Mode)game.Modes["game_play"];
                Mode missionMode = (Mode)game.Modes["game_play_mission_menu"];
                SpriteButtonElement button = null;
                SpriteButtonElement button2 = null;
                for (int i = 0; i < gameMode.Elements.Length; i++)
                {
                    if (gameMode.Elements[i].Name == "addition" + additionNumber) button = (SpriteButtonElement)gameMode.Elements[i];
                }
                for (int i = 0; i < missionMode.Elements.Length; i++)
                {
                    if (missionMode.Elements[i].Name == "addition" + additionNumber) button2 = (SpriteButtonElement)missionMode.Elements[i];
                }
                button.SpriteName = collection.PrefixForIcons + "nothing";
                button2.SpriteName = collection.PrefixForIcons + "nothing";
                mission.FirstPlayerReserves[2 + int.Parse(additionNumber)] = null;
                if (mission.TempMission.Name == "reserves_tutorial" && mode.Parent.Name == "mission_menu")
                {
                    mode.Parent.Elements[4].Visible = (mission.FirstPlayerReserves[3] != null &&
                        (mission.FirstPlayerReserves[3].Name == "hero" || mission.FirstPlayerReserves[3].Name == "cleric")) &&
                        (mission.FirstPlayerReserves[4] != null &&
                        (mission.FirstPlayerReserves[4].Name == "hero" || mission.FirstPlayerReserves[4].Name == "cleric"));
                }
                game.GoToMode(mode.Parent);
            }
            else
            {
                //ChangeModes
                Mode nextMode = (Mode)game.Modes[mode.Name + "_info"];
                ((LabelElement)nextMode.Elements[2]).Text = collection.getNameMethod(collection.Elements[collection.PressedElement])+"_description";
                ((LabelElement)nextMode.Elements[nextMode.Elements.Length - 1]).Text = additionNumber;
                bool allowed = true;
                for (int i = 0; i < collection.LockedElements.Length;i++ )
                {
                    allowed = allowed && (collection.LockedElements[i] != collection.PressedElement);
                }
                nextMode.Elements[3].Visible = allowed;
                nextMode.Elements[4].Visible = !allowed;
                if(!allowed)
                {
                    nextMode.StepBetweenElements(true, true);
                }
                //GoToMode
                game.GoToMode(nextMode);
            }
        }
    }
}
