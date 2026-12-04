public class Script : ScriptBase
{
    private const string ApiBase = "https://api.cleanedweb.com";
    private const int MaxWaitSeconds = 25;
    private const int TriggerPageSize = 100;
    private const int FirstCheckWindowMinutes = 15;

    public override async Task<HttpResponseMessage> ExecuteAsync()
    {
        this.AddBearerPrefix(this.Context.Request);
        switch (this.OperationId())
        {
            case "RunCatalogApi":
                return await this.RunCatalogApi().ConfigureAwait(false);
            case "GetEndpointContract":
                return await this.GetEndpointContract().ConfigureAwait(false);
            case "WhenARunFinishes":
                return await this.WhenARunFinishes().ConfigureAwait(false);
            default:
                return await this.Context.SendAsync(this.Context.Request, this.CancellationToken).ConfigureAwait(false);
        }
    }

    // In some regions the operation ID arrives base64 encoded.
    private string OperationId()
    {
        var id = this.Context.OperationId ?? string.Empty;
        string[] known = { "RunCatalogApi", "GetEndpointContract", "WhenARunFinishes", "GetRunRecords", "GetRun", "FindCatalogApis", "GetCatalogApi" };
        if (Array.IndexOf(known, id) >= 0) return id;
        try
        {
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(id));
            return Array.IndexOf(known, decoded) >= 0 ? decoded : id;
        }
        catch (FormatException)
        {
            return id;
        }
    }

    // The connection stores the bare key; the API expects "Bearer <key>".
    private void AddBearerPrefix(HttpRequestMessage request)
    {
        IEnumerable<string> values;
        if (!request.Headers.TryGetValues("Authorization", out values)) return;
        var key = values.FirstOrDefault() ?? string.Empty;
        if (key.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) return;
        request.Headers.Remove("Authorization");
        request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + key.Trim());
    }

    private async Task<HttpResponseMessage> RunCatalogApi()
    {
        var request = this.Context.Request;
        IEnumerable<string> keys;
        var idempotencyKey = request.Headers.TryGetValues("Idempotency-Key", out keys) ? (keys.FirstOrDefault() ?? string.Empty).Trim() : string.Empty;
        if (idempotencyKey.Length == 0)
        {
            idempotencyKey = "powerautomate-" + Guid.NewGuid().ToString("N");
            request.Headers.Remove("Idempotency-Key");
            request.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);
        }

        var raw = request.Content == null ? "{}" : await request.Content.ReadAsStringAsync().ConfigureAwait(false);
        var body = string.IsNullOrWhiteSpace(raw) ? new JObject() : JObject.Parse(raw);
        var input = body["input"] as JObject;
        if (input == null && body["input"] != null && body["input"].Type == JTokenType.String)
        {
            // Raw JSON typed into the Input field, for example from a Compose step.
            var typed = ((string)body["input"]).Trim();
            if (typed.StartsWith("{"))
            {
                try { input = JObject.Parse(typed); } catch (JsonReaderException) { input = null; }
            }
        }
        if (input == null) input = new JObject();
        body["input"] = DropEmpty(input);
        var wait = body.Value<int?>("wait_seconds") ?? MaxWaitSeconds;
        body["wait_seconds"] = Math.Max(0, Math.Min(wait, MaxWaitSeconds));
        var maxItems = body["max_items"];
        if (maxItems != null && (maxItems.Type == JTokenType.Null || (maxItems.Type == JTokenType.Integer && maxItems.Value<int>() <= 0)))
        {
            body.Remove("max_items");
        }
        request.Content = new StringContent(body.ToString(Newtonsoft.Json.Formatting.None), Encoding.UTF8, "application/json");

        var response = await this.Context.SendAsync(request, this.CancellationToken).ConfigureAwait(false);
        var status = (int)response.StatusCode;
        if (status != 200 && status != 202) return response;

        var text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        var data = string.IsNullOrWhiteSpace(text) ? new JObject() : JObject.Parse(text);
        var result = new JObject();
        if (status == 200)
        {
            var run = data["run"] as JObject ?? new JObject();
            var records = data["records"] as JArray ?? new JArray();
            result["finished"] = true;
            result["run_id"] = run["run_id"];
            result["status"] = run["status"] ?? "finished";
            result["stop_reason"] = run["stop_reason"];
            result["record_count"] = records.Count;
            result["records_charged"] = run["units_charged"];
            result["records"] = records;
        }
        else
        {
            // Still running: hand back the run ID and drop Location so the flow does not poll it.
            result["finished"] = false;
            result["run_id"] = data["run_id"];
            result["status"] = data["status"] ?? "running";
            result["stop_reason"] = data["stop_reason"];
            result["record_count"] = 0;
            result["records_charged"] = data["units_charged"];
            result["records"] = new JArray();
        }
        result["idempotency_key"] = idempotencyKey;
        return Json(HttpStatusCode.OK, result);
    }

    private async Task<HttpResponseMessage> GetEndpointContract()
    {
        var response = await this.Context.SendAsync(this.Context.Request, this.CancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode) return response;
        var text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        var contract = JObject.Parse(text);
        var result = new JObject();
        result["input"] = Simplify(contract["input_schema"], null, 0) ?? new JObject { ["type"] = "object", ["properties"] = new JObject() };
        result["record"] = Simplify(contract["output_schema"], null, 0) ?? new JObject { ["type"] = "object", ["properties"] = new JObject() };
        return Json(HttpStatusCode.OK, result);
    }

    private async Task<HttpResponseMessage> WhenARunFinishes()
    {
        var query = System.Web.HttpUtility.ParseQueryString(this.Context.Request.RequestUri.Query);
        var apiId = (query["api_id"] ?? string.Empty).Trim();
        var since = (query["since"] ?? string.Empty).Trim();

        var url = ApiBase + "/v1/runs?status=finished&sort=finished_at&limit=" + TriggerPageSize;
        var list = new HttpRequestMessage(HttpMethod.Get, url);
        IEnumerable<string> auth;
        if (this.Context.Request.Headers.TryGetValues("Authorization", out auth))
        {
            list.Headers.TryAddWithoutValidation("Authorization", auth.FirstOrDefault());
        }
        var response = await this.Context.SendAsync(list, this.CancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode) return response;

        var data = JObject.Parse(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
        var runs = data["runs"] as JArray ?? new JArray();
        DateTimeOffset newest = DateTimeOffset.MinValue;
        foreach (var run in runs)
        {
            var at = FinishedAt(run);
            if (at.HasValue && at.Value > newest) newest = at.Value;
        }

        var result = new JObject();
        var value = new JArray();
        DateTimeOffset sinceTime;
        if (!TryReadCursor(since, out sinceTime))
        {
            // No cursor: the first check after the flow is turned on or saved. Look back a short window
            // so a run that just finished still fires, without replaying older history.
            sinceTime = DateTimeOffset.UtcNow.AddMinutes(-FirstCheckWindowMinutes);
        }

        foreach (var run in runs)
        {
            var at = FinishedAt(run);
            if (!at.HasValue || at.Value <= sinceTime) continue;
            if (apiId.Length > 0 && !string.Equals((string)run["source_id"], apiId, StringComparison.Ordinal)) continue;
            value.Add(run);
        }
        var cursor = newest > sinceTime ? newest : sinceTime;
        // A plain number (Unix microseconds), so it travels in a URL unchanged.
        result["cursor"] = ((cursor.UtcTicks - UnixEpochTicks) / 10).ToString(System.Globalization.CultureInfo.InvariantCulture);
        result["value"] = value;
        // Polling protocol: the platform calls the Location next, so it carries the cursor.
        // 202 means nothing new; 200 fires the flow.
        var reply = Json(value.Count > 0 ? HttpStatusCode.OK : HttpStatusCode.Accepted, result);
        // The gateway's own address for this connection: a Location on the backend host would skip this code.
        IEnumerable<string> prefixes;
        var prefix = this.Context.Request.Headers.TryGetValues("X-MS-APIM-Referrer-Prefix", out prefixes) ? (prefixes.FirstOrDefault() ?? string.Empty).TrimEnd('/') : string.Empty;
        if (prefix.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            var next = prefix + "/v1/runs?since=" + Uri.EscapeDataString((string)result["cursor"]);
            if (apiId.Length > 0) next += "&api_id=" + Uri.EscapeDataString(apiId);
            reply.Headers.Location = new Uri(next);
        }
        reply.Headers.RetryAfter = new System.Net.Http.Headers.RetryConditionHeaderValue(TimeSpan.FromSeconds(60));
        return reply;
    }

    private const long UnixEpochTicks = 621355968000000000L;

    // Reads the saved cursor: Unix microseconds, or a date from older versions. A missing, unreadable or
    // future cursor counts as no state.
    private static bool TryReadCursor(string since, out DateTimeOffset value)
    {
        value = DateTimeOffset.MinValue;
        if (since.Length == 0) return false;
        long micros;
        if (long.TryParse(since, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out micros))
        {
            if (micros > (DateTimeOffset.MaxValue.UtcTicks - UnixEpochTicks) / 10) return false;
            value = new DateTimeOffset(UnixEpochTicks + micros * 10, TimeSpan.Zero);
        }
        else if (!DateTimeOffset.TryParse(since.Replace(' ', '+'), System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.AssumeUniversal, out value)
            && !DateTimeOffset.TryParse(since, System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.AssumeUniversal, out value))
        {
            return false;
        }
        return value <= DateTimeOffset.UtcNow.AddMinutes(1);
    }

    private static DateTimeOffset? FinishedAt(JToken run)
    {
        var raw = (string)run["finished_at"];
        DateTimeOffset at;
        if (raw != null && DateTimeOffset.TryParse(raw, out at)) return at;
        return null;
    }

    private static JObject DropEmpty(JObject input)
    {
        var clean = new JObject();
        foreach (var property in input.Properties())
        {
            var v = property.Value;
            if (v == null || v.Type == JTokenType.Null) continue;
            if (v.Type == JTokenType.String && ((string)v).Trim().Length == 0) continue;
            if (v.Type == JTokenType.Array && !((JArray)v).Any()) continue;
            clean[property.Name] = v;
        }
        return clean;
    }

    // Power Automate cannot render anyOf or nullable types, so keep one branch and the plain keywords.
    private static JObject Simplify(JToken token, string name, int depth)
    {
        var schema = token as JObject;
        if (schema == null || depth > 5) return null;

        var picked = PickBranch(schema);
        var type = TypeOf(picked);
        var result = new JObject();
        result["type"] = type;

        var title = (string)schema["title"] ?? (string)picked["title"];
        var summary = !string.IsNullOrWhiteSpace(title) ? title : (name == null ? null : Humanize(name));
        if (summary != null) result["x-ms-summary"] = summary;
        var description = (string)schema["description"] ?? (string)picked["description"];
        if (!string.IsNullOrWhiteSpace(description)) result["description"] = Trim(description, 500);

        var format = (string)picked["format"];
        if (format == "date-time" || format == "date" || format == "uri" || format == "email") result["format"] = format;

        if (type == "object")
        {
            var properties = new JObject();
            var source = picked["properties"] as JObject;
            if (source != null)
            {
                foreach (var property in source.Properties())
                {
                    var child = Simplify(property.Value, property.Name, depth + 1);
                    if (child != null) properties[property.Name] = child;
                }
            }
            result["properties"] = properties;
            var required = picked["required"] as JArray;
            if (required != null && required.Count > 0)
            {
                var kept = new JArray(required.Where(r => properties[(string)r] != null));
                if (kept.Count > 0) result["required"] = kept;
            }
        }
        else if (type == "array")
        {
            result["items"] = Simplify(picked["items"], null, depth + 1) ?? new JObject { ["type"] = "string" };
        }
        else
        {
            var choices = (picked["enum"] ?? schema["enum"]) as JArray;
            if (choices != null && choices.Count > 0 && choices.All(c => c.Type != JTokenType.Null)) result["enum"] = choices;
            var fallback = schema["default"] ?? picked["default"];
            if (fallback != null && fallback.Type != JTokenType.Null && fallback.Type != JTokenType.Array && fallback.Type != JTokenType.Object)
            {
                result["default"] = fallback;
            }
        }
        return result;
    }

    // From anyOf/oneOf, prefer the first non-null single value, else the first non-null list.
    private static JObject PickBranch(JObject schema)
    {
        var branches = (schema["anyOf"] ?? schema["oneOf"]) as JArray;
        if (branches == null) return schema;
        JObject list = null;
        foreach (var branch in branches.OfType<JObject>())
        {
            var t = TypeOf(branch);
            if (t == "null") continue;
            if (t == "array") { if (list == null) list = branch; continue; }
            return branch;
        }
        return list ?? schema;
    }

    private static string TypeOf(JObject schema)
    {
        var t = schema["type"];
        if (t == null) return schema["properties"] != null ? "object" : (schema["items"] != null ? "array" : "string");
        if (t.Type == JTokenType.Array)
        {
            var first = t.Values<string>().FirstOrDefault(x => x != "null");
            return first ?? "string";
        }
        return (string)t;
    }

    private static string Humanize(string name)
    {
        var words = name.Replace('-', '_').Split(new[] { '_' }, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(" ", words.Select(w => char.ToUpperInvariant(w[0]) + w.Substring(1)));
    }

    private static string Trim(string text, int max)
    {
        var clean = Regex.Replace(text, @"\s+", " ").Trim();
        return clean.Length <= max ? clean : clean.Substring(0, max - 3) + "...";
    }

    private static HttpResponseMessage Json(HttpStatusCode code, JToken body)
    {
        var response = new HttpResponseMessage(code);
        response.Content = new StringContent(body.ToString(Newtonsoft.Json.Formatting.None), Encoding.UTF8, "application/json");
        return response;
    }
}
