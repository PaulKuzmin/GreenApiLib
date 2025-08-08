using System;
using System.Net.Http;
using System.Threading.Tasks;
using GreenApiLib.Models;
using Newtonsoft.Json.Linq;

namespace GreenApiLib.Api;

/// <summary>
/// Методы получения файлов и работы с очередью входящих нотификаций (HTTP API).
/// </summary>
public sealed class ReceivingApi
{
    private readonly GreenApiOptions _options;

    public ReceivingApi(GreenApiOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    /// Скачать файл по chatId и idMessage.
    /// Файлы доступны ограниченно (обычно до 24 часов).
    /// Docs: https://green-api.com/en/docs/api/receiving/files/DownloadFile/
    /// </summary>
    public async Task<DownloadFileResponse> DownloadFileAsync(string chatId, string idMessage)
    {
        if (string.IsNullOrWhiteSpace(chatId))
            throw new ArgumentException("chatId не должен быть пустым.", nameof(chatId));
        if (string.IsNullOrWhiteSpace(idMessage))
            throw new ArgumentException("idMessage не должен быть пустым.", nameof(idMessage));

        var body = new DownloadFileRequest { ChatId = chatId, IdMessage = idMessage };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<DownloadFileResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/downloadFile/{{apiTokenInstance}}",
            payload: body);

        return Ensure(resp);
    }

    /// <summary>
    /// Получить одну входящую нотификацию из очереди.
    /// Метод ждёт до ~20 секунд; при отсутствии — возвращает пустой ответ (null).
    /// Документация описывает цикл: ReceiveNotification → обработка → DeleteNotification.
    /// Docs: https://green-api.com/en/docs/api/receiving/technology-http-api/ReceiveNotification/
    /// </summary>
    public async Task<ReceiveNotificationResponse> ReceiveNotificationAsync()
    {
        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<ReceiveNotificationResponse>(
            HttpVerb.Get,
            "{{host}}/waInstance{{idInstance}}/receiveNotification/{{apiTokenInstance}}");

        // API может вернуть 200 с пустым телом/ "null" в Raw — BaseRequest уже превращает это в default(T).
        return Ensure(resp);
    }

    /// <summary>
    /// Удалить нотификацию по её receiptId после обработки.
    /// Docs: https://green-api.com/en/docs/api/receiving/technology-http-api/DeleteNotification/
    /// </summary>
    public async Task<DeleteNotificationResponse> DeleteNotificationAsync(long receiptId)
    {
        if (receiptId <= 0)
            throw new ArgumentOutOfRangeException(nameof(receiptId), "receiptId должен быть > 0.");

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<DeleteNotificationResponse>(
            HttpVerb.Delete,
            "{{host}}/waInstance{{idInstance}}/deleteNotification/{{apiTokenInstance}}/" + receiptId);

        return Ensure(resp);
    }

    private static T Ensure<T>(Response<T> resp)
    {
        if (resp.IsSuccess) return resp.Data;
        var msg = resp.Error is JObject j ? j.ToString() : resp.Error?.ToString();
        throw new HttpRequestException($"Green API error (HTTP {resp.StatusCode}): {msg}");
    }
}
