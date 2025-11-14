using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace lab4
{
    public class Input
    {
        private KeyboardState keyboard;
        private MouseState mouse;

        public Input(KeyboardState keyboard, MouseState mouse) { 
            this.keyboard = keyboard;
            this.mouse = mouse;
        }

        public Vector3 GetMoveVector(Vector3 forward, Vector3 right)
        {
            Vector3 deltaPosition = new Vector3();

            if (keyboard.IsKeyDown(Keys.W))
            {
                deltaPosition += forward;
            }

            if (keyboard.IsKeyDown(Keys.S))
            {
                deltaPosition -= forward;
            }

            if (keyboard.IsKeyDown(Keys.A))
            {
                deltaPosition -= right;
            }

            if (keyboard.IsKeyDown(Keys.D))
            {
                deltaPosition += right;
            }

            return deltaPosition;
        }

        public Vector2 GetDeltaRotation()
        {
            return mouse.Delta;
        }

        public bool IsKeyDown(Keys key)
        {
            return keyboard.IsKeyDown(key);
        }
    }
}
