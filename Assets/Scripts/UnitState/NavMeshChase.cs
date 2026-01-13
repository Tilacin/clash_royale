using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "_NavMeshMove", menuName = "UnitState/NavMeshChase")]
public class NavMeshChase : UnitState
{
    private NavMeshAgent _agent;
    private bool _targetIsEnemy;
    private Unit _targetUnit;
   
    public override void Constructor(Unit unit)
    {
        base.Constructor(unit);

        _targetIsEnemy = _unit.isEnemy == false;

        _agent = _unit.GetComponent<NavMeshAgent>();
        if (_agent == null) Debug.LogError($"На персонаже {unit.name} нет компонента NavMeshAgent");

    }
  
    public override void Init()
    {
        MapInfo.Instance.TryGetNearestUnit(_unit.transform.position, _targetIsEnemy, out _targetUnit, out float distance);
       
    }

    public override void Run()
    {
        if(_targetUnit == null)
        {
            _unit.SetState(UnitStateType.Defoult);
            return;
        }
        float distanceToTarget = Vector3.Distance(_unit.transform.position, _targetUnit.transform.position);

        if (distanceToTarget > _unit.parameters.stopChaseDistance) _unit.SetState(UnitStateType.Defoult);
        else if (distanceToTarget <= _unit.parameters.startAttackDistance + _targetUnit.parameters.modelRadius) _unit.SetState(UnitStateType.Attack);
        else
        {
            _agent.SetDestination(_targetUnit.transform.position);
        }
    }
    public override void Finish()
    {
        _agent.SetDestination(_unit.transform.position);
    }

#if UNITY_EDITOR
    public override void DebugDrowDistance(Unit unit)
    {
        Handles.color = Color.white;
        Handles.DrawWireDisc(unit.transform.position, Vector3.up, unit.parameters.startChaseDistance);
        Handles.color = Color.red;
        Handles.DrawWireDisc(unit.transform.position, Vector3.up, unit.parameters.stopChaseDistance);
    }
#endif

}
