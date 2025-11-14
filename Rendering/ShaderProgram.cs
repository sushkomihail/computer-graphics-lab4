using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace lab4.Rendering
{
    public class ShaderProgram
    {
        private readonly int program = 0;

        public ShaderProgram(string vertexfile, string fragmentfile)
        {
            int vertexShader = CreateShader(ShaderType.VertexShader, vertexfile);
            int fragmentShader = CreateShader(ShaderType.FragmentShader, fragmentfile);

            program = GL.CreateProgram();
            GL.AttachShader(program, vertexShader);
            GL.AttachShader(program, fragmentShader);

            GL.LinkProgram(program);
            GL.GetProgram(program, GetProgramParameterName.LinkStatus, out var code);

            if (code != (int)All.True)
            {
                var infoLog = GL.GetProgramInfoLog(program);
                throw new Exception($"Shader link error (#{program}):\n{infoLog}");
            }

            DeleteShader(vertexShader);
            DeleteShader(fragmentShader);
        }

        public void ActiveProgram() => GL.UseProgram(program);

        public void DeactiveProgram() => GL.UseProgram(0);

        public void DeleteProgram() => GL.DeleteProgram(program);

        public int GetAttribProgram(string name) => GL.GetAttribLocation(program, name);

        public void SetUniformMatrix4(string name, bool transpose, ref Matrix4 matrix)
        {
            int location = GL.GetUniformLocation(program, name);
            GL.UniformMatrix4(location, transpose, ref matrix);
        }

        public void SetUniform3(string name, Vector3 vector)
        {
            int location = GL.GetUniformLocation(program, name);
            GL.Uniform3(location, vector);
        }

        public void SetUniform1(string name, float v0)
        {
            int location = GL.GetUniformLocation(program, name);
            GL.Uniform1(location, v0);
        }

        private int CreateShader(ShaderType shaderType, string shaderFile)
        {
            string shader = File.ReadAllText(shaderFile);
            int shaderId = GL.CreateShader(shaderType);
            GL.ShaderSource(shaderId, shader);
            GL.CompileShader(shaderId);

            GL.GetShader(shaderId, ShaderParameter.CompileStatus, out var code);

            if (code != (int)All.True)
            {
                var infoLog = GL.GetShaderInfoLog(shaderId);
                throw new Exception($"Shader compile error (#{shaderId}):\n{infoLog}");
            }

            return shaderId;
        }

        private void DeleteShader(int shader)
        {
            GL.DetachShader(program, shader);
            GL.DeleteShader(shader);
        }
    }
}
