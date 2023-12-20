using System;

namespace ChaosAnalyzers.ClassIntegrity
{
    /// <summary>
    ///     Specifies that a constructor with the same signature as the one this attribute is attached
    ///     to must be present on all types inheriting the declaring type of this constructor.
    /// </summary>
    [AttributeUsage(AttributeTargets.Constructor, AllowMultiple = false, Inherited = false)]
    public class ExplicitConstructorAttribute : Attribute
    {
        /// <summary>
        ///     Determines whether the explicit constructor must also be defined for abstract subclasses.
        ///     If <see langword="true"/>, it must be defined.
        /// </summary>
        public readonly bool applyToAbstractClasses;

        /// <summary> Creates a <see cref="ExplicitConstructorAttribute"/>. </summary>
        /// <param name="applyToAbstractClasses">
        ///     Determines whether the explicit constructor must also be defined for abstract subclasses.
        ///     If <see langword="true"/>, it must be defined.
        /// </param>
        public ExplicitConstructorAttribute(bool applyToAbstractClasses = true)
        {
            this.applyToAbstractClasses = applyToAbstractClasses;
        }
    }
}
