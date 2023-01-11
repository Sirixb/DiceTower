using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Timba.Platforms {
    /// <summary>
    /// Specifies a set of platforms to use
    /// 
    /// </summary>
    [Serializable]
    public struct PlatformMask {
        /// <summary>
        /// Converts a layer mask value to an integer value
        /// </summary>
        public int value;

        public bool Includes(Platform platform) {
            return platform.HasFlag(platform);
        }

        /// <summary>
        /// Given a set of layer names as defined by either a Builtin or a User Layer in
        //     the, returns the equivalent layer mask for all of them.
        /// </summary>
        /// <param name="layerNames">List of layer names to convert to a layer mask.</param>
        /// <returns>The layer mask created from the layerNames</returns>
        public static int GetMask(params string[] layerNames) {
            return 0;
        }

        /// <summary>
        /// Given a layer number, returns the name of the layer as defined in either a Builtin
        //     or a User Layer in the
        /// </summary>
        /// <param name="layer"></param>
        /// <returns></returns>
        public static string LayerToName(int layer) {
            return "empty";
        }

        /// <summary>
        /// Given a layer name, returns the layer index as defined by either a Builtin or
        //     a User Layer in the
        /// </summary>
        /// <param name="layerName"></param>
        /// <returns></returns>
        public static int NameToLayer(string layerName) {
            return 0;
        }

        public static implicit operator int(PlatformMask mask) {
            return mask.value;
        }
        //public static implicit operator LayerMask(int intVal);
    }
}
