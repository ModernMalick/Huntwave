using System;

namespace ModernMalick.Core.NaughtyAttributes.Runtime.DrawerAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class ExpandableAttribute : DrawerAttribute
    {
        public bool IsReadonly { get; private set; }

        public ExpandableAttribute(bool isReadonly = false)
        {
            IsReadonly = isReadonly;
        }
    }
}
