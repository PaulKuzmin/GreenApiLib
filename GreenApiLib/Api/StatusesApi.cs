using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using GreenApiLib.Models;
using Newtonsoft.Json.Linq;

namespace GreenApiLib.Api;

/// <summary>
/// Методы для работы со статусами (статусами WhatsApp).
/// </summary>
public sealed class StatusesApi
{
    private readonly GreenApiOptions _options;

    public StatusesApi(GreenApiOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    /// Отправить текстовый статус.
    /// Docs: https://green-api.com/en/docs/api/statuses/SendTextStatus/
    /// </summary>
    public async Task<SendStatusResponse> SendTextStatusAsync(
        string message, string backgroundColor, string font, List<string> participants)
    {
        var body = new SendTextStatusRequest
        {
            Message = message,
            BackgroundColor = backgroundColor,
            Font = font,
            Participants = participants
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SendStatusResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/sendTextStatus/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Отправить голосовой статус (аудио по URL).
    /// Docs: https://green-api.com/en/docs/api/statuses/SendVoiceStatus/
    /// </summary>
    public async Task<SendStatusResponse> SendVoiceStatusAsync(
        string urlFile, string fileName, string backgroundColor, List<string> participants)
    {
        var body = new SendVoiceStatusRequest
        {
            UrlFile = urlFile,
            FileName = fileName,
            BackgroundColor = backgroundColor,
            Participants = participants
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SendStatusResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/sendVoiceStatus/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Отправить фото/видео статус (медиа по URL).
    /// Docs: https://green-api.com/en/docs/api/statuses/SendMediaStatus/
    /// </summary>
    public async Task<SendStatusResponse> SendMediaStatusAsync(
        string urlFile, string fileName, string caption, List<string> participants)
    {
        var body = new SendMediaStatusRequest
        {
            UrlFile = urlFile,
            FileName = fileName,
            Caption = caption,
            Participants = participants
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SendStatusResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/sendMediaStatus/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Получить входящие статусы инстанса за период (по умолчанию ~24 часа).
    /// Docs: https://green-api.com/en/docs/api/statuses/GetIncomingStatuses/
    /// </summary>
    public async Task<StatusListResponse> GetIncomingStatusesAsync(int? minutes = null)
    {
        object query = minutes.HasValue ? new { minutes } : null;

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<StatusListResponse>(
            HttpVerb.Get,
            "{{host}}/waInstance{{idInstance}}/getIncomingStatuses/{{apiTokenInstance}}",
            payload: query);
        return Ensure(resp);
    }

    /// <summary>
    /// Получить исходящие статусы аккаунта за период (по умолчанию ~24 часа).
    /// Docs: https://green-api.com/en/docs/api/statuses/GetOutgoingStatuses/
    /// </summary>
    public async Task<StatusListResponse> GetOutgoingStatusesAsync(int? minutes = null)
    {
        object query = minutes.HasValue ? new { minutes } : null;

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<StatusListResponse>(
            HttpVerb.Get,
            "{{host}}/waInstance{{idInstance}}/getOutgoingStatuses/{{apiTokenInstance}}",
            payload: query);
        return Ensure(resp);
    }

    /// <summary>
    /// Получить статистику по статусу (списки получателей: отправлено/доставлено/прочитано).
    /// Docs: https://green-api.com/en/docs/api/statuses/GetStatusStatistic/
    /// </summary>
    public async Task<StatusStatisticResponse> GetStatusStatisticAsync(string idMessage)
    {
        if (string.IsNullOrWhiteSpace(idMessage))
            throw new ArgumentException("idMessage не должен быть пустым.", nameof(idMessage));

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<StatusStatisticResponse>(
            HttpVerb.Get,
            "{{host}}/waInstance{{idInstance}}/getStatusStatistic/{{apiTokenInstance}}",
            payload: new { idMessage });
        return Ensure(resp);
    }

    private static T Ensure<T>(Response<T> resp)
    {
        if (resp.IsSuccess) return resp.Data;
        var msg = resp.Error is JObject j ? j.ToString() : resp.Error?.ToString();
        throw new HttpRequestException($"Green API error (HTTP {resp.StatusCode}): {msg}");
    }
}
