public class SwordAttackView : Skill
{
    private Block _pendingTarget;

    protected override string SkillId
    {
        get { return SkillIds.SwordAttack; }
    }

    private bool CanWaitForAttackHit
    {
        get { return Player != null && Player.CanPlayAttackAnimation; }
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        if (Player != null)
        {
            Player.AttackHit += OnAttackHit;
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (Player != null)
        {
            Player.AttackHit -= OnAttackHit;
        }

        _pendingTarget = null;
    }

    protected override void Execute(Block target)
    {
        if (!CanWaitForAttackHit)
        {
            PlaySfx(SfxIds.SwordAttack);
            DamageBlock(target, Damage);
            return;
        }

        _pendingTarget = target;
        Player.StartAttack(Cooldown);
    }

    private void OnAttackHit()
    {
        if (_pendingTarget != null)
        {
            PlaySfx(SfxIds.SwordAttack);
        }

        DamageBlock(_pendingTarget, Damage);
        _pendingTarget = null;
    }
}
