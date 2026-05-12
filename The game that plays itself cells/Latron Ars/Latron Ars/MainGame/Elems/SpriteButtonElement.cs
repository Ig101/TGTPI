using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI
{
    class SpriteButtonElement:ButtonElement
    {
        string spriteName;
        Color spriteColor;
        Color spriteSelectedColor;
        Color spritePressedColor;
        Rectangle source;

        public Rectangle Source { get { return source; } }
        public Color SpriteSelectedColor { get { return spriteSelectedColor; } }
        public Color SpritePressedColor { get { return spritePressedColor; } }
        public string SpriteName { get { return spriteName; } set { spriteName = value; } }
        public Color SpriteColor { get { return spriteColor; } }
        
        public SpriteButtonElement(string name, int x, int y, int width, int height, string text, Font font,
            bool align, Color textColor, Color selectedColor, Color pressedColor, 
            Color spriteColor, string spriteName, Rectangle source, ButtonElement.PressButtonAction action, bool ignoreAnimation, bool ignoreBackAnimation):
            base (name, x,y,width, height, text, font, align, textColor, selectedColor, pressedColor, action, ignoreAnimation, ignoreBackAnimation)
        {
            Vector4 colorChanges = spriteColor.ToVector4() / textColor.ToVector4();
            spriteSelectedColor = new Color((byte)(colorChanges.X * selectedColor.R), (byte)(colorChanges.Y * selectedColor.G),
                (byte)(colorChanges.Z * selectedColor.B), (byte)(colorChanges.W * selectedColor.A));
            spritePressedColor = new Color((byte)(colorChanges.X * pressedColor.R), (byte)(colorChanges.Y * pressedColor.G),
                (byte)(colorChanges.Z * pressedColor.B), (byte)(colorChanges.W * pressedColor.A));
            this.spriteColor = spriteColor;
            this.spriteName = spriteName;
            this.source = source;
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
                color = spritePressedColor;
            }
            else if (Selected)
            {
                color = spriteSelectedColor;
            }
            else
            {
                color = spriteColor;
            }
            color.R = (byte)(color.R * (float)fonColor.R / 255);
            color.G = (byte)(color.G * (float)fonColor.G / 255);
            color.B = (byte)(color.B * (float)fonColor.B / 255);
            color.A = (byte)(color.A * (float)fonColor.A / 255);
            game.DrawSprite(this.spriteName, new Rectangle(X, Y, Width, Height), source, color, 0, Vector2.Zero, SpriteEffects.None, 0);
            if(base.Text!="") base.Draw(game, animation, fonColor);    
        }

        public override void DrawPreActionsUpdate(Game1 game, Microsoft.Xna.Framework.Color fonColor)
        {
            
        }

        public override string ToString()
        {
            return "SpriteButton";
        }
    }
}
