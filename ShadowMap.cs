using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

public class ShadowMap
{
    public int texture { get; private set; }

    private const int Width = 2048;
    private const int Height = 2048;

    private int fbo;

    public ShadowMap()
    {
        fbo = GL.GenFramebuffer();

        texture = GL.GenTexture();
        GL.BindTexture(TextureTarget.Texture2D, texture);
        GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.DepthComponent,
                     Width, Height, 0, PixelFormat.DepthComponent,
                     PixelType.Float, IntPtr.Zero);

        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToBorder);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToBorder);
        float[] borderColor = { 1.0f, 1.0f, 1.0f, 1.0f };
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureBorderColor, borderColor);

        GL.BindFramebuffer(FramebufferTarget.Framebuffer, fbo);
        GL.FramebufferTexture2D(FramebufferTarget.Framebuffer,
                               FramebufferAttachment.DepthAttachment,
                               TextureTarget.Texture2D, texture, 0);

        GL.DrawBuffer(DrawBufferMode.None);
        GL.ReadBuffer(ReadBufferMode.None);

        GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
    }
    
    public Matrix4 GetLightSpaceMatrix(Vector3 lightPosition)
    {
        var lightProjection = Matrix4.CreateOrthographicOffCenter(-10.0f, 10.0f, -10.0f, 10.0f, 1.0f, 7.5f);
        var lightView = Matrix4.LookAt(lightPosition, Vector3.Zero, Vector3.UnitY);
        return lightProjection * lightView;
    }

    public void BeginRender()
    {
        GL.Viewport(0, 0, Width, Height);
        GL.BindFramebuffer(FramebufferTarget.Framebuffer, fbo);
        GL.Clear(ClearBufferMask.DepthBufferBit);
    }

    public void EndRender()
    {
        GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
    }

    public void BindDepthMap(TextureUnit unit)
    {
        GL.ActiveTexture(unit);
        GL.BindTexture(TextureTarget.Texture2D, texture);
    }
}