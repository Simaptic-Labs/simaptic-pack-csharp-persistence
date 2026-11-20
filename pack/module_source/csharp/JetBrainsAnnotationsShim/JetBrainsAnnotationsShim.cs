using System;

namespace JetBrains.Annotations
{
    [AttributeUsage(AttributeTargets.All)]
    public sealed class NotNullAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.All)]
    public sealed class CanBeNullAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.All)]
    public sealed class ItemNotNullAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.All)]
    public sealed class ItemCanBeNullAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.All)]
    public sealed class PublicAPIAttribute : Attribute
    {
        public PublicAPIAttribute() { }
        public PublicAPIAttribute(string comment) { }
    }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ContractAnnotationAttribute : Attribute
    {
        public string Contract { get; private set; }
        public bool ForceFullStates { get; private set; }

        public ContractAnnotationAttribute(string contract)
        {
            Contract = contract;
        }

        public ContractAnnotationAttribute(string contract, bool forceFullStates)
        {
            Contract = contract;
            ForceFullStates = forceFullStates;
        }
    }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class StringFormatMethodAttribute : Attribute
    {
        public string FormatParameterName { get; private set; }

        public StringFormatMethodAttribute(string formatParameterName)
        {
            FormatParameterName = formatParameterName;
        }
    }

    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class InvokerParameterNameAttribute : Attribute { }
}
