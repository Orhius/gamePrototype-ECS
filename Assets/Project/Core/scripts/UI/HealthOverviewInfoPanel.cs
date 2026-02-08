using Core.Character;
using TMPro;
using UnityEngine;

namespace Core
{
    public class HealthOverviewInfoPanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI description = new();
        public BodyPartType partType { private set; get; }
        public BodyPartFlags partFlags { private set; get; }

        public void SetText(string text)
        {
            description.text = text;
        }
        public void SetPart(BodyPartType partType, BodyPartFlags partFlags)
        {
            this.partType = partType;
            this.partFlags = partFlags;
        }
    }
}
