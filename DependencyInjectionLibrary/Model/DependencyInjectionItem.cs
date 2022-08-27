using DependencyInjectionLibrary.Model.Enums;

namespace DependencyInjectionLibrary.Model
{
    /// <summary>
    ///     DependencyInjectionItem class
    /// </summary>
    public class DependencyInjectionItem
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DependencyInjectionItem" /> class.
        /// </summary>
        public DependencyInjectionItem()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DependencyInjectionItem" /> class.
        /// </summary>
        /// <param name="lifeCycle">The life cycle.</param>
        /// <param name="baseType">Type of the base.</param>
        /// <param name="concreteType">Type of the concrete.</param>
        public DependencyInjectionItem(LifeCycle lifeCycle, Type baseType, Type concreteType)
        {
            BaseType = baseType;
            ConcreteType = concreteType;
            LifeCycle = lifeCycle;
        }

        /// <summary>
        ///     Gets or sets the life cycle.
        /// </summary>
        /// <value>The life cycle.</value>
        public LifeCycle LifeCycle { get; set; }

        /// <summary>
        ///     Gets or sets the type of the base.
        /// </summary>
        /// <value>The type of the base.</value>
        public Type BaseType { get; set; } = null!;

        /// <summary>
        ///     Gets or sets the type of the concrete.
        /// </summary>
        /// <value>The type of the concrete.</value>
        public Type ConcreteType { get; set; } = null!;
    }
}