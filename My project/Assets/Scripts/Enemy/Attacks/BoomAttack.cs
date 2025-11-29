using Cysharp.Threading.Tasks;
using Player;

namespace DefaultNamespace.Enemy.Attacks
{
    public class BoomAttack : IAttackModule
    {
        public UniTask Attack(EnemyStatsData statsData, PlayerEntity target, WeaponBehaviour weaponBehaviour = null)
        {
            throw new System.NotImplementedException();
        }
    }
}