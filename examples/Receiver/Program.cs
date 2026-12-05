using System.Text;
using AWIroh.Endpoint;
using AWIroh.Endpoint.Presets;

byte[] alpn = Encoding.ASCII.GetBytes("awiroh/example/0");

using var endpoint = await Builder.New(new N0()).Alpns([alpn]).Bind();
await endpoint.Online();
Console.WriteLine($"endpoint id: {endpoint.Id()}");
Console.WriteLine("waiting for the sender...");

using var incoming = await endpoint.Accept() ?? throw new Exception("endpoint closed");
using var conn = await incoming.Await();
using var recv = await conn.AcceptUni();
var message = Encoding.UTF8.GetString(await recv.ReadToEnd(64 * 1024));
Console.WriteLine($"received: {message}");

conn.Close(VarInt.FromU32(0), "bye"u8);
await endpoint.Close();
