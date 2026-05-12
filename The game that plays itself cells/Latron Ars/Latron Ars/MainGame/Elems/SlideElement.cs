using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TGTPI.Engine;

namespace TGTPI
{
    class SlideElement: HudElement
    {
        public delegate void ChangeSlideAction(Game1 game, Mode mode, SlideElement element);

        string spriteName;
        Color color;
        Color selectedColor;
        Color pressedColor;

        bool selected;
        bool pressed;
        ChangeSlideAction action;
        float position;

        public float Position { get { return position; } set { position = value; } }
        public ChangeSlideAction Action { get { return action; } }
        public bool Selected { get { return selected; } set { selected = value; } }
        public bool Pressed { get { return pressed; } set { pressed = value; } }
        public string SpriteName { get { return spriteName; } set { spriteName = value; } }
        public Color TextColor { get { return color; } }
        public Color SelectedColor { get { return selectedColor; } }
        public Color PressedColor { get { return pressedColor; } }

        public SlideElement (string name, int x, int y, int width, int height, string spriteName,
            Color color, Color selectedColor, Color pressedColor, ChangeSlideAction action, bool ignoreAnimation, bool ignoreBackAnimation):
            base (name,x,y,width,height,false, ignoreAnimation, ignoreBackAnimation)
        {
            selected = false;
            pressed = false;
            this.action = action;
            this.spriteName = spriteName;
            this.color = color;
            this.selectedColor = selectedColor;
            this.pressedColor = pressedColor;
            position = 0;
        }

        public override void PassiveUpdate(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            selected = false;
            if (!state.LeftButtonState)
            {
                pressed = false;
            }
            else if (pressed==true)
            {
                Point correctedMousePos = base.TransformPointToElementCoords(state.MousePosition);
                position = (float)(correctedMousePos.X - Width / 20) / (Width * 18 / 20);
                if (position > 1) position = 1;
                if (position < 0) position = 0;
                if(Action!=null) Action(game, mode, this);
            }
        }

        public override void Update(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            selected = true;
            if (base.CheckMousePositionInElement(state.MousePosition) && state.LeftButtonState)
            {
                pressed = true;
            }
            ArrowsMechanicsIgnore(mode, state);
         /*   Point correctedMousePos = base.TransformPointToElementCoords(state.MousePosition);
            if(base.CheckMousePositionInElement(state.MousePosition) &&
                state.LeftButtonState && !prevState.LeftButtonState ||
                state.KeysState[0] && !prevState.KeysState[0] && mode.KeyboardUse)
            {
                way = state.LeftButtonState && !prevState.LeftButtonState;
                pressed = true;
            }
            if(!state.LeftButtonState && prevState.LeftButtonState && way ||
                !state.KeysState[0] && prevState.KeysState[0] && !way)
            {
                if (pressed && (base.CheckMousePositionInElement(state.MousePosition) || !way))
                {
                    action(game, mode,this);
                }
                pressed = false;
            }
            ArrowsMechanics(mode, state);*/
        }

        public override void Draw(Game1 game, Matrix animation, Microsoft.Xna.Framework.Color fonColor)
        {
            Color color;
            if(pressed)
            {
                color = pressedColor;
            }
            else if (selected)
            {
                color = selectedColor;
            }
            else
            {
                color = this.color;
            }
            color.R = (byte)(color.R*(float)fonColor.R / 255);
            color.G = (byte)(color.G * (float)fonColor.G / 255);
            color.B = (byte)(color.B * (float)fonColor.B / 255);
            color.A = (byte)(color.A * (float)fonColor.A / 255);
            game.DrawSprite(spriteName, new Rectangle(X, Y, Width/2, Height), new Rectangle(0,0,Width/Height*64,128), 
                fonColor, 0,
                 Vector2.Zero, Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0);
            game.DrawSprite(spriteName, new Rectangle(X + Width / 2, Y, Width/2, Height),new Rectangle(0,0,Width/Height*64,128), 
                fonColor, 0,
                Vector2.Zero, Microsoft.Xna.Framework.Graphics.SpriteEffects.FlipHorizontally, 0);
            game.DrawSprite(spriteName+"_slide", new Rectangle((int)(X + (position*18+1)*Width/20), Y + Height / 2, Height, Height), color, 0,
                Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0);
        }

        public override void DrawPreActionsUpdate(Game1 game, Microsoft.Xna.Framework.Color fonColor)
        {
            
        }

        public override string ToString()
        {
            return "Slide";
        }
    }
}
