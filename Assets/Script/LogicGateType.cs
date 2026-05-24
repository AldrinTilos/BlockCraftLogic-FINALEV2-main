using UnityEngine;

public class LogicGateType : MonoBehaviour
{
    public enum GateType
    {
        AND,
        OR,
        NOT
    }

    public GateType gateType;
}