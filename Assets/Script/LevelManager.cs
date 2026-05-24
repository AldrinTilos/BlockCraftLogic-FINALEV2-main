using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public SocketChecker[] sockets;

    public bool AreAllSocketsCorrect()
    {
        foreach (SocketChecker socket in sockets)
        {
            if (!socket.isCorrect)
            {
                return false;
            }
        }

        return true;
    }
}