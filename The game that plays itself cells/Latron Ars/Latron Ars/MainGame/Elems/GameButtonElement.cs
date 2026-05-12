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
    class GameButtonElement:SpriteButtonElement
    {
        public delegate void PressGameButtonAction(Game1 game, Mode mode, GameButtonElement element, Vector2 point);

        PressGameButtonAction action;
        PressGameButtonAction hoverAction;
        GameElement parentElement;
        Rectangle deadZone;

        public Rectangle DeadZone { get { return deadZone; } }
        public PressGameButtonAction HoverAction { get { return hoverAction; } }
        public PressGameButtonAction Action { get { return action; } }
        public GameElement ParentElement { get { return parentElement; } set { parentElement = value; } }
        
        public GameButtonElement(string name, int x, int y, int width, int height, Color selectedColor, Color pressedColor, 
            Color spriteColor, string spriteName, Rectangle source, PressGameButtonAction action, PressGameButtonAction hoverAction,
            bool ignoreAnimation, bool ignoreBackAnimation, GameElement parent, Rectangle deadZone):
            base(name,x,y,width,height,"",Font.Large,true,Color.White,selectedColor,pressedColor,spriteColor,
            spriteName,source,null,ignoreAnimation,ignoreBackAnimation)
        {
            this.deadZone = deadZone;
            this.hoverAction = hoverAction;
            this.parentElement = parent;
            this.action = action;
        }

        public override void PassiveUpdate(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            if (Pressed == true)
            {
                bool use = state.MousePosition.X < deadZone.Left || state.MousePosition.X > deadZone.Right ||
                    state.MousePosition.Y < deadZone.Top || state.MousePosition.Y > deadZone.Bottom;
                if (use) HoverSkillUse(game, mode, this, new Vector2(state.MousePosition.X, state.MousePosition.Y));
                else parentElement.ChosenTile = new Point(-1, -1);
                if (!state.LeftButtonState && prevState.LeftButtonState)
                {
                    if(use) action(game, mode, this, new Vector2(state.MousePosition.X,state.MousePosition.Y));
                    Pressed = false;
                }
            }
            base.PassiveUpdate(game, mode, state, prevState, milliseconds);
        }

        public override void Update(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            Selected = true;
            Point correctedMousePos = base.TransformPointToElementCoords(state.MousePosition);
            if (base.CheckMousePositionInElement(state.MousePosition) &&
                state.LeftButtonState && !prevState.LeftButtonState)
            {
                Pressed = true;
            }
            ArrowsMechanics(mode, state);
        }

        public override void Draw(Game1 game, Matrix animation, Microsoft.Xna.Framework.Color fonColor)
        {
            Color color;
            if (Pressed)
            {
                color = SpritePressedColor;
            }
            else if (Selected)
            {
                color = SpriteSelectedColor;
            }
            else
            {
                color = SpriteColor;
            }
            color.R = (byte)(color.R * (float)fonColor.R / 255);
            color.G = (byte)(color.G * (float)fonColor.G / 255);
            color.B = (byte)(color.B * (float)fonColor.B / 255);
            game.DrawSprite(this.SpriteName, new Rectangle(X, Y, Width, Height), Source, color, 0, Vector2.Zero, SpriteEffects.None, 0);
        }

        public override void DrawPreActionsUpdate(Game1 game, Microsoft.Xna.Framework.Color fonColor)
        {
            
        }

        public override string ToString()
        {
            return "SpriteButton";
        }

        public static void SkillUse1 (Game1 game, Mode mode, GameButtonElement element, Vector2 point)
        {
            if (element.ParentElement.TileAccess)
            {
                element.ParentElement.Player.PlayReserve(0, element.ParentElement.ChosenTile.X, element.ParentElement.ChosenTile.Y);
            }
            element.ParentElement.ChosenTile = new Point(-1, -1);
        }

        public static void SkillUse2(Game1 game, Mode mode, GameButtonElement element, Vector2 point)
        {
            if (element.ParentElement.TileAccess)
            {
                element.ParentElement.Player.PlayReserve(1, element.ParentElement.ChosenTile.X, element.ParentElement.ChosenTile.Y);
            }
            element.ParentElement.ChosenTile = new Point(-1, -1);
        }

        public static void SkillUse3(Game1 game, Mode mode, GameButtonElement element, Vector2 point)
        {
            if (element.ParentElement.TileAccess)
            {
                element.ParentElement.Player.PlayReserve(2, element.ParentElement.ChosenTile.X, element.ParentElement.ChosenTile.Y);
            }
            element.ParentElement.ChosenTile = new Point(-1, -1);
        }

        public static void SkillUse4(Game1 game, Mode mode, GameButtonElement element, Vector2 point)
        {
            if (element.ParentElement.TileAccess)
            {
                element.ParentElement.Player.PlayReserve(3, element.ParentElement.ChosenTile.X, element.ParentElement.ChosenTile.Y);
            }
            element.ParentElement.ChosenTile = new Point(-1, -1);
        }

        public static void SkillUse5(Game1 game, Mode mode, GameButtonElement element, Vector2 point)
        {
            if (element.ParentElement.TileAccess)
            {
                element.ParentElement.Player.PlayReserve(4, element.ParentElement.ChosenTile.X, element.ParentElement.ChosenTile.Y);
            }
            element.ParentElement.ChosenTile = new Point(-1, -1);
        }

        public static void HoverSkillUse(Game1 game, Mode mode, GameButtonElement element, Vector2 point)
        {
            Vector2 position = element.ParentElement.TransformMouseCoordsToField(point);
            Point tile = new Point((int)(position.X / Scene.tileSize), (int)(position.Y / Scene.tileSize));
            if(tile.X>=0 && tile.X < element.ParentElement.Scene.Tiles.GetLength(0) &&
                tile.Y>=0 && tile.Y < element.ParentElement.Scene.Tiles.GetLength(1))
            {
                element.ParentElement.ChosenTile = tile;
                element.ParentElement.TileAccess = element.ParentElement.CheckTileAcceccibility(element.ParentElement.ChosenTile);
            }
            else
            {
                element.ParentElement.ChosenTile = new Point(-1, -1);
            }
        }
    }
}
