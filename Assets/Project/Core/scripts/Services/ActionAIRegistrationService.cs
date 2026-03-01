using Core.AI;
using System.Collections.Generic;
using System.Linq;

namespace Core.Services
{
    public class ActionAIRegistrationService
    {
        private Dictionary<IActionAIData, int> actions = new();
        private ushort actionsCount = 0;
        public void RegisterType<T>(T component) where T : IActionAIData
        {
            if (!actions.TryGetValue(component, out int id))
            {
                actions.Add(component, actionsCount);
                actionsCount++;
            }
        }
        public ActionScorePair GetPair<T>(T component, float score) where T : IActionAIData
        {
            if (actions.TryGetValue(component, out int id))
            {
                return new ActionScorePair()
                {
                    id = id,
                    score = score
                };
            }
            else
            {
                RegisterType(component);
                return new ActionScorePair()
                {
                    id = actions.Last().Value,
                    score = score
                };
            }
        }
        public IActionAIData TryGetType(int id)
        {
            if (actions.ContainsValue(id))
            {
                return actions.FirstOrDefault(x => x.Value == id).Key;
            }
            return null;
        }
    }
    public interface IActionAIData { }
}

