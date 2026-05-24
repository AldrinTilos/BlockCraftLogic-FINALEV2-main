using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SocketChecker : MonoBehaviour
{
    public LogicGateType.GateType correctGate;

    public bool isCorrect;

    private XRSocketInteractor socket;

    void Start()
    {
        socket = GetComponent<XRSocketInteractor>();

        if (socket == null)
        {
            Debug.LogError("XRSocketInteractor missing on " + gameObject.name);
        }
    }

    void Update()
    {
        CheckSocket();
    }

    void CheckSocket()
    {
        if (socket == null)
            return;

        if (socket.hasSelection)
        {
            var interactable = socket.firstInteractableSelected;

            LogicGateType gate =
                interactable.transform.GetComponent<LogicGateType>();

            if (gate != null)
            {
                isCorrect = gate.gateType == correctGate;

                Debug.Log(isCorrect ? "Correct Gate!" : "Wrong Gate!");
            }
        }
        else
        {
            isCorrect = false;
        }
    }
}