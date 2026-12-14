using System;

namespace ModernMalick.Core.NaughtyAttributes.Runtime.DrawerAttributes_SpecialCase
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public class ShowNativePropertyAttribute : SpecialCaseDrawerAttribute
    {
    }
}
