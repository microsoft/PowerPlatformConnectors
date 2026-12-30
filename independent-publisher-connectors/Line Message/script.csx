public class Script : ScriptBase
{
    public override async Task<HttpResponseMessage> ExecuteAsync()
    {
        // Users often paste the channel access token without the "Bearer " prefix,
        // which LINE rejects with 401. Add the prefix when it is missing.
        var request = this.Context.Request;
        if (request.Headers.TryGetValues("Authorization", out var values))
        {
            var token = values.FirstOrDefault()?.Trim() ?? string.Empty;
            if (token.Length > 0 && !token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                request.Headers.Remove("Authorization");
                request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + token);
            }
        }

        return await this.Context.SendAsync(request, this.CancellationToken).ConfigureAwait(false);
    }
}
