// Verdo connector script. One job: the trigger's subscribe call.
//
// Power Automate deletes a webhook trigger's subscription by calling DELETE on the URL in the
// Location header of a 201 subscribe response. Verdo's subscribe endpoint does not return a
// Location header, so this script adds it (pointing at /api/v1/webhooks/{subscriptionId}) and returns 201.
// It also drops the signing secret from the response: the flow cannot use it, and it
// should not sit in the trigger's run history. Every other operation passes through unchanged.
public class Script : ScriptBase
{
    public override async Task<HttpResponseMessage> ExecuteAsync()
    {
        var response = await this.Context.SendAsync(this.Context.Request, this.CancellationToken).ConfigureAwait(false);
        if (this.Context.OperationId != "OnDecisionSettled" || !response.IsSuccessStatusCode)
        {
            return response;
        }

        var body = JObject.Parse(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
        var subscriptionId = (string)body["subscription_id"];
        if (string.IsNullOrEmpty(subscriptionId))
        {
            return response;
        }
        body.Remove("signing_secret");

        var created = new HttpResponseMessage(HttpStatusCode.Created);
        created.Content = CreateJsonContent(body.ToString());
        created.Headers.Location = new Uri(this.Context.Request.RequestUri, "/api/v1/webhooks/" + Uri.EscapeDataString(subscriptionId));
        return created;
    }
}
