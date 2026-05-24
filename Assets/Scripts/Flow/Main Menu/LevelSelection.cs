using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Flow
{
    [CreateAssetMenu(fileName = "Level Selection", menuName = "Flow/Level Selection")]
    public class LevelSelection : ScriptableObject
    {
        public string containerScenePath;
        public LevelDescriptor[] availableLevels;
    }
}
