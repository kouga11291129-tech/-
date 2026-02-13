using System;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class AutoCreateAssetAttribute : Attribute
{
    public AutoCreateAssetAttribute() { }
}