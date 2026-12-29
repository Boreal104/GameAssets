using System.Collections.Generic;
using UnityEngine;

namespace Boreal
{
    public static class AnimatorExtensions
    {
        static readonly Dictionary<RuntimeAnimatorController, HashSet<int>> cache = new Dictionary<RuntimeAnimatorController, HashSet<int>>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetState() => cache.Clear();

        /// <summary>
        /// True when the animator has this parameter. Lets a script use optional parameters
        /// without filling the Console with warnings.
        /// </summary>
        public static bool HasParameter(this Animator animator, int id)
        {
            if (animator == null || !animator.isInitialized) return false;
            RuntimeAnimatorController controller = animator.runtimeAnimatorController;
            if (controller == null) return false;
            if (!cache.TryGetValue(controller, out HashSet<int> ids))
            {
                ids = new HashSet<int>();
                foreach (AnimatorControllerParameter parameter in animator.parameters) ids.Add(parameter.nameHash);
                cache[controller] = ids;
            }
            return ids.Contains(id);
        }
    }
}
