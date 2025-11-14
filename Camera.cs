using OpenTK.Mathematics;

namespace lab4
{
    public class Camera
    {
        public Vector3 Position { get; private set; }
        public Vector3 Forward { get; private set; } = -Vector3.UnitZ;
        public Vector3 Up { get; private set; } = Vector3.UnitY;
        public Vector3 Right { get; private set; } = Vector3.UnitX;

        private const float MinXAngle = -90;
        private const float MaxXAngle = 90;

        private float fov;
        private float aspect;
        private float near;
        private float far;
        private float speed;
        private float sensitivity;
        private Vector2 rotation;

        public Camera(float fov, float aspect, float near, float far, float speed, float sensitivity)
        {
            this.fov = fov;
            this.aspect = aspect;
            this.near = near;
            this.far = far;
            this.speed = speed;
            this.sensitivity = sensitivity;
        }

        public void SetAspect(float aspect)
        {
            this.aspect = aspect;
        }

        public void Move(Input input, float deltaTime)
        {
            Vector3 deltaPosition = input.GetMoveVector(Forward, Right);
            Position += deltaPosition * speed * deltaTime;
        }

        public void Rotate(Input input, float deltaTime)
        {
            Vector2 deltaRotation = input.GetDeltaRotation();
            rotation.Y += deltaRotation.X * sensitivity * deltaTime;
            rotation.X -= deltaRotation.Y * sensitivity * deltaTime;
            UpdateLocalVectors();
        }

        public Matrix4 GetViewMatrix()
        {
            return Matrix4.LookAt(Position, Position + Forward, Up);
        }

        public Matrix4 GetProjectionMatrix()
        {
            return Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(fov), aspect, near, far);
        }

        private void UpdateLocalVectors()
        {
            rotation.X = Math.Clamp(rotation.X, MinXAngle, MaxXAngle);
            
            Forward = new Vector3(
                MathF.Cos(MathHelper.DegreesToRadians(rotation.Y)) * MathF.Cos(MathHelper.DegreesToRadians(rotation.X)),
                MathF.Sin(MathHelper.DegreesToRadians(rotation.X)),
                MathF.Sin(MathHelper.DegreesToRadians(rotation.Y)) * MathF.Cos(MathHelper.DegreesToRadians(rotation.X)));

            Forward = Vector3.Normalize(Forward);
            Right = Vector3.Normalize(Vector3.Cross(Forward, Vector3.UnitY));
            Up = Vector3.Normalize(Vector3.Cross(Right, Forward));
        }
    }
}
