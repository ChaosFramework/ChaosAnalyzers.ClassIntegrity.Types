using System;

namespace ChaosAnalyzers.ClassIntegrity
{
    /// <summary>
    ///     Marks a method as <see langword="static"/> <see langword="abstract"/>.
    ///     That means every subclass of the declaring type of this method must define
    ///     a method with the same signature.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
    public class StaticAbstractAttribute : Attribute
    {
        /// <summary>
        ///     Specifies whether it's sufficient, if a base class has already overriden
        ///     the <see langword="static"/> <see langword="abstract"/> method.
        /// </summary>
        public enum OverrideBehavior
        {
            /// <summary>
            ///     Every single non-<see langword="abstract"/> subclass must override the <see langword="static"/> <see langword="abstract"/>
            ///     method. Depending on <see cref="AbstractClassBehavior"/> <see langword="abstract"/> classes may have to override the method
            ///     as well.
            /// </summary>
            ForceAll,

            /// <summary>
            ///     It is sufficient, if any base class has already overridden the
            ///     <see langword="static"/> <see langword="abstract"/> method.
            /// </summary>
            AnyAncestor,
        }

        /// <summary>
        ///     Specifies whether <see langword="abstract"/> subclasses must override the method as well.
        ///     Depending on <see cref="OverrideBehavior"/> it may be sufficient if any
        ///     base type has already overridden the method.
        /// </summary>
        public enum AbstractClassBehavior
        {
            /// <summary>
            ///     An <see langword="abstract"/> subclass (or depending on <see cref="OverrideBehavior"/>
            ///     any of its base types) must override the method.
            /// </summary>
            MustDefine,

            /// <summary>
            ///     An <see langword="abstract"/> subclass may override the method.
            ///     Independent of <see cref="OverrideBehavior"/>.
            /// </summary>
            MayDefine,

            /// <summary>
            ///     An <see langword="abstract"/> subclass must not override the method.
            ///     Independent of <see cref="OverrideBehavior"/>.
            /// </summary>
            MustNotDefine
        }

        /// <summary>
        ///     The <see cref="OverrideBehavior"/> used for the <see langword="static"/> <see langword="abstract"/> method.
        /// </summary>
        public readonly OverrideBehavior overrideBehavior;

        /// <summary>
        ///     The <see cref="AbstractClassBehavior"/> used for the <see langword="static"/> <see langword="abstract"/> method.
        /// </summary>
        public readonly AbstractClassBehavior abstractClassBehavior;

        /// <summary>
        ///     Creates an instance of <see cref="StaticAbstractAttribute"/> with the specified behavior.
        ///     If not provided any arguments, the default behavior is that every single non-<see langword="abstract"/> class
        ///     must override the method while <see langword="abstract"/> classes must not override the method.
        /// </summary>
        /// <param name="overrideBehavior"> <inheritdoc cref="overrideBehavior"/> </param>
        /// <param name="abstractClassBehavior"> <inheritdoc cref="abstractClassBehavior"/> </param>
        public StaticAbstractAttribute(
            OverrideBehavior overrideBehavior = OverrideBehavior.ForceAll,
            AbstractClassBehavior abstractClassBehavior = AbstractClassBehavior.MustNotDefine)
        {
            this.overrideBehavior = overrideBehavior;
            this.abstractClassBehavior = abstractClassBehavior;
        }
    }
}
