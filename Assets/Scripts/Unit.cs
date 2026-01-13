using UnityEngine;

[RequireComponent (typeof(UnitParameters), typeof(Health))]
public class Unit : MonoBehaviour,IHealth
{
    [field: SerializeField] public Health health { get; private set; }

    [field: SerializeField] public UnitParameters parameters;
    [field: SerializeField] public bool isEnemy { get; private set; } = false;
    [SerializeField] private UnitState _defoltStateSO;
    [SerializeField] private UnitState _chaseStateSO;
    [SerializeField] private UnitState _attackStateSO;
    private UnitState _defoltState;
    private UnitState _chaseState;
    private UnitState _attackState;
    private UnitState _currentState;

    private void Start()
    {
        _defoltState = Instantiate(_defoltStateSO);
        _defoltState.Constructor(this);

        _chaseState = Instantiate(_chaseStateSO);
        _chaseState.Constructor(this);

        _attackState = Instantiate(_attackStateSO);
        _attackState.Constructor(this);

        _currentState = _defoltState;
        _currentState.Init();
    }

    private void Update()
    {
        _currentState.Run();
    }

    public void SetState(UnitStateType type)
    {
        _currentState.Finish();
        switch (type)
        {
            case UnitStateType.Defoult:
                _currentState = _defoltState;
                break;
            case UnitStateType.Chase:
                _currentState = _chaseState;
                break;
            case UnitStateType.Attack:
                _currentState = _attackState;
                break;
            default:
                Debug.LogError("Не обрабатывается состояние" + type);
                break;
        }
        _currentState.Init();
    }
#if UNITY_EDITOR
    [SerializeField] private bool _debug = false;
    private void OnDrawGizmos()
    {
        if (_debug == false) return;
        if(_chaseStateSO != null) _chaseStateSO.DebugDrowDistance(this);
    }
#endif
}
