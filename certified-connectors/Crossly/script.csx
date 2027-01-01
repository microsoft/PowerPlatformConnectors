using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

/// <summary>
/// Webhook triggers. Crossly has one subscribe endpoint, POST /api/v1/webhooks { url, events }, so each trigger
/// is its own path in the definition (/v1/webhooks/triggers/{event}) and this script sends it to that endpoint
/// with the trigger's event. Crossly answers 201 with the subscription; the script adds the Location header the
/// platform calls DELETE on when the flow is turned off or deleted (DELETE /api/v1/webhooks/{id}), and drops the
/// signing secret from the response, which the platform has no use for.
/// Every other operation passes through unchanged.
/// </summary>
public class Script : ScriptBase
{
    private static readonly Dictionary<string, string> TriggerEvents = new Dictionary<string, string>
    {
        { "OnSaleDetected", "sale.detected" },
        { "OnOrderCreated", "order.created" },
        { "OnOfferReceived", "offer.received" },
    };

    public override async Task<HttpResponseMessage> ExecuteAsync()
    {
        string eventName;
        if (TriggerEvents.TryGetValue(this.OperationId(), out eventName))
        {
            return await this.SubscribeAsync(eventName).ConfigureAwait(false);
        }

        return await this.Context.SendAsync(this.Context.Request, this.CancellationToken).ConfigureAwait(false);
    }

    /// <summary>The operation ID. Some hosts pass it base64 encoded, so a value that is not an operation is decoded.</summary>
    private string OperationId()
    {
        var id = this.Context.OperationId;
        if (TriggerEvents.ContainsKey(id))
        {
            return id;
        }

        try
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(id));
        }
        catch (FormatException)
        {
            return id;
        }
    }

    private async Task<HttpResponseMessage> SubscribeAsync(string eventName)
    {
        var requestBody = await this.Context.Request.Content.ReadAsStringAsync().ConfigureAwait(false);
        var callbackUrl = (string)JObject.Parse(requestBody)["url"];
        if (string.IsNullOrEmpty(callbackUrl))
        {
            return new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = CreateJsonContent("{\"error\":\"The trigger has no callback URL.\"}"),
            };
        }

        var subscription = new JObject
        {
            ["url"] = callbackUrl,
            ["events"] = new JArray(eventName),
            ["name"] = "Connector trigger: " + eventName,
            ["description"] = "Created by the Crossly connector for a flow trigger. Turning the flow off deletes it.",
        };

        var original = this.Context.Request.RequestUri;
        var subscribeUri = new UriBuilder(original.Scheme, original.Host, original.IsDefaultPort ? -1 : original.Port, "/api/v1/webhooks").Uri;
        this.Context.Request.RequestUri = subscribeUri;
        this.Context.Request.Content = CreateJsonContent(subscription.ToString());

        var response = await this.Context.SendAsync(this.Context.Request, this.CancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            return response;
        }

        var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        var created = JObject.Parse(responseBody);
        // Crossly answers { ...webhook, secret }; some versions wrap it in { data }.
        var webhook = created["data"] as JObject ?? created;
        var id = (string)webhook["id"];
        webhook.Remove("secret");

        var result = new HttpResponseMessage(HttpStatusCode.Created)
        {
            Content = CreateJsonContent(webhook.ToString()),
        };
        if (!string.IsNullOrEmpty(id))
        {
            result.Headers.Location = new Uri(
                new UriBuilder(original.Scheme, original.Host, original.IsDefaultPort ? -1 : original.Port, "/api/v1/webhooks/" + Uri.EscapeDataString(id)).Uri.ToString());
        }

        return result;
    }
}
