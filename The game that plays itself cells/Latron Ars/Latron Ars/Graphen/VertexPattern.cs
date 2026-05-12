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
    class VertexPattern
    {
        int[] indices;
        VertexPositionNormalTexture[] vertices;
        BasicEffect effect;
        string textureName = null;
        int specularPower=0;
        float brightness;
        float alpha;
        bool additive = false;
        Random rand;

        public bool Additive { get { return additive; } }

        public VertexPattern(VertexPatternType type, object[] objs, Random rand)
        {
            this.rand = rand;
            switch(type)
            {
                case VertexPatternType.forest:
                    CreateForestPattern((Tile[,])objs[0], (List<GameObject>)objs[1]);
                    break;
            }
        }

        void CreateForestPattern (Tile[,] tiles, List<GameObject> objects)
        {
            additive = true;
            alpha = 0.8f;
            brightness = 0.00f;
            specularPower = 2050;
            textureName = "leaves_texture";
            //Vertices
            List<VertexPositionNormalTexture> verticesArray = new List<VertexPositionNormalTexture>();
            List<Vector3> positions = new List<Vector3>();
            for (int x = 0; x < tiles.GetLength(0); x++)
            {
                for (int y = 0; y < tiles.GetLength(1); y++)
                {
                    if (tiles[x, y].Name == "forest")
                    {
                        /*for (int i = 0; i < rand.Next(5, 6); i++)
                        {
                            positions.Add(new Vector3(rand.Next((int)((x) * Scene.tileSize), (int)((x + 1) * Scene.tileSize)),
                                tiles[x, y].Height * 3 + rand.Next(20, 40),
                                rand.Next((int)((y) * Scene.tileSize), (int)((y + 1) * Scene.tileSize))));
                        }*/
                        for(int x1 = 0;x1<3;x1++)
                        {
                            for(int y1=0;y1<3;y1++)
                            {
                                positions.Add(new Vector3(((x+0.17f+x1/3f) * Scene.tileSize)+40,
                                    tiles[x, y].Height * 3 + rand.Next(60, 80),
                                    ((y+0.17f+y1/3f) * Scene.tileSize)+40));
                            }
                        }
                    }
                }
            }
          /*  foreach(GameObject obj in objects)
            {
                if (obj.Sprite.Name.Length>4 && obj.Sprite.Name.Substring(0,4) == "tree")
                {
                    positions.Add(new Vector3(obj.X+60,
                        obj.Parent.GetTile(obj.X, obj.Y).Height * 3 + obj.Size*rand.Next(350, 380),
                        obj.Y+60));
                    for(int i =0; i<8;i++)
                    {
                        positions.Add(new Vector3(obj.X +60+ Scene.tileSize/2 * (float)Math.Cos(MathHelper.PiOver4 * i),
                            obj.Parent.GetTile(obj.X, obj.Y).Height * 3 + obj.Size*rand.Next(260, 350),
                            obj.Y +60+ Scene.tileSize / 2 * (float)Math.Sin(MathHelper.PiOver4 * i)));
                    }
                }
            }*/
            //
            int k = positions.Count;
            for (int i = 0; i < positions.Count;i++ )
            {
                for(int j=1; j<k;j++)
                {
                    if(positions[j-1].X+positions[j-1].Z+positions[j-1].Y >  positions[j].X+positions[j].Z+positions[j].Y)
                    {
                        Vector3 temp = positions[j - 1];
                        positions[j - 1] = positions[j];
                        positions[j] = temp;
                    }
                }
                k = k - 1;
            }
            //
                for (int i = 0; i < positions.Count; i++)
                {
                    float size = ((float)rand.NextDouble() * 0.4f + 0.8f)*3;
                    int posX = rand.Next(100) % 3;
                    int posY = rand.Next(100) % 2;
                    Vector3 xyz = positions[i];
                    Matrix transformation = Matrix.CreateRotationY(MathHelper.PiOver4);
                    verticesArray.Add(new VertexPositionNormalTexture(xyz + Vector3.Transform(new Vector3(
                        -30 * size, +24 * size, -40 * size), transformation),
                        new Vector3(0.4f, 1, 0.4f), new Vector2(posX * 0.33333333f, posY * 0.5f)));
                    verticesArray.Add(new VertexPositionNormalTexture(xyz + Vector3.Transform(new Vector3(
                         +30 * size, +24 * size, -40 * size), transformation),
                        new Vector3(0.4f, 1, 0.4f), new Vector2((posX + 1) * 0.33333333f, posY * 0.5f)));
                    verticesArray.Add(new VertexPositionNormalTexture(xyz + Vector3.Transform(new Vector3(
                         -30 * size, 0, 0), transformation),
                        new Vector3(0.4f, 1, 0.4f), new Vector2(posX * 0.33333333f, (posY + 1) * 0.5f)));
                    verticesArray.Add(new VertexPositionNormalTexture(xyz + Vector3.Transform(new Vector3(
                         +30 * size, 0, 0), transformation),
                        new Vector3(0.4f, 1, 0.4f), new Vector2((posX + 1) * 0.33333333f, (posY + 1) * 0.5f)));
                }
            //Indices
            List<int> indicesArray = new List<int>();
            for(int i = 0; i<verticesArray.Count;i+=4)
            {
                indicesArray.Add(i);
                indicesArray.Add(i + 1);
                indicesArray.Add(i + 2);
                indicesArray.Add(i + 1);
                indicesArray.Add(i + 3);
                indicesArray.Add(i + 2);
            }
            this.indices = indicesArray.ToArray();
            this.vertices = verticesArray.ToArray();
        }

        public void Draw (GraphicsDevice device, Hashtable natives, Matrix view, Matrix world, Matrix projection)
        {
            if(additive)
            {
                device.DepthStencilState = DepthStencilState.DepthRead;
            }
            else
            {
                device.DepthStencilState = DepthStencilState.Default;
            }
            if(effect ==null)
            {
                effect = new BasicEffect(device);
                effect.Alpha = alpha;
                effect.LightingEnabled = true;
                effect.DirectionalLight0.Enabled = false;
                effect.AmbientLightColor = new Vector3(brightness, brightness, brightness);
                effect.EmissiveColor = new Vector3(0.1f, 0.1f, 0.1f);
                effect.TextureEnabled = true;
                effect.SpecularPower = specularPower;
                effect.SpecularColor = new Vector3(0.5f, 0.5f, 0.5f);
                effect.Texture = (Texture2D)natives[textureName];
            }
            if (vertices.Length > 0)
            {
                effect.View = view;
                effect.Projection = projection;
                effect.World = world;
                foreach (EffectPass pass in effect.CurrentTechnique.Passes)
                {
                    pass.Apply();
                    device.DrawUserIndexedPrimitives<VertexPositionNormalTexture>(PrimitiveType.TriangleList, vertices, 0,
                        vertices.Length, indices, 0, indices.Length / 3);
                }
            }
        }
    }
}
