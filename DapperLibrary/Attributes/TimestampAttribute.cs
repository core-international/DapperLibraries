using System;

namespace DapperLibrary.Attributes;

[AttributeUsage(AttributeTargets.Property, Inherited = true)]
public class TimestampAttribute : Attribute
{
}