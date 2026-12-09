using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;

namespace App.E2E.Tests;

/// <summary>Builds the server image from the Dockerfile and keeps one container running for all e2e tests.</summary>
[SetUpFixture]
public class ServerContainerFixture
{
    private static IContainer? _container;

    public static string ServerUrl =>
        $"http://{_container!.Hostname}:{_container.GetMappedPublicPort(8080)}";

    [OneTimeSetUp]
    public async Task StartAsync()
    {
        var image = new ImageFromDockerfileBuilder()
            .WithContextDirectory(RepositoryRoot())
            .WithDockerfileDirectory(Path.Combine(RepositoryRoot(), "src", "App.Server"))
            .WithDockerfile("Dockerfile")
            .WithDeleteIfExists(false)
            .Build();
        await image.CreateAsync();

        _container = new ContainerBuilder(image)
            .WithPortBinding(8080, true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilMessageIsLogged("Now listening on"))
            .Build();
        await _container.StartAsync();
    }

    [OneTimeTearDown]
    public async Task StopAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
    }

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "App.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("App.slnx not found above the test output.");
    }
}
