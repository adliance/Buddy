using Adliance.AspNetCore.Buddy.Testing.Shared;
using Xunit;

namespace Adliance.AspNetCore.Buddy.Testing.v3;

/// <summary>
/// xUnit v3 fixture that starts the dependencies described by <typeparamref name="TOptions"/> (database, app containers,
/// in-process app, Playwright browser) before the first test of the class and disposes them after the last one.
/// All functionality is inherited from <see cref="BuddyFixtureBase{TOptions,TEntryPoint}"/>; this class only adds xUnit v3's
/// <see cref="IAsyncLifetime"/>. Use it with <c>IClassFixture&lt;BuddyFixture&lt;TOptions, Program&gt;&gt;</c> or derive from it to
/// override the lifecycle hooks.
/// </summary>
/// <typeparam name="TOptions">The options type (derived from <see cref="BuddyFixtureOptions{TEntryPoint}"/>) that configures the dependencies in its parameterless constructor.</typeparam>
/// <typeparam name="TEntryPoint">A type from the web app's assembly, usually its <c>Program</c> class.</typeparam>
/// <example>
/// <code>
/// public class MyOptions : BuddyFixtureOptions&lt;Program&gt;
/// {
///     public MyOptions() =&gt; InProcess = new InProcessOptions&lt;Program&gt;();
/// }
///
/// public class HomeTest(BuddyFixture&lt;MyOptions, Program&gt; fixture) : IClassFixture&lt;BuddyFixture&lt;MyOptions, Program&gt;&gt;
/// {
///     [Fact]
///     public async Task Can_Get_Home()
///     {
///         var response = await fixture.Client.GetAsync("/", TestContext.Current.CancellationToken);
///         response.EnsureSuccessStatusCode();
///     }
/// }
/// </code>
/// </example>
public class BuddyFixture<TOptions, TEntryPoint> : BuddyFixtureBase<TOptions, TEntryPoint>,
    IAsyncLifetime where TOptions : BuddyFixtureOptions<TEntryPoint>, new() where TEntryPoint : class
{
    /// <summary>
    /// Disposes all dependencies; see <see cref="BuddyFixtureBase{TOptions,TEntryPoint}.DisposeAsync"/>. Called by xUnit after the last test.
    /// </summary>
    /// <returns>A task that completes when everything has been disposed.</returns>
    public new async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
    }

    /// <summary>
    /// Starts all dependencies; see <see cref="BuddyFixtureBase{TOptions,TEntryPoint}.InitializeAsync"/>. Called by xUnit before the first test.
    /// </summary>
    /// <returns>A task that completes when all dependencies are ready.</returns>
    public new async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
    }
}