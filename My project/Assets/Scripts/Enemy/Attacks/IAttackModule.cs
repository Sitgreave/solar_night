using Cysharp.Threading.Tasks;

namespace DefaultNamespace.Enemy.Attacks
{
    public interface IAttackModule
    {
        UniTask Attack(EnemyStatsData statsData);
    }
}