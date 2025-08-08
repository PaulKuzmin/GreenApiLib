using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using GreenApiLib.Models;
using Newtonsoft.Json.Linq;

namespace GreenApiLib.Api;

/// <summary>
/// Методы журналов (история/последние сообщения).
/// </summary>
public sealed class JournalsApi
{
    private readonly GreenApiOptions _options;

    public JournalsApi(GreenApiOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    /// Возвращает историю сообщений чата.
    /// Docs: https://green-api.com/en/docs/api/journals/GetChatHistory/
    /// </summary>
    /// <param name="chatId">Идентификатор чата (например, 7900xxxxxxx@c.us)</param>
    /// <param name="count">Количество сообщений (опционально)</param>
    public async Task<ChatHistoryResponse> GetChatHistoryAsync(string chatId, int? count = null)
    {
        var body = new ChatHistoryRequest { ChatId = chatId, Count = count };
        using var req = new BaseRequest(_options);

        var resp = await req.SendAsync<ChatHistoryResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/getChatHistory/{{apiTokenInstance}}",
            payload: body);

        return Ensure(resp);
    }

    /// <summary>
    /// Возвращает одно сообщение чата по id.
    /// Docs: https://green-api.com/en/docs/api/journals/GetMessage/
    /// </summary>
    /// <param name="chatId">Идентификатор чата</param>
    /// <param name="idMessage">Идентификатор сообщения</param>
    public async Task<JournalMessage> GetMessageAsync(string chatId, string idMessage)
    {
        var body = new GetMessageRequest { ChatId = chatId, IdMessage = idMessage };
        using var req = new BaseRequest(_options);

        var resp = await req.SendAsync<JournalMessage>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/getMessage/{{apiTokenInstance}}",
            payload: body);

        return Ensure(resp);
    }

    /// <summary>
    /// Возвращает последние входящие сообщения аккаунта за N минут.
    /// Сообщения хранятся на сервере ограниченное время.
    /// Docs: https://green-api.com/en/docs/api/journals/LastIncomingMessages/
    /// </summary>
    /// <param name="minutes">Интервал в минутах (опционально)</param>
    public async Task<List<JournalMessage>> GetLastIncomingMessagesAsync(int? minutes = null)
    {
        using var req = new BaseRequest(_options);
        object query = minutes.HasValue ? new { minutes } : null;

        var resp = await req.SendAsync<List<JournalMessage>>(
            HttpVerb.Get,
            "{{host}}/waInstance{{idInstance}}/lastIncomingMessages/{{apiTokenInstance}}",
            payload: query);

        return Ensure(resp);
    }

    /// <summary>
    /// Возвращает последние исходящие сообщения аккаунта за N минут.
    /// Исходящие сообщения хранятся на сервере 24 часа.
    /// Docs: https://green-api.com/en/docs/api/journals/LastOutgoingMessages/
    /// </summary>
    /// <param name="minutes">Интервал в минутах (опционально)</param>
    public async Task<List<JournalMessage>> GetLastOutgoingMessagesAsync(int? minutes = null)
    {
        using var req = new BaseRequest(_options);
        object query = minutes.HasValue ? new { minutes } : null;

        var resp = await req.SendAsync<List<JournalMessage>>(
            HttpVerb.Get,
            "{{host}}/waInstance{{idInstance}}/lastOutgoingMessages/{{apiTokenInstance}}",
            payload: query);

        return Ensure(resp);
    }

    private static T Ensure<T>(Response<T> resp)
    {
        if (resp.IsSuccess) return resp.Data;
        var msg = resp.Error is JObject j ? j.ToString() : resp.Error?.ToString();
        throw new HttpRequestException($"Green API error (HTTP {resp.StatusCode}): {msg}");
    }
}
