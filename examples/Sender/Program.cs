using System.Text;
using AWIroh;
using AWIroh.Endpoint;
using AWIroh.Endpoint.Presets;

byte[] alpn = Encoding.ASCII.GetBytes("awiroh/example/0");

var receiver = PublicKey.Parse(args[0]);
var message = string.Join(' ', args[1..]);

using var endpoint = await Builder.New(new N0()).Bind();

using var conn = await endpoint.Connect(EndpointAddr.New(receiver), alpn);
using var send = await conn.OpenUni();
await send.WriteAll(Encoding.UTF8.GetBytes(message));
send.Finish();
Console.WriteLine($"sent: {message}");

await conn.Closed();
await endpoint.Close();
