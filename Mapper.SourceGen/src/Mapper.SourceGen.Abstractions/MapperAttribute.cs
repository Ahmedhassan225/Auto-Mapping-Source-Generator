using System;

namespace Mapper.SourceGen.Abstractions;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class MapAttribute : Attribute
{
}
