// The connector's code, on GetReply only (apiProperties.json,
// scriptOperations). Ask an agent and Send a message answer 202; their final
// output is the last poll's 200, which runs through this script, so they get
// the answer's text too.
public class Script : ScriptBase
{
    public override async Task<HttpResponseMessage> ExecuteAsync()
    {
        var request = this.Context.Request;
        // Uncompressed, so the answer below can be read: Casper's proxy
        // compresses what the caller accepts.
        request.Headers.AcceptEncoding.Clear();
        var response = await this.Context.SendAsync(request, this.CancellationToken).ConfigureAwait(false);

        // Still working. Casper's Location names its own address, which the
        // gateway doesn't rewrite on the code path, so the next poll would
        // skip the connector and its key: point it back through the gateway.
        if (response.StatusCode == HttpStatusCode.Accepted)
        {
            var location = response.Headers.Location;
            string prefix = request.Headers.TryGetValues("X-MS-APIM-Referrer-Prefix", out var values) ? values.FirstOrDefault() : null;
            if (location != null && location.IsAbsoluteUri && location.Host == request.RequestUri.Host && !string.IsNullOrEmpty(prefix))
            {
                response.Headers.Location = new Uri(prefix.TrimEnd('/') + location.PathAndQuery);
            }
            return response;
        }

        // Settled: the answer's text, for a flow to use without a loop.
        if (response.StatusCode == HttpStatusCode.OK && response.Content != null)
        {
            var reply = JObject.Parse(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
            // A reply that failed before the agent wrote anything has no
            // answer: "answer" is JSON's null then, a JValue, which has no
            // content to read.
            if (reply["answer"] is JObject answer && answer["content"] is JArray parts)
            {
                reply["text"] = string.Concat(parts
                    .OfType<JObject>()
                    .Where(part => (string)part["type"] == "text")
                    .Select(part => (string)part["text"]));
            }
            response.Content = CreateJsonContent(reply.ToString());
        }
        return response;
    }
}
