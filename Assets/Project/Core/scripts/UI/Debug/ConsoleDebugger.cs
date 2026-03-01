using UnityEngine;

namespace Core.Debugging
{
    public static class ConsoleDebugger
    {
        public static void Print<T>(T message)
        {
            Debug.Log(message);
        }
    }
}
