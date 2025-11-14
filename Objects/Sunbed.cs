using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
using lab4.Rendering;

namespace lab4.Objects
{
    public class Sunbed : Object
    {
        public Sunbed(Vector3 position, Vector3 rotation, Vector3 scale, int textureId, Material material) :
            base(position, rotation, scale, textureId, material)
        {
            ObjectParser.Parse("models/sunbed.obj", out vertices, out indices);
            SetupBuffers();
        }
    }
}
