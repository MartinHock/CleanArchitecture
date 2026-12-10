using System.Buffers;
using Shouldly;
using StreamJsonRpc;
using StreamJsonRpc.Protocol;

namespace Clean.Architecture.AspireTests;

public class AspireTests
{
    [Fact]
    public void MessagePackFormatterRoundTripsRpcNotification()
    {
        var formatter = new MessagePackFormatter();
        var request = new JsonRpcRequest
        {
            Method = "ping",
            Arguments = new object[] { "aspire" }
        };
        var buffer = new ArrayBufferWriter<byte>();

        formatter.Serialize(buffer, request);
        var decoded = formatter.Deserialize(new ReadOnlySequence<byte>(buffer.WrittenMemory))
            .ShouldBeAssignableTo<JsonRpcRequest>();

        decoded.Method.ShouldBe("ping");
        decoded.ArgumentCount.ShouldBe(1);
        decoded.TryGetArgumentByNameOrIndex(null, 0, typeof(string), out var argument)
            .ShouldBeTrue();
        argument.ShouldBe("aspire");
    }
}
