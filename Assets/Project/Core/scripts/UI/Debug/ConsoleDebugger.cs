using UnityEngine;
namespace Core.Debugg
{
    public static class ConsoleDebugger
    {
        public static void Print<T>(T message)
        {
            Debug.Log(message);
        }
    }
}
