using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
using lab4.Rendering;

namespace lab4.Objects
{
    public class Plane : Object
    {
        public Plane(Vector3 position, Vector3 rotation, Vector3 scale, int textureId, Material material) : 
            base(position, rotation, scale, textureId, material)
        {
            vertices =
            [
                new Vertex(new Vector3(-1, 0, -1), Vector3.UnitY, new Vector2(0, 0)),
                new Vertex(new Vector3(1, 0, -1), Vector3.UnitY, new Vector2(1, 0)),
                new Vertex(new Vector3(1, 0, 1), Vector3.UnitY, new Vector2(1, 1)),
                new Vertex(new Vector3(-1, 0, 1), Vector3.UnitY, new Vector2(0, 1))
            ];

            indices =
            [
                0, 1, 2,
                2, 3, 0
            ];

            vao = GL.GenVertexArray();
            vbo = GL.GenBuffer();
            ebo = GL.GenBuffer();

            GL.BindVertexArray(vao);

            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float) * 8, vertices, BufferUsageHint.StaticDraw);

            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ebo);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.StaticDraw);

            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 3 * sizeof(float));
            GL.EnableVertexAttribArray(1);

            GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, 8 * sizeof(float), 6 * sizeof(float));
            GL.EnableVertexAttribArray(2);

            GL.BindVertexArray(0);
        }
    }
}
