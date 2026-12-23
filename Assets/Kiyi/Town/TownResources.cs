using System.Collections.Generic;
using UnityEngine;

namespace Kiyi
{
    // Unity does not reclaim runtime-created meshes and materials with their MeshRenderer.
    sealed class TownResources : MonoBehaviour
    {
        readonly List<Object> assets = new List<Object>();

        public T Keep<T>(T item) where T : Object
        {
            assets.Add(item);
            return item;
        }

        void OnDestroy()
        {
            foreach (var asset in assets)
                if (asset) Destroy(asset);
        }
    }
}
