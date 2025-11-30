using Cysharp.Threading.Tasks;
using Player;

namespace DefaultNamespace.Enemy.Attacks
{
    public class ShotAttack : IAttackModule
    {
        public async UniTask Attack(EnemyStatsData statsData, PlayerEntity target, WeaponBehaviour weaponBehaviour)
        {
            await weaponBehaviour.PerformAttack();
        }
        
        
    }
}