using System;
using System.Net.Http;
using System.Threading.Tasks;
using GreenApiLib.Models;
using Newtonsoft.Json.Linq;

namespace GreenApiLib.Api;

/// <summary>
/// Методы пометок (marking): отметить чат/сообщения как прочитанные.
/// </summary>
public sealed class MarkingApi
{
    private readonly GreenApiOptions _options;

    public MarkingApi(GreenApiOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    /// Отметить сообщения в чате как прочитанные.
    /// Если <paramref name="idMessage"/> не указан, будут отмечены все непрочитанные сообщения в чате.
    /// Docs: https://green-api.com/en/docs/api/marks/ReadChat/
    /// </summary>
    /// <param name="chatId">Идентификатор чата (например, 79001234567@c.us)</param>
    /// <param name="idMessage">Опционально: id конкретного входящего сообщения</param>
    public async Task<ReadChatResponse> ReadChatAsync(string chatId, string idMessage = null)
    {
        if (string.IsNullOrWhiteSpace(chatId))
            throw new ArgumentException("chatId не должен быть пустым.", nameof(chatId));

        var body = new ReadChatRequest
        {
            ChatId = chatId,
            IdMessage = idMessage
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<ReadChatResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/readChat/{{apiTokenInstance}}",
            payload: body);

        return Ensure(resp);
    }

    private static T Ensure<T>(Response<T> resp)
    {
        if (resp.IsSuccess) return resp.Data;
        var msg = resp.Error is JObject j ? j.ToString() : resp.Error?.ToString();
        throw new HttpRequestException($"Green API error (HTTP {resp.StatusCode}): {msg}");
    }
}