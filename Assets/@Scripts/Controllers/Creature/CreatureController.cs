using UnityEngine;
using static Define;

public class CreatureController : BaseController
{
    [SerializeField] protected float _moveSpeed = 5f;
    [SerializeField] protected float _sprintSpeed = 8f;

    public int Hp { get; set; }
    public int MaxHp { get; protected set; } = 100;

    protected CharacterController _charCtrl;
    protected Animator _anim;

    public override bool Init()
    {
        if (base.Init() == false) return false;
        _charCtrl = GetComponent<CharacterController>();
        _anim = GetComponentInChildren<Animator>();
        Hp = MaxHp;
        return true;
    }

    public virtual void TakeDamage(int dmg)
    {
        Hp = Mathf.Clamp(Hp - dmg, 0, MaxHp);
        if (Hp <= 0) OnDie();
    }

    protected virtual void OnDie() { }
}
