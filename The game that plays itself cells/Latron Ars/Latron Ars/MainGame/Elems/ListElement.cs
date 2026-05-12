using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI
{
    class ListElement:HudElement
    {
        public ListElement (string name, int x, int y, int width, int height, bool ignoreAnimation, bool ignoreBackAnimation):
            base (name,x,y,width,height,false, ignoreAnimation, ignoreBackAnimation)
        {

        }

        public override void PassiveUpdate(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            
        }

        public override void Update(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            
        }

        public override void Draw(Game1 game, Matrix animation, Microsoft.Xna.Framework.Color fonColor)
        {
            
        }

        public override void DrawPreActionsUpdate(Game1 game, Microsoft.Xna.Framework.Color fonColor)
        {
            
        }

        public override string ToString()
        {
            return "List";
        }
    }
}
