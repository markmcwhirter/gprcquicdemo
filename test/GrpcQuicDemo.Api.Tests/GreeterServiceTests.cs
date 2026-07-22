using GrpcQuicDemo.Api;
using Grpc.Core;
using Grpc.Core.Testing;
using Xunit;

namespace GrpcQuicDemo.Api.Tests;

public class GreeterServiceTests
{
    private static ServerCallContext CreateContext() => TestServerCallContext.Create(
        method: "SayHello",
        host: "localhost",
        deadline: DateTime.UtcNow.AddMinutes(1),
        requestHeaders: new Metadata(),
        cancellationToken: CancellationToken.None,
        peer: "test-peer",
        authContext: null!,
        contextPropagationToken: null,
        writeHeadersFunc: _ => Task.CompletedTask,
        writeOptionsGetter: () => new WriteOptions(),
        writeOptionsSetter: _ => { });

    [Fact]
    public async Task SayHello_WithName_ReturnsGreeting()
    {
        var service = new GreeterService();

        var reply = await service.SayHello(new HelloRequest { Name = "Mark" }, CreateContext());

        Assert.Equal("Hello, Mark!", reply.Message);
    }

    [Fact]
    public async Task SayHello_WithEmptyName_ThrowsInvalidArgumentRpcException()
    {
        var service = new GreeterService();

        var ex = await Assert.ThrowsAsync<RpcException>(
            () => service.SayHello(new HelloRequest { Name = "" }, CreateContext()));

        Assert.Equal(StatusCode.InvalidArgument, ex.StatusCode);
    }
}
