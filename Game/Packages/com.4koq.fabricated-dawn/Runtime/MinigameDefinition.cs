using UnityEngine;

namespace FabricatedDawn
{
    public abstract class MinigameDefinition : ScriptableObject
    {
        public string puzzleId;
        public string roomId;
        public string hotspotId;

        internal abstract MinigameBase Create(AdventureSession session);
    }
}
