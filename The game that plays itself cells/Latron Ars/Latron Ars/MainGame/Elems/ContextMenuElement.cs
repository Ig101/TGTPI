using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TGTPI.Engine;

namespace TGTPI
{
    class ContextMenuElement: HudElement
    {

        public ContextMenuElement ()
            :base ("context_menu",0,0,0,0,true,false,false)
        {

        }

        public override void PassiveUpdate(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            if(!state.KeysState[1] && prevState.KeysState[1])
            {
                game.GoToMode(mode.Parent);
            }
        }

        public override void Update(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            
        }

        public override void Draw(Game1 game, Microsoft.Xna.Framework.Matrix animation, Microsoft.Xna.Framework.Color fonColor)
        {
            
        }

        public override void DrawPreActionsUpdate(Game1 game, Microsoft.Xna.Framework.Color fonColor)
        {
            
        }
    }
}
