#if NETFRAMEWORK
namespace System.Runtime.CompilerServices;

/// <summary>
/// The .NET Framework reference assemblies do not ship this attribute, while the compiler only
/// needs a type with this exact full name to emit a module initializer.
/// </summary>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
internal sealed class ModuleInitializerAttribute : Attribute;
#endif
