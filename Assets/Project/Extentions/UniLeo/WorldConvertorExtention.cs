using Leopotam.Ecs;

namespace Voody.UniLeo
{
    public static class WorldConvertorExtention
    {
        public static EcsSystems ConvertSceneExtention(this EcsSystems ecsSystems)
        {
            ecsSystems.Add(new WorldInitSystemExtention());
            return ecsSystems;
        }
    }
}
