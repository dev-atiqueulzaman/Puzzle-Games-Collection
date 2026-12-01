using System;

namespace BrickFlow
{
    public abstract class BrickPropertyGrouper
    {
        public abstract void BeginGroup(BrickCustomInspector editor, string groupID, string label);
        public abstract void EndGroup();

        public virtual bool DrawRenderers(BrickCustomInspector editor, string groupID) { return true; }
    }
}
