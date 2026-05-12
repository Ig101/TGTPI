using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TGTPI.Engine;

namespace TGTPI
{
    class MissionInfoElement: HudElement
    {
        Mission tempMission;
        ReserveUnit[] firstPlayerReserves;
        Races playerRace;

        public ReserveUnit[] FirstPlayerReserves { get { return firstPlayerReserves; } }
        public Races PlayerRace { get { return playerRace; } set { playerRace = value; } }
        public Mission TempMission { get { return tempMission; } set { tempMission = value; } }

        public MissionInfoElement ()
            :base ("mission_info",0,0,0,0,true,false,false)
        {
            firstPlayerReserves = new ReserveUnit[5];
        }

        public override void PassiveUpdate(Game1 game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            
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
