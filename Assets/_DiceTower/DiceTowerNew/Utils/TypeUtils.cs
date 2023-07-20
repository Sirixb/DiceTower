using System;

namespace DiceTowerNew
{
    public static class TypeUtils
    {
        public static Type GetNPCType(NPCType NPCType)
        {
            return NPCType switch
            {
                NPCType.Monk => typeof(MonkNPCController),
                NPCType.Princess => typeof(PrincessNPCController),
                NPCType.None or _ => typeof(NPCController),
            };
        }
    }
}
