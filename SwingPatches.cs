using HarmonyLib;
using Il2Cpp;
using UnityEngine;

namespace FullSwing
{
    public static class SwingHelper
    {
        public static void ApplyFullSwing(ObjectAnim anim)
        {
            if (anim == null || anim.m_Target == null || anim.m_Events == null)
                return;

            string objName = anim.gameObject.name;
            string parentName = anim.transform.parent != null ? anim.transform.parent.name : "";

            bool isFridgeDoor = objName == "Door" ||
                                (objName.Contains("Door", System.StringComparison.OrdinalIgnoreCase) &&
                                 (parentName.Contains("Fridge", System.StringComparison.OrdinalIgnoreCase) ||
                                  parentName.Contains("Refrigerator", System.StringComparison.OrdinalIgnoreCase)));

            if (!isFridgeDoor)
                return;

            foreach (iTweenEvent singleEvent in anim.m_Events)
            {
                if (singleEvent == null || singleEvent.vector3s == null || singleEvent.vector3s.Count == 0 ||
                    singleEvent.floats == null || singleEvent.floats.Count == 0)
                    continue;

                if (singleEvent.tweenName == "open")
                {
                    singleEvent.vector3s[0] = FullSwingMain.fullSwing;
                    singleEvent.floats[0] = FullSwingMain.swingSpeed;
                    singleEvent.DeserializeValues();
                }
                else if (singleEvent.tweenName == "close")
                {
                    singleEvent.vector3s[0] = new Vector3(-FullSwingMain.fullSwing.x, 0f, 0f);
                    singleEvent.floats[0] = FullSwingMain.swingSpeed;
                    singleEvent.DeserializeValues();
                }
            }
        }
    }

    [HarmonyPatch(typeof(ObjectAnim), nameof(ObjectAnim.Initialize))]
    public static class SwingInitializePatch
    {
        public static void Postfix(ObjectAnim __instance)
        {
            SwingHelper.ApplyFullSwing(__instance);
        }
    }

    [HarmonyPatch(typeof(ObjectAnim), nameof(ObjectAnim.TryPlay))]
    public static class SwingPatches
    {
        public static void Prefix(ObjectAnim __instance, string name)
        {
            if (name == "open")
            {
                SwingHelper.ApplyFullSwing(__instance);
            }
        }
    }
}
