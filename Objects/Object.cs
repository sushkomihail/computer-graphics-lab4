using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
using lab4.Rendering;

namespace lab4.Objects
{
    public abstract class Object
    {
        protected Vector3 position;
        protected Vector3 rotation;
        protected Vector3 scale;
        protected int textureId;
        protected Material material;

        protected Vertex[] vertices;
        protected uint[] indices;
        protected int vao;
        protected int vbo;
        protected int ebo;

        public Object(Vector3 position, Vector3 rotation, Vector3 scale, int textureId, Material material)
        {
            this.position = position;
            this.rotation = rotation;
            this.scale = scale;
            this.textureId = textureId;
            this.material = material;
        }

        public void Render(ShaderProgram shaderProgram)
        {
            shaderProgram.SetUniform3("material.ambient", material.Ambient);
            shaderProgram.SetUniform3("material.diffuse", material.Diffuse);
            shaderProgram.SetUniform3("material.specular", material.Specular);
            shaderProgram.SetUniform1("material.shininess", material.Shininess);

            Matrix4 model = Matrix4.CreateScale(scale.X, scale.Y, scale.Z) *
                Matrix4.CreateRotationY(rotation.Y * MathHelper.DegToRad) *
                Matrix4.CreateRotationX(rotation.X * MathHelper.DegToRad) *
                Matrix4.CreateRotationZ(rotation.Z * MathHelper.DegToRad) *
                Matrix4.CreateTranslation(position);

            shaderProgram.SetUniformMatrix4("model", false, ref model);

            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, textureId);
            shaderProgram.SetUniform1("texture0", 0);

            GL.BindVertexArray(vao);
            GL.DrawElements(PrimitiveType.Triangles, indices.Length, DrawElementsType.UnsignedInt, 0);
            GL.BindVertexArray(0);
        }

        public virtual void Cleanup()
        {
            GL.DeleteVertexArray(vao);
            GL.DeleteBuffer(vbo);
            GL.DeleteBuffer(ebo);
        }

        protected void SetupBuffers()
        {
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
