using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Framework
{
    public class EmptyRaycast : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
        }

        protected EmptyRaycast()
        {
            useLegacyMeshGeneration = false;
        }
    }
}