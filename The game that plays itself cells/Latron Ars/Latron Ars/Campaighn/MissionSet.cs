using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI.Engine
{
    struct MissionsAndRequires
    {
        Mission mission;
        int[] requiredMissions;
        Vector2 position;
        string textureName;
        int size;

        public int Size { get { return size; } }
        public string TextureName { get { return textureName; } set { textureName = value; } }
        public Vector2 Position { get { return position; } }
        public Mission Mission { get { return mission; } set { mission = value; } }
        public int[] RequiredMissions { get { return requiredMissions; } }

        public MissionsAndRequires (Mission mission, int[] required, Vector2 position, string textureName, int size)
        {
            this.textureName = textureName;
            this.position = position;
            this.mission = mission;
            this.requiredMissions = required;
            this.size = size;
        }
    }

    class MissionSet
    {
        MissionsAndRequires[][] missions;
        int progressCondition;
        string missionAim;

        public string MissionAim { get { return missionAim; } }
        public int ProgressCondition { get { return progressCondition; } }
        public MissionsAndRequires[][] Missions { get { return missions; } }

        public MissionSet (int[] numberOfMissions, int progressCondition, string missionAim)
        {
            this.missionAim = missionAim;
            this.progressCondition = progressCondition;
            missions = new MissionsAndRequires[numberOfMissions.Length][];
            for(int i = 0; i<missions.Length;i++)
            {
                missions[i] = new MissionsAndRequires[numberOfMissions[i]];
            }
        }
    }
}
