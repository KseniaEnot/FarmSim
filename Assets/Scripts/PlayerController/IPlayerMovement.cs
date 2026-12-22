using UnityEngine;

namespace FarmSim.Player
{
    public interface IPlayerMovement
    {
        public void Move(Vector2 vectorMove);
        public void MoveWithSpeed(Vector2 vectorMove, float speed);
        public void Rotate(Vector2 vectorRotate);
    }
}
