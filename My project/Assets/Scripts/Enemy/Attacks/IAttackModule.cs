using Cysharp.Threading.Tasks;
using Player;

namespace DefaultNamespace.Enemy.Attacks
{
    public interface IAttackModule
    {
        UniTask Attack(EnemyStatsData statsData, PlayerEntity target, WeaponBehaviour weaponBehaviour = null);
    }
}