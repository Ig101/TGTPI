using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGTPI.Engine
{
    class Particle
    {

        ParticleEmitter parent;
        Vector3 position;
        float angle;
        float size;
        float alpha;
        float velocity;
        float lifeTime;

        public float Velocity { get { return velocity; } set { velocity = value; } }
        public ParticleEmitter Parent { get { return parent; } set { parent = value; } }
        public Vector3 Position { get { return position; } set { position = value; } }
        public float Angle { get { return angle; } set { angle = value; } }
        public float Size { get { return size; } set { size = value; } }
        public float Alpha { get { return alpha; } set { alpha = value; } }
        public float LifeTime { get { return lifeTime; } set { lifeTime = value; } }

        public Particle (Vector3 position, float velocity, float angle, float size, float alpha, float lifeTime, ParticleEmitter parent)
        {
            this.parent = parent;
            this.velocity = velocity;
            this.position = position;
            this.angle = angle;
            this.size = size;
            this.alpha = alpha;
            this.lifeTime = lifeTime;
        }

        public void ReplaceParticle (Vector3 position, float velocity, float angle, float size, float alpha, float lifeTime)
        {
            this.velocity = velocity;
            this.position = position;
            this.angle = angle;
            this.size = size;
            this.alpha = alpha;
            this.lifeTime = lifeTime;
        }

        public bool Update (float milliseconds)
        {
            milliseconds /= 1000;
            velocity += parent.VelocitySpeed * milliseconds;
            angle += parent.AngleSpeed * milliseconds;
            size += parent.SizeSpeed * milliseconds;
            alpha -= parent.AlphaSpeed * milliseconds;
            lifeTime -= milliseconds;
            if(size<=0 || alpha<=0 || lifeTime<=0)
            {
                parent.ParticlesPool.Push(this);
                return false;
            }
            else
            {
                position = parent.Rule(this);
                return true;
            }
        }
    }

    class ParticleEmitter
    {
        public delegate Vector3 MoveRule(Particle particle);

        GameObject parent;
        int parentAttachNumber;
        MoveRule rule;
        string textureName;
        bool[][] hiden;
        
        float velocityStart;
        float sizeStart;
        float alphaStart;
        float lifeTimeStart;
        float angleStart;
        Vector3 positionStart;
        Color colorStart;

        float velocityRange;
        float sizeRange;
        float angleRange;
        Vector3 positionRange;

        float velocitySpeed;
        float angleSpeed;
        float sizeSpeed;
        float alphaSpeed;
        Stack<Particle> particlesPool = new Stack<Particle>();

        int numberPerSecond;
        bool colorisation;

        #region properties
        public bool Colorisation { get { return colorisation; } }
        public GameObject Parent { get { return parent; } }
        public int ParentAttachNumber { get { return parentAttachNumber; } }
        public Color ColorStart { get { return colorStart; } set { colorStart = value; } }
        public int NumberPerSecond { get { return numberPerSecond; } }
        public bool[][] Hiden { get { return hiden; } set { hiden = value; } }
        public Vector3 PositionStart { get { return positionStart; } }
        public Vector3 PositionRange { get { return positionRange; } }
        public Stack<Particle> ParticlesPool { get { return particlesPool; } }
        public MoveRule Rule { get { return rule; } }
        public string TextureName { get { return textureName; } }
        public float VelocityStart { get { return velocityStart; } }
        public float SizeStart { get { return sizeStart; } }
        public float AlphaStart { get { return alphaStart; } }
        public float LifeTimeStart { get { return lifeTimeStart; } }
        public float AngleStart { get { return angleStart; } }
        public float VelocityRange{get{return velocityRange;}}
        public float SizeRange{get{return sizeRange;}}
        public float AngleRange { get { return angleRange; } }
        public float VelocitySpeed { get { return velocitySpeed; } }
        public float AngleSpeed { get { return angleSpeed; } }
        public float SizeSpeed { get { return sizeSpeed; } }
        public float AlphaSpeed { get { return alphaSpeed; } }
        #endregion

        //Object
        public ParticleEmitter (ParticleEmitter native, GameObject parent)
        {
            this.colorisation = native.Colorisation;
            this.parentAttachNumber = native.ParentAttachNumber;
            this.parent = parent;
            this.colorStart = native.ColorStart;
            this.hiden = native.Hiden;
            this.numberPerSecond = native.NumberPerSecond;
            this.rule= native.Rule;
            this.textureName = native.TextureName;
            this.velocityStart = native.VelocityStart;
            this.sizeStart = native.SizeStart;
            this.alphaStart = native.AlphaStart;
            this.lifeTimeStart = native.LifeTimeStart;
            this.angleStart = native.AngleStart;
            this.velocityRange = native.VelocityRange;
            this.sizeRange = native.SizeRange;
            this.angleRange = native.AngleRange;
            this.velocitySpeed = native.VelocitySpeed;
            this.angleSpeed = native.AngleSpeed;
            this.sizeSpeed = native.SizeSpeed;
            this.alphaSpeed = native.AlphaSpeed;
            this.positionRange = native.PositionRange;
            this.positionStart = native.PositionStart;
        }

        public ParticleEmitter (string textureName, MoveRule rule, Vector3 positionStart, float velocityStart, float sizeStart, 
            float alphaStart, float lifeTimeStart, float angleStart, Vector3 positionRange, float velocityRange, float sizeRange, 
            float angleRange, float velocitySpeed, float angleSpeed, float sizeSpeed, float alphaSpeed, int numberPerOperation, 
            bool[][] hiden, Color color, int parentMesh, bool colorisation)
        {
            this.colorisation = colorisation;
            this.parentAttachNumber = parentMesh;
            this.colorStart = color;
            this.numberPerSecond = numberPerOperation;
            this.hiden = hiden;
            this.rule = rule;
            this.textureName = textureName;
            this.velocityStart = velocityStart;
            this.sizeStart = sizeStart;
            this.alphaStart = alphaStart;
            this.lifeTimeStart = lifeTimeStart;
            this.angleStart = angleStart;
            this.velocityRange = velocityRange;
            this.sizeRange = sizeRange;
            this.angleRange = angleRange;
            this.velocitySpeed = velocitySpeed;
            this.angleSpeed = angleSpeed;
            this.sizeSpeed = sizeSpeed;
            this.alphaSpeed = alphaSpeed;
            this.positionStart = positionStart;
            this.positionRange = positionRange;
        }

        public void Update(float milliseconds, Scene scene, Sprite sprite, OuterSprite spriteInfo)
        {
            int number = (int)(numberPerSecond * milliseconds / 1000);
            for(int i = 0; i<number;i++)
            {
                Particle particle;
                Vector3 position;
                if (spriteInfo != null && parentAttachNumber>=0)
                {
                    Vector2 pos2D = Vector2.Transform(Vector2.Zero, spriteInfo.Objects[parentAttachNumber].
                        Animations[(int)sprite.Animation].Frames[(int)sprite.Frame].WholeMatrix);
                    position = new Vector3(pos2D.X*0.7f, -pos2D.X*0.7f, -pos2D.Y/1.7f);
                }
                else position = Vector3.Zero;
                position += new Vector3(parent.X,parent.Y,parent.GetZ()) + positionStart + positionRange *
                    new Vector3((float)(scene.rand.NextDouble() * 2 - 1), (float)(scene.rand.NextDouble() * 2 - 1),
                        (float)(scene.rand.NextDouble() * 2 - 1));
                float velocity = velocityStart + velocityRange * (float)(scene.rand.NextDouble()*2-1);
                float angle = angleStart + angleRange * (float)(scene.rand.NextDouble() * 2 - 1);
                float size = sizeStart + sizeRange * (float)(scene.rand.NextDouble() * 2 - 1);
                if(particlesPool.Count>0)
                {
                    particle = particlesPool.Pop();
                    particle.ReplaceParticle(position, velocity, angle, size, alphaStart, lifeTimeStart);
                }
                else
                {
                    particle = new Particle(position, velocity, angle, size, alphaStart, lifeTimeStart,this);
                }
                scene.Particles.Add(particle);
            }
        }

        #region Rules
        public static Vector3 NormalRule (Particle particle)
        {
            Vector3 position = particle.Position;
            Vector2 positionChange = new Vector2(particle.Velocity * (float)Math.Cos(-particle.Angle) * 0.7f, 
                particle.Velocity * (float)Math.Sin(-particle.Angle));
            position += new Vector3(positionChange.X, -positionChange.X, positionChange.Y);
            return position;
        }
        #endregion
    }
}
