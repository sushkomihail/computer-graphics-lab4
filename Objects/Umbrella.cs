using OpenTK.Mathematics;
using lab4.Rendering;

namespace lab4.Objects
{
    public class Umbrella : Object
    {
        public Umbrella(Vector3 position, Vector3 rotation, Vector3 scale, int textureId, Material material) : 
            base(position, rotation, scale, textureId, material)
        {
            ObjectParser.Parse("models/umbrella.obj", out vertices, out indices);
            SetupBuffers();
        }
    }
}