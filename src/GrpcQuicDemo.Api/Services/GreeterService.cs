using Grpc.Core;

namespace GrpcQuicDemo.Api;

public class GreeterService : Greeter.GreeterBase
{
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            // Rule 8: fail loudly on bad input instead of silently defaulting the name.
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Name must not be empty."));
        }

        return Task.FromResult(new HelloReply { Message = $"Hello, {request.Name}!" });
    }
}
