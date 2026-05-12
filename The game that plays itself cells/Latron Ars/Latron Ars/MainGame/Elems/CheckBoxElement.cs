using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI
{
    class CheckBoxElement: ButtonElement
    {
        bool check;
        string checkerIcon;

        public bool Check { get { return check; } set { check = value; } }
        public string CheckerIcon { get { return checkerIcon; } }

        public CheckBoxElement (string name, int x, int y, int width, int height, string text, Font font, bool align, string checkerIcon,
            Color textColor, Color selectedColor, Color pressedColor, PressButtonAction action, bool ignoreAnimation, bool ignoreBackAnimation):
            base (name,x,y,width,height,text,font,align,textColor,selectedColor,pressedColor,action,ignoreAnimation,ignoreBackAnimation)
        {
            this.check = false;
            this.checkerIcon = checkerIcon;
        }

        public override void PassiveUpdate(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            base.PassiveUpdate(game, mode, state, prevState, milliseconds);
        }

        public override void Update(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            base.Update(game, mode, state, prevState, milliseconds);
        }

        public override void Draw(Game1 game, Matrix animation, Microsoft.Xna.Framework.Color fonColor)
        {

            Color color;
            if (Pressed)
            {
                color = PressedColor;
            }
            else if (Selected)
            {
                color = SelectedColor;
            }
            else
            {
                color = TextColor;
            }
            color.R = (byte)(color.R * (float)fonColor.R / 255);
            color.G = (byte)(color.G * (float)fonColor.G / 255);
            color.B = (byte)(color.B * (float)fonColor.B / 255);
            color.A = (byte)(color.A * (float)fonColor.A / 255);
            int side = Height;
            game.DrawSprite(checkerIcon, new Rectangle(X+side/2, Y+side/2, side, side), color, 0, 
                Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0);
            if(check)
            {
                game.DrawSprite(checkerIcon + "_checked", new Rectangle(X+side/2, Y+side/2, side, side), fonColor, 0,
                    Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0);
            }
            if(Text!=null) game.DrawString(Font, Text, TextAlign, new Point(X+side+10, Y), Width, color);
        }

        public override void DrawPreActionsUpdate(Game1 game, Microsoft.Xna.Framework.Color fonColor)
        {
        
        }

        public override string ToString()
        {
            return "CheckBox";
        }
    }
}
