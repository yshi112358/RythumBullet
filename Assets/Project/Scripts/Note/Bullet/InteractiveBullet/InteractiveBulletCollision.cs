using Project.Player;
using Project.Note.Bullet.Abstract;

namespace Project.Note.Bullet
{
    /// <summary>
    /// InteractiveBullet（Impact系）の当たり判定
    /// </summary>
    public class InteractiveBulletCollision : BaseBulletCollision
    {
        protected override void Start()
        {
            base.Start();
            //　必要に応じてoverride
        }

        protected override void OnPlayerEnter(PlayerCollisionManager player)
        {
            _bulletRoot.DecreaseScore(_bulletRoot.scoreDownAmount);

            // プレイヤーの点滅処理を開始
            if (player != null && player.playerAttacked != null)
            {
                player.playerAttacked.StartBlink();
            }

            _bulletRoot.CompleteNote();
        }
    }
}


