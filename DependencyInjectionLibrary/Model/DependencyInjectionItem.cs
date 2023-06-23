using System;
using DependencyInjectionLibrary.Model.Enums;

namespace DependencyInjectionLibrary.Model;

public class DependencyInjectionItem
{
    public DependencyInjectionItem()
    {
    }

    public DependencyInjectionItem(LifeCycle lifeCycle, Type baseType, Type concreteType)
    {
        BaseType = baseType;
        ConcreteType = concreteType;
        LifeCycle = lifeCycle;
    }

    public LifeCycle LifeCycle { get; set; }

    public Type BaseType { get; set; } = null!;

    public Type ConcreteType { get; set; } = null!;
}