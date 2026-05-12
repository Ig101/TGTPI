using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI.Engine
{
    class SpecEffect:GameObject
    {
        Warlord owner;
        float timeToEnd;
        float alphaDecreaseRate;

        public Warlord Owner { get { return owner; } set { owner = value; } }
        public float TimeToEnd { get { return timeToEnd; } set { timeToEnd = value; } }
        public float AlphaDecreaseRate { get { return alphaDecreaseRate; } }

        //ObjectConstructor
        public SpecEffect (Scene parent, int x, int y, int z, float angle, float size, 
            Sprite sprite, float timeToEnd, Warlord owner, bool alphaDecrease)
            :base(parent, x,y,z,angle,0,0,size,sprite,0)
        {
            this.owner = owner;
            this.timeToEnd = timeToEnd;
            if(owner!=null)
            {
                ChangeEmittersStartingColor(owner.Color);
            }
            if(alphaDecrease)
            {
                alphaDecreaseRate = 2 / timeToEnd;
            }
            else
            {
                alphaDecreaseRate = 0;
            }
        }

        public override Color GetColor()
        {
            return owner==null?Color.White:owner.Color;
        }

        public override string ToString()
        {
            return "Effect";
        }
    }
}
