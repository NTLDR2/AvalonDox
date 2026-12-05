using System.Diagnostics.CodeAnalysis;
using AvalonDockTest.TestHelpers;
using NUnit.Framework;

/// <summary>
/// Assembly-wide NUnit teardown fixture placed in the global namespace so its
/// <see cref="OneTimeTearDownAttribute"/> runs strictly once after every fixture in
/// <c>AvalonDockTest</c> has completed, shutting down <see cref="TestHost"/> cleanly before
/// NUnit unloads the child <c>AppDomain</c> on .NET Framework 4.8.
/// </summary>
[SetUpFixture]
[SuppressMessage("Design", "CA1050:Declare types in namespaces", Justification = "NUnit assembly-level [SetUpFixture] must reside in the global namespace to span all test namespaces.")]
public sealed class AssemblyTestHostTearDown
{
	[OneTimeTearDown]
	public void RunAfterAllTests()
	{
		TestHost.ShutdownOnAppDomainUnload();
	}
}