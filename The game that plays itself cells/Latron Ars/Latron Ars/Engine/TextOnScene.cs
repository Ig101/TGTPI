using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI.Engine
{
    class LogOnScene
    {

        protected string text;
        protected bool convert;
        protected Color color;
        protected float blurTimeStart;
        protected float blurTimeEnd;
        protected float startingTime;
        protected float remainedTime;
        protected string iconName;
        protected float progress;

        public string IconName { get { return iconName; } }
        public float Progress { get { return progress; } }
        public string Text { get { return text; } }
        public bool Convert { get { return convert; } }
        public Color Color { get { return color; } }
        public float BlurTimeStart { get { return blurTimeStart; } }
        public float BlurTimeEnd { get { return blurTimeEnd; } }
        public float StartingTime { get { return startingTime; } }
        public float RemainedTime { get { return remainedTime; } }

        public LogOnScene (string text, bool convert, Color color, float time, string iconName)
        {
            this.text = text;
            this.convert = convert;
            this.color = color;
            this.blurTimeStart = time/10f;
            this.startingTime=time;
            this.remainedTime=time;
            this.blurTimeEnd = time/10f;
            this.progress = 0;
            this.iconName = iconName;
        }

        public virtual void Update(float milliseconds)
        {
            milliseconds /= 1000;
            remainedTime -= milliseconds;
        }

        public void UpdateProgress (float milliseconds)
        {
            progress += milliseconds / 500;
            progress = Math.Min(1, progress);
        }
    }

   /* class TextOnScene: LogOnScene
    {
        float x;
        float y;
        int width;
        bool align;
        Font font;
        int verticalSpeedPerSecond;

        public float X { get { return x; } }
        public float Y { get { return y; } }
        public int Width { get { return width; } }
        public bool Align { get { return align; } }
        public Font Font { get { return font;} }
        public int VerticalSpeedPerSecond { get { return verticalSpeedPerSecond; } }

        public TextOnScene (int x, int y, int width, string text, Color color, bool convert, bool align, Font font,
            int verticalSpeed, float blurTimeStart, float blurTimeEnd, float time):
            base (text,convert,color, time)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.align = align;
            this.font = font;
            this.verticalSpeedPerSecond = verticalSpeed;
            this.blurTimeEnd = blurTimeEnd;
            this.blurTimeStart = blurTimeStart;
        }

        public override void Update(float milliseconds)
        {
            milliseconds /= 1000;
            y += verticalSpeedPerSecond * milliseconds;
            remainedTime -= milliseconds;
        }
    }*/
}
