using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI.Engine
{
    class Sprite
    {
        Animation animation;
        Animation standAnimation;
        float frame;

        byte maxAnimation;
        int[] maxFrame;
        
        float[] frameSpeed;
        bool direction;
        string name;

        ParticleEmitter[] emitters;

        #region properties
        public ParticleEmitter[] Emitters { get { return emitters; } }
        public string Name { get { return name; } set { name = value; } }
        public Animation StandAnimation
        {
            get { return standAnimation; }
            set
            {
                bool b = false;
                if (animation == standAnimation)
                {
                    b = true;
                }
                standAnimation = (byte)standAnimation > MaxAnimation ? standAnimation : value;
                if (b) Animation = standAnimation;
            }
        }
        public Animation Animation
        {
            get { return animation; }
            set
            {
                if ((byte)animation < MaxAnimation)
                {
                    if (animation != value && value != standAnimation)
                    {
                        Frame = 0;
                    }
                    animation = (byte)animation > MaxAnimation ? animation : value;
                    if (frame >= MaxFrame[(int)animation])
                    {
                        Frame = 0;
                    }
                }
            }
        }
        public float Frame
        {
            get { return frame; }
            set
            {
                if ((int)value >= MaxFrame[(byte)animation])
                {
                    if (animation == standAnimation)
                    {
                        frame = value - MaxFrame[(byte)animation];
                    }
                    else
                    {
                        this.animation = standAnimation;
                        frame = 0;
                    }
                }
                else if ((int)value < 0)
                {
                    if (animation == standAnimation)
                    {
                        frame = value + MaxFrame[(byte)animation];
                    }
                    else
                    {
                        this.animation = standAnimation;
                        frame = MaxFrame[(byte)animation];
                    }
                }
                else
                {
                    frame = value;
                }
            }
        }
        public byte MaxAnimation
        {
            get
            {
                return maxAnimation;
            }
        }
        public int[] MaxFrame
        {
            get
            {
                return maxFrame;
            }
        }
        public float[] FrameSpeed { get { return frameSpeed; } set { frameSpeed = value; } }
        public bool Direction { get { return direction; } set { direction = value; } }
        #endregion

        //ObjectConstructor
        public Sprite(Sprite native, GameObject owner)
        {
            this.name = native.Name;
            this.animation = Animation.Stand;
            this.frame = 0;
            this.frameSpeed = new float[native.FrameSpeed.Length];
            native.FrameSpeed.CopyTo(this.FrameSpeed, 0);
            this.maxFrame = new int[native.MaxFrame.Length];
            native.MaxFrame.CopyTo(this.maxFrame, 0);
            this.maxAnimation = native.MaxAnimation;
            this.direction = true;
            this.standAnimation = Animation.Stand;
            if (native.Emitters != null)
            {
                this.emitters = new ParticleEmitter[native.Emitters.Length];
                for (int i = 0; i < emitters.Length; i++)
                {
                    this.emitters[i] = new ParticleEmitter(native.Emitters[i],owner);
                }
            }
            else
            {
                this.emitters = null;
            }
        }

        //NativeConstructor
        public Sprite(string name, byte maxAnimation, int[] maxFrame, ParticleEmitter[] emitters)
        {
            this.emitters = emitters;
            this.maxAnimation = maxAnimation;
            this.maxFrame = maxFrame;
            this.name = name;
            this.frameSpeed = new float[maxFrame.Length];
            for (int i = 0; i < maxFrame.Length;i++ )
            {
                frameSpeed[i] = 1f;
            }
            direction = true;
        }

        public Sprite(string name)
        {
            this.maxAnimation = 0;
            this.maxFrame = new int[]{0};
            this.name = name;
            this.frameSpeed = new float[maxFrame.Length];
            for (int i = 0; i < maxFrame.Length; i++)
            {
                frameSpeed[i] = 1f;
            }
            direction = true;
        }

        public void Update(float milliseconds, float speedMod)
        {
            if (maxFrame[(int)animation] > 0)
            {
                Frame += milliseconds / 16f * frameSpeed[(int)animation] * speedMod * (direction ? 1 : -1);
            }
        }
    }
}
