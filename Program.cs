using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Graphics.OpenGL4;
using lab4.Objects;
using lab4.Rendering;

namespace lab4
{
    internal class Program
    {
        private const int WindowWidth = 1500;
        private const int WindowHeight = 1000;

        static void Main()
        {
            var nativeSettings = new NativeWindowSettings()
            {
                ClientSize = new Vector2i(WindowWidth, WindowHeight),
                Title = "Lab 4",
            };

            Scene scene = new Scene(GameWindowSettings.Default, nativeSettings);
            scene.Run();
        }
    }

    class Scene : GameWindow
    {
        private Input input;
        private Camera camera;
        private Vector3 lightPosition;

        private List<Objects.Object> objects;

        private Texture sandTexture;
        private Texture waterTexture;
        private Texture boatTexture;
        private Texture umbrellaTexture;
        private Texture sunbedTexture;

        private Material sandMaterial;
        private Material waterMaterial;
        private Material boatMaterial;
        private Material umbrellaMaterial;
        private Material sunbedMaterial;

        private ShadowMap shadowMap;

        private ShaderProgram baseShaderProgram;
        private ShaderProgram shadowMapProgram;

        public Scene(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
            : base(gameWindowSettings, nativeWindowSettings)
        {
            input = new Input(KeyboardState, MouseState);

            float aspect = Size.X / (float)Size.Y;
            camera = new Camera(45, aspect, 0.1f, 100, 5, 50);
            
            lightPosition = new Vector3(20, 20, 20);

            sandTexture = new Texture("textures/sand.jpg");
            waterTexture = new Texture("textures/water.jpg");
            boatTexture = new Texture("textures/wood.jpg");
            umbrellaTexture = new Texture("textures/umbrella.jpg");
            sunbedTexture = new Texture("textures/sunbed.jpg");

            sandMaterial = new Material(new Vector3(0.5f), new Vector3(0.7f), new Vector3(), 0);
            waterMaterial = new Material(new Vector3(0.8f), new Vector3(0.5f), new Vector3(0.6f), 64);
            boatMaterial = new Material(new Vector3(0.5f), new Vector3(0.7f), new Vector3(), 0);
            umbrellaMaterial = new Material(new Vector3(0.5f), new Vector3(0.6f), new Vector3(0.4f), 32);
            sunbedMaterial = new Material(new Vector3(0.7f), new Vector3(0.3f), new Vector3(0.4f), 16);

            objects = new List<Objects.Object>
            {
                new Plane(new Vector3(0, 0, 0), new Vector3(), new Vector3(10), sandTexture.Id, sandMaterial),
                new Plane(new Vector3(0, 0, -15), new Vector3(), new Vector3(10, 1, 5), waterTexture.Id, waterMaterial),
                new Umbrella(new Vector3(-5, 0, 0), new Vector3(), new Vector3(1), umbrellaTexture.Id, umbrellaMaterial),
                new Umbrella(new Vector3(5, 0, 0), new Vector3(), new Vector3(1), umbrellaTexture.Id, umbrellaMaterial),
                new Boat(new Vector3(-5, 0, -9.5f), new Vector3(), new Vector3(0.6f), boatTexture.Id, boatMaterial),
                new Boat(new Vector3(5, 0, -9.5f), new Vector3(), new Vector3(0.6f), boatTexture.Id, boatMaterial),
                new Sunbed(new Vector3(-3, 0, 0), new Vector3(0, 165, 0), new Vector3(0.3f), sunbedTexture.Id, sunbedMaterial),
                new Sunbed(new Vector3(3, 0, 0), new Vector3(0, 195, 0), new Vector3(0.3f), sunbedTexture.Id, sunbedMaterial)
            };
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            GL.ClearColor(1, 0.95f, 0.8f, 1.0f);
            GL.Enable(EnableCap.DepthTest);

            shadowMap = new ShadowMap();

            baseShaderProgram = new ShaderProgram(@"shaders/base_shader.vert", @"shaders/base_shader.frag");

            CursorState = CursorState.Grabbed;
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);

            GL.Viewport(0, 0, Size.X, Size.Y);

            float aspect = Size.X / (float)Size.Y;
            camera.SetAspect(aspect);
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            if (input.IsKeyDown(Keys.Escape))
            {
                Close();
            }

            camera.Move(input, (float)e.Time);
            camera.Rotate(input, (float)e.Time);
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            baseShaderProgram.ActiveProgram();

            baseShaderProgram.SetUniform3("lightPos", lightPosition);
            baseShaderProgram.SetUniform3("viewPos", camera.Position);

            var view = camera.GetViewMatrix();
            var projection = camera.GetProjectionMatrix();
            baseShaderProgram.SetUniformMatrix4("view", false, ref view);
            baseShaderProgram.SetUniformMatrix4("projection", false, ref projection);

            shadowMap.BindDepthMap(TextureUnit.Texture0);
            baseShaderProgram.SetUniform1("shadowMap", 0);

            RenderObjects(baseShaderProgram);

            baseShaderProgram.DeactiveProgram();

            SwapBuffers();
        }

        protected override void OnUnload()
        {
            foreach (var obj in objects)
            {
                obj.Cleanup();
            }

            baseShaderProgram.DeleteProgram();

            base.OnUnload();
        }

        private void RenderObjects(ShaderProgram shaderProgram)
        {
            foreach (Objects.Object obj in objects)
            {
                obj.Render(shaderProgram);
            }
        }
    }
}