using LastDawn.CameraSystem;
using LastDawn.Config;
using LastDawn.Input;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Tests.PlayMode
{
    /// <summary>Monta un mundo mínimo en código para los tests de Play Mode.</summary>
    public class TestWorld
    {
        public readonly GameObject Root = new GameObject("TestWorld");
        public PlayerMovementConfig Movement;
        public CameraConfig Camera;

        public TestWorld()
        {
            Movement = ScriptableObject.CreateInstance<PlayerMovementConfig>();
            Movement.groundMask = Layer.Mask(Layer.Ground);
            Camera = ScriptableObject.CreateInstance<CameraConfig>();
        }

        public GameObject Ground(float xStart, float width, float topY = 0f)
        {
            var go = new GameObject("Ground") { layer = Layer.Ground };
            go.transform.SetParent(Root.transform);
            go.transform.position = new Vector3(xStart + width / 2f, topY - 0.5f, 0f);
            go.AddComponent<BoxCollider2D>().size = new Vector2(width, 1f);
            return go;
        }

        public (PlayerMotor motor, ScriptedPlayerInput input) Player(string name, float x, float y = 0f)
        {
            var go = new GameObject(name) { layer = Layer.Player };
            go.transform.SetParent(Root.transform);
            go.transform.position = new Vector3(x, y, 0f);
            var body = go.AddComponent<Rigidbody2D>();
            body.sharedMaterial = new PhysicsMaterial2D { friction = 0f };
            var col = go.AddComponent<CapsuleCollider2D>();
            col.size = new Vector2(0.7f, 1.7f);
            col.offset = new Vector2(0f, 0.85f);
            var input = go.AddComponent<ScriptedPlayerInput>();
            var motor = go.AddComponent<PlayerMotor>();
            motor.Configure(Movement);
            return (motor, input);
        }

        public CoopSeparationLimiter Limiter(PlayerMotor a, PlayerMotor b)
        {
            var go = new GameObject("Limiter");
            go.transform.SetParent(Root.transform);
            var l = go.AddComponent<CoopSeparationLimiter>();
            l.Configure(Camera, a, b);
            return l;
        }

        public void Destroy()
        {
            Object.Destroy(Root);
            Object.Destroy(Movement);
            Object.Destroy(Camera);
        }
    }
}
