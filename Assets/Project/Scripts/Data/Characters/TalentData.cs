using UnityEngine;

namespace ProjectInsomnia.Data
{
    [CreateAssetMenu(
        fileName = "Talent_",
        menuName = "Project Insomnia/Talent Data"
    )]
    public class TalentData : ScriptableObject
    {
        [SerializeField] private string talentName;

        [TextArea]
        [SerializeField] private string description;

        public string TalentName => talentName;
        public string Description => description;
    }
}