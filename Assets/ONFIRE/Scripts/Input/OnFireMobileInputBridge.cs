using UnityEngine;
using OnFire.Player;
using OnFire.CameraSystem;

namespace OnFire.Input
{
    /// <summary>Connect UI joystick, sprint/jump buttons and look-area drag events to gameplay.</summary>
    public sealed class OnFireMobileInputBridge : MonoBehaviour
    {
        [SerializeField] private OnFirePlayerMotor player;
        [SerializeField] private OnFireThirdPersonCamera orbitCamera;

        public void SetMove(Vector2 value)
        {
            if (player != null) player.SetMoveInput(value);
        }

        public void SetSprint(bool held)
        {
            if (player != null) player.SetSprint(held);
        }

        public void Jump()
        {
            if (player != null) player.QueueJump();
        }

        public void Look(Vector2 dragDelta)
        {
            if (orbitCamera != null) orbitCamera.AddLookInput(dragDelta);
        }

        public void Bind(OnFirePlayerMotor motor, OnFireThirdPersonCamera cameraRig)
        {
            player = motor;
            orbitCamera = cameraRig;
        }
    }
}