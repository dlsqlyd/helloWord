using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    // One batched mesh per prefab sector. Cell indices are stored in row order.
    public sealed class HiveSectorGraphic : MaskableGraphic
    {
        [SerializeField] private HiveGridGraphic grid;
        [SerializeField] private byte[] cells;
        internal byte[] Cells => cells;
        public override Texture mainTexture => grid ? grid.mainTexture : Texture2D.whiteTexture;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (!grid || cells == null) return;
            foreach (byte index in cells) grid.DrawCell(mesh, index);
        }
    }
}
