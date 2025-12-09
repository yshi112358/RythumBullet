using UnityEngine;
using Project.Note.Interface;
using Project.Note.Bullet.Abstract;

namespace Project.Note.Bullet
{
    /// <summary>
    /// InteractiveBulletRoot全体を管理するクラス
    /// </summary>
    public class InteractiveBulletRoot : BaseBulletRoot
    {
        // 親のINoteInteractiveからscoreDownAmountを取得してoverride
        public override int scoreDownAmount => GetComponentInParent<INoteInteractive>()?.scoreDownAmount ?? 0;
        public override float timeToJudge => GetComponentInParent<INoteInteractive>()?.timeToJudge ?? 0f;
    }
}


