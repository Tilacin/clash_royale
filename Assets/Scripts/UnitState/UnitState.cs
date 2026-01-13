using System.Collections;

using UnityEngine;

public abstract class UnitState : ScriptableObject
{
    protected Unit _unit;

    public virtual void Constructor(Unit unit)
    { 
        _unit = unit;
    }
    public abstract void Init();
    public abstract void Run();
    public abstract void Finish();

#if UNITY_EDITOR
   public virtual void DebugDrowDistance(Unit unit) { }

#endif
}

public enum UnitStateType
{
    None = 0,
    Defoult = 1,
    Chase = 2,
    Attack = 3
}