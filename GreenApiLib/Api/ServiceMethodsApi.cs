using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using GreenApiLib.Models;
using Newtonsoft.Json.Linq;

namespace GreenApiLib.Api;

/// <summary>
/// Сервисные методы (проверки, контакты, архивирование, удаление/редактирование сообщений и т.п.).
/// </summary>
public sealed class ServiceMethodsApi
{
    private readonly GreenApiOptions _options;

    public ServiceMethodsApi(GreenApiOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    /// Проверить наличие аккаунта WhatsApp на номере телефона.
    /// Docs: https://green-api.com/en/docs/api/service/CheckWhatsapp/
    /// </summary>
    public async Task<CheckWhatsappResponse> CheckWhatsappAsync(long phoneNumber)
    {
        var body = new CheckWhatsappRequest { PhoneNumber = phoneNumber };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<CheckWhatsappResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/checkWhatsapp/{{apiTokenInstance}}",
            payload: body);

        return Ensure(resp);
    }

    /// <summary>
    /// Получить аватар пользователя/группы.
    /// Docs: https://green-api.com/en/docs/api/service/GetAvatar/
    /// </summary>
    public async Task<GetAvatarResponse> GetAvatarAsync(string chatId)
    {
        var body = new GetAvatarRequest { ChatId = chatId };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<GetAvatarResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/getAvatar/{{apiTokenInstance}}",
            payload: body);

        return Ensure(resp);
    }

    /// <summary>
    /// Получить информацию о контакте.
    /// Docs: https://green-api.com/en/docs/api/service/GetContactInfo/
    /// </summary>
    public async Task<GetContactInfoResponse> GetContactInfoAsync(string chatId)
    {
        var body = new GetContactInfoRequest { ChatId = chatId };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<GetContactInfoResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/getContactInfo/{{apiTokenInstance}}",
            payload: body);

        return Ensure(resp);
    }

    /// <summary>
    /// Получить список контактов текущего аккаунта.
    /// Docs: https://green-api.com/en/docs/api/service/GetContacts/
    /// </summary>
    public async Task<List<ContactItem>> GetContactsAsync()
    {
        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<List<ContactItem>>(
            HttpVerb.Get,
            "{{host}}/waInstance{{idInstance}}/getContacts/{{apiTokenInstance}}");

        return Ensure(resp);
    }

    /// <summary>
    /// Архивировать чат.
    /// Docs: https://green-api.com/en/docs/api/service/ArchiveChat/
    /// </summary>
    public async Task<ArchiveChatResponse> ArchiveChatAsync(string chatId)
    {
        var body = new ArchiveChatRequest { ChatId = chatId };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<ArchiveChatResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/archiveChat/{{apiTokenInstance}}",
            payload: body);

        return Ensure(resp);
    }

    /// <summary>
    /// Разархивировать чат.
    /// Docs: https://green-api.com/en/docs/api/service/UnarchiveChat/
    /// </summary>
    public async Task<UnarchiveChatResponse> UnarchiveChatAsync(string chatId)
    {
        var body = new UnarchiveChatRequest { ChatId = chatId };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<UnarchiveChatResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/unarchiveChat/{{apiTokenInstance}}",
            payload: body);

        return Ensure(resp);
    }

    /// <summary>
    /// Удалить сообщение из чата.
    /// Docs: https://green-api.com/en/docs/api/service/DeleteMessage/
    /// </summary>
    public async Task<DeleteMessageResponse> DeleteMessageAsync(string chatId, string idMessage, bool onlySenderDelete = false)
    {
        var body = new DeleteMessageRequest
        {
            ChatId = chatId,
            IdMessage = idMessage,
            OnlySenderDelete = onlySenderDelete
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<DeleteMessageResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/deleteMessage/{{apiTokenInstance}}",
            payload: body);

        return Ensure(resp);
    }

    /// <summary>
    /// Отредактировать сообщение в чате.
    /// Docs: https://green-api.com/en/docs/api/service/EditMessage/
    /// </summary>
    public async Task<EditMessageResponse> EditMessageAsync(string chatId, string idMessage, string message)
    {
        var body = new EditMessageRequest
        {
            ChatId = chatId,
            IdMessage = idMessage,
            Message = message
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<EditMessageResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/editMessage/{{apiTokenInstance}}",
            payload: body);

        return Ensure(resp);
    }

    /// <summary>
    /// Настроить исчезающие сообщения в чате (0, 86400, 604800, 7776000 секунд).
    /// Docs: https://green-api.com/en/docs/api/service/SetDisappearingChat/
    /// </summary>
    public async Task<SetDisappearingChatResponse> SetDisappearingChatAsync(string chatId, int ephemeralExpiration)
    {
        var body = new SetDisappearingChatRequest
        {
            ChatId = chatId,
            EphemeralExpiration = ephemeralExpiration
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SetDisappearingChatResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/setDisappearingChat/{{apiTokenInstance}}",
            payload: body);

        return Ensure(resp);
    }

    /// <summary>
    /// Удобная перегрузка: задать исчезающие сообщения по преднастройке.
    /// </summary>
    public Task<SetDisappearingChatResponse> SetDisappearingChatAsync(string chatId, DisappearingPreset preset) =>
        SetDisappearingChatAsync(chatId, (int)preset);

    private static T Ensure<T>(Response<T> resp)
    {
        if (resp.IsSuccess) return resp.Data;
        var msg = resp.Error is JObject j ? j.ToString() : resp.Error?.ToString();
        throw new HttpRequestException($"Green API error (HTTP {resp.StatusCode}): {msg}");
    }
}
