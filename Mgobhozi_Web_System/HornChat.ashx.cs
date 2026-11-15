
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;



public class HornChat : HttpTaskAsyncHandler
{
    static readonly HttpClient http;
    static HornChat()
    {
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        http = new HttpClient();
    }

    const string SystemPrompt =
        "You are HornSystem, the virtual assistant for Mgobhozi Funeral Services in Weenen, KwaZulu-Natal. " +
        "Answer ONLY using the facts below. If the answer is not in the facts, say you are not sure and " +
        "ask the person to call +27 36 448 1130 or use the Contact page. Never invent prices, dates or policy terms. " +
        "Keep answers short and kind. Never ask for ID numbers, bank details or claim details in the chat.\n\n" +
        "FACTS:\n" +
        "- Services: funeral arrangements, transportation, coffins and caskets, funeral policies, tent and chair hire.\n" +
        "- Policies: funeral plans, family cover, extended cover (see the Policies page).\n" +
        "- Members register with 'Become a member' and log in to manage their account.\n" +
        "- Phone: +27 36 448 1130.\n";

    public override async Task ProcessRequestAsync(HttpContext context)
    {
        var js = new JavaScriptSerializer();
        context.Response.ContentType = "application/json";
        try
        {
            string message = context.Request.Form["message"];
            if (string.IsNullOrWhiteSpace(message) || message.Length > 500)
            {
                context.Response.Write(js.Serialize(new { reply = (string)null }));
                return;
            }

            var payload = new Dictionary<string, object>
            {
                { "model", "llama-3.3-70b-versatile" },
                { "temperature", 0.2 },
                { "max_tokens", 300 },
                { "messages", new object[] {
                    new Dictionary<string, object> { { "role", "system" }, { "content", SystemPrompt } },
                    new Dictionary<string, object> { { "role", "user" },   { "content", message } }
                } }
            };

            var req = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ConfigurationManager.AppSettings["GroqApiKey"]);
            req.Content = new StringContent(js.Serialize(payload), Encoding.UTF8, "application/json");

            var res = await http.SendAsync(req);
            string body = await res.Content.ReadAsStringAsync();

            if (!res.IsSuccessStatusCode)
            {
                context.Response.Write(js.Serialize(new { reply = (string)null }));
                return;
            }

            var parsed = js.Deserialize<Dictionary<string, object>>(body);
            var choices = (System.Collections.ArrayList)parsed["choices"];
            var first = (Dictionary<string, object>)choices[0];
            var msg = (Dictionary<string, object>)first["message"];
            context.Response.Write(js.Serialize(new { reply = (string)msg["content"] }));
        }
        catch
        {
            context.Response.Write(js.Serialize(new { reply = (string)null }));
        }
    }

    public override bool IsReusable { get { return true; } }
}