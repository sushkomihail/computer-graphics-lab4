using OpenTK.Graphics.OpenGL4;
using StbImageSharp;

namespace lab4.Rendering
{
    public class Texture : IDisposable
    {
        public int Id { get; private set; }

        public Texture(string path)
        {
            Id = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, Id);

            Load(path);
        }

        private void Load(string path)
        {
            var stream = File.OpenRead(path);
            var image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);

            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, image.Width, image.Height, 0,
                         PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);

            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);

            GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);
        }

        //public void Use(TextureUnit unit = TextureUnit.Texture0)
        //{
        //    GL.ActiveTexture(unit);
        //    GL.BindTexture(TextureTarget.Texture2D, Id);
        //}

        public void Dispose()
        {
            GL.DeleteTexture(Id);
            GC.SuppressFinalize(this);
        }
    }
}
