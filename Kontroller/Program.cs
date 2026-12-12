using System.Net;
using Translator;

var handler = new TestHandler();
using var client = new HttpClient(handler);
var service = new TranslationService(client);
var tr = Language.All[0];
var en = Language.All[1];
Task<string> Translate(string text) => service.TranslateAsync(text, tr, en, CancellationToken.None);

await Reject(() => Translate("   "), "kelime");
await Reject(() => Translate(new string('ü', 251)), "500");
await Reject(() => service.TranslateAsync("test", tr, tr, default), "farklı");
Check(handler.Calls == 0, "Geçersiz girişler ağa çıkmadı");

handler.Reply = _ => Json("""{"responseStatus":"200","responseData":{"translatedText":"A &amp; B"}}""");
Check(await Translate(new string('ü', 250)) == "A & B", "500 bayt ve HTML karakterleri");
await Translate("a+b & ç?");
Check(handler.LastUri?.Query == "?q=a%2Bb%20%26%20%C3%A7%3F&langpair=tr%7Cen", "URL kodlaması");

handler.Reply = _ => Json("invalid");
await Reject(() => Translate("test"), "okunabilir");
handler.Reply = _ => Json("""{"responseStatus":200,"responseData":{}}""");
await Reject(() => Translate("test"), "okunabilir");
handler.Reply = _ => Json("""{"responseStatus":429,"quotaFinished":true}""");
await Reject(() => Translate("test"), "sınırına");
handler.Reply = _ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
await Reject(() => Translate("test"), "503");
handler.Reply = _ => throw new HttpRequestException();
await Reject(() => Translate("test"), "ulaşılamadı");
handler.Reply = _ => throw new TaskCanceledException();
await Reject(() => Translate("test"), "zaman aşımına");

using var source = new CancellationTokenSource();
handler.Reply = async token =>
{
    await Task.Delay(Timeout.Infinite, token);
    throw new InvalidOperationException();
};
var pending = service.TranslateAsync("merhaba", tr, en, source.Token);
Check(!pending.IsCompleted, "İstek beklerken çağıran çalışmaya devam ediyor");
source.Cancel();
try { await pending; throw new Exception("İstek iptal edilemedi."); }
catch (OperationCanceledException) { Console.WriteLine("Geçti · Kullanıcı iptali"); }

static Task<HttpResponseMessage> Json(string body) =>
    Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });

static async Task Reject(Func<Task<string>> work, string expected)
{
    try { await work(); }
    catch (TranslationException ex) when (ex.Message.Contains(expected))
    {
        Console.WriteLine("Geçti · " + ex.Message);
        return;
    }
    throw new Exception("Beklenen uyarı alınamadı: " + expected);
}

static void Check(bool condition, string test)
{
    if (!condition) throw new Exception(test);
    Console.WriteLine("Geçti · " + test);
}

internal sealed class TestHandler : HttpMessageHandler
{
    public int Calls { get; private set; }
    public Uri? LastUri { get; private set; }
    public Func<CancellationToken, Task<HttpResponseMessage>> Reply { get; set; } = _ => throw new Exception("Beklenmeyen istek");

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        Calls++;
        LastUri = request.RequestUri;
        return Reply(token);
    }
}
