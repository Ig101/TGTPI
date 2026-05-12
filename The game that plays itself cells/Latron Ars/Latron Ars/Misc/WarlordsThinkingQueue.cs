using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI.Engine
{
    class WarlordsThinkingQueue
    {
        Warlord firstLord;
        Warlord secondLord;
        bool tempPlayer;
        int tempStep;

        public WarlordsThinkingQueue (Warlord firstLord, Warlord secondLord)
        {
            this.firstLord = firstLord;
            this.secondLord = secondLord;
            this.tempStep = 0;
        }

        public void Update()
        {
            if(tempPlayer)
            {
                if (firstLord.Thinking && !firstLord.SuspendThinking && tempStep <= firstLord.Squads.Count) 
                    firstLord.Behavior(tempStep);
                else
                {
                    tempPlayer = !tempPlayer;
                    tempStep = 0;
                    return;
                }
            }
            else
            {
                if (secondLord.Thinking && !secondLord.SuspendThinking && tempStep <= secondLord.Squads.Count) 
                    secondLord.Behavior(tempStep);
                else
                {
                    tempPlayer = !tempPlayer;
                    tempStep = 0;
                    return;
                }
            }
            tempStep++;
            if(tempStep > (tempPlayer?firstLord:secondLord).Squads.Count)
            {
                tempStep = 0;
                tempPlayer = !tempPlayer;
            }
        }
    }
}
