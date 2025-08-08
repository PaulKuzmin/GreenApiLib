using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using GreenApiLib.Models;
using Newtonsoft.Json.Linq;

namespace GreenApiLib.Api;

/// <summary>
/// Методы отправки сообщений/файлов.
/// </summary>
public sealed class SendingApi
{
    private readonly GreenApiOptions _options;

    public SendingApi(GreenApiOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    /// Отправить сообщение с кнопками.
    /// Docs: https://green-api.com/en/docs/api/sending/SendButtons/
    /// </summary>
    public async Task<SendMessageResponse> SendButtonsAsync(
        string chatId, string message, string footer,
        System.Collections.Generic.List<ButtonItem> buttons,
        string quotedMessageId = null, bool archiveChat = false)
    {
        var body = new SendButtonsRequest
        {
            ChatId = chatId,
            Message = message,
            Footer = footer,
            Buttons = buttons,
            QuotedMessageId = quotedMessageId,
            ArchiveChat = archiveChat
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SendMessageResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/sendButtons/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Отправить контакт (визитку).
    /// Docs: https://green-api.com/en/docs/api/sending/SendContact/
    /// </summary>
    public async Task<SendMessageResponse> SendContactAsync(
        string chatId, ContactCard contact, string quotedMessageId = null)
    {
        var body = new SendContactRequest
        {
            ChatId = chatId,
            Contact = contact,
            QuotedMessageId = quotedMessageId
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SendMessageResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/sendContact/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Отправить файл (multipart/form-data) из локального пути.
    /// Docs: https://green-api.com/en/docs/api/sending/SendFileByUpload/
    /// </summary>
    public async Task<SendMessageResponse> SendFileByUploadAsync(
        string chatId, string path, string fileName = null, string caption = null, string quotedMessageId = null)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            throw new FileNotFoundException("Файл не найден.", path);

        fileName ??= Path.GetFileName(path);

        using var fs = File.OpenRead(path);
        using var fileContent = new StreamContent(fs);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.MimeUtility.GetMimeMapping(path));

        using var mp = new MultipartFormDataContent();
        mp.Add(fileContent, "file", fileName);
        mp.Add(new StringContent(chatId ?? ""), "chatId");
        mp.Add(new StringContent(fileName), "fileName");
        if (!string.IsNullOrWhiteSpace(caption))
            mp.Add(new StringContent(caption), "caption");
        if (!string.IsNullOrWhiteSpace(quotedMessageId))
            mp.Add(new StringContent(quotedMessageId), "quotedMessageId");

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SendMessageResponse>(
            HttpVerb.Post,
            "{{media}}/waInstance{{idInstance}}/sendFileByUpload/{{apiTokenInstance}}",
            payload: mp,
            isFiles: true);
        return Ensure(resp);
    }

    /// <summary>
    /// Отправить файл по URL.
    /// Docs: https://green-api.com/en/docs/api/sending/SendFileByUrl/
    /// </summary>
    public async Task<SendMessageResponse> SendFileByUrlAsync(
        string chatId, string urlFile, string fileName = null, string caption = null,
        string quotedMessageId = null, bool archiveChat = false)
    {
        fileName ??= Path.GetFileName(new Uri(urlFile).AbsolutePath);

        var body = new SendFileByUrlRequest
        {
            ChatId = chatId,
            UrlFile = urlFile,
            FileName = fileName,
            Caption = caption,
            QuotedMessageId = quotedMessageId,
            ArchiveChat = archiveChat
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SendMessageResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/sendFileByUrl/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Отправить превью ссылки (OG: картинка/заголовок/описание подтянутся автоматически).
    /// Docs: https://green-api.com/en/docs/api/sending/SendLink/
    /// </summary>
    public async Task<SendMessageResponse> SendLinkAsync(string chatId, string urlLink, string quotedMessageId = null)
    {
        var body = new SendLinkRequest
        {
            ChatId = chatId,
            UrlLink = urlLink,
            QuotedMessageId = quotedMessageId
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SendMessageResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/sendLink/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Отправить list-message (интерактивный список).
    /// Docs: https://green-api.com/en/docs/api/sending/SendListMessage/
    /// </summary>
    public async Task<SendMessageResponse> SendListMessageAsync(
        string chatId, string message, System.Collections.Generic.List<ListSection> sections,
        string title = null, string footer = null, string buttonText = null,
        string quotedMessageId = null, bool archiveChat = false)
    {
        var body = new SendListMessageRequest
        {
            ChatId = chatId,
            Message = message,
            Sections = sections,
            Title = title,
            Footer = footer,
            ButtonText = buttonText,
            QuotedMessageId = quotedMessageId,
            ArchiveChat = archiveChat
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SendMessageResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/sendListMessage/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Отправить локацию.
    /// Docs: https://green-api.com/en/docs/api/sending/SendLocation/
    /// </summary>
    public async Task<SendMessageResponse> SendLocationAsync(
        string chatId, double latitude, double longitude,
        string nameLocation = null, string address = null, string quotedMessageId = null)
    {
        var body = new SendLocationRequest
        {
            ChatId = chatId,
            Latitude = latitude,
            Longitude = longitude,
            NameLocation = nameLocation,
            Address = address,
            QuotedMessageId = quotedMessageId
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SendMessageResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/sendLocation/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Отправить текстовое сообщение.
    /// Docs: https://green-api.com/en/docs/api/sending/SendMessage/
    /// </summary>
    public async Task<SendMessageResponse> SendMessageAsync(
        string chatId, string message, string quotedMessageId = null, bool archiveChat = false)
    {
        var body = new SendTextMessageRequest
        {
            ChatId = chatId,
            Message = message,
            QuotedMessageId = quotedMessageId,
            ArchiveChat = archiveChat ? true : null
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SendMessageResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/sendMessage/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Отправить шаблонные кнопки (url/call/quickReply).
    /// Docs: https://green-api.com/en/docs/api/sending/SendTemplateButtons/
    /// </summary>
    public async Task<SendMessageResponse> SendTemplateButtonsAsync(
        string chatId, string message, System.Collections.Generic.List<TemplateButton> templateButtons,
        string footer = null, string quotedMessageId = null, bool archiveChat = false)
    {
        var body = new SendTemplateButtonsRequest
        {
            ChatId = chatId,
            Message = message,
            TemplateButtons = templateButtons,
            Footer = footer,
            QuotedMessageId = quotedMessageId,
            ArchiveChat = archiveChat
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SendMessageResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/sendTemplateButtons/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Переслать сообщения из одного чата в другой.
    /// Docs: https://green-api.com/en/docs/api/sending/ForwardMessages/
    /// </summary>
    public async Task<SendMessageResponse> ForwardMessagesAsync(
        string chatId, string chatIdFrom, System.Collections.Generic.List<string> messageIds)
    {
        // По спецификации messages — массив объектов с id. Сконвертируем.
        var msgRefs = new System.Collections.Generic.List<object>(messageIds.Count);
        foreach (var id in messageIds)
            msgRefs.Add(new { id });

        var body = new
        {
            chatId,
            chatIdFrom,
            messages = msgRefs
        };

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SendMessageResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/forwardMessages/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Загрузить бинарный файл и получить ссылку (используется затем в SendFileByUrl).
    /// Docs: https://green-api.com/en/docs/api/sending/UploadFile/
    /// </summary>
    public async Task<UploadFileResponse> UploadFileAsync(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            throw new FileNotFoundException("Файл не найден.", path);

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<UploadFileResponse>(
            HttpVerb.PostBinary,
            "{{media}}/waInstance{{idInstance}}/uploadFile/{{apiTokenInstance}}",
            filePath: path);
        return Ensure(resp);
    }

    private static T Ensure<T>(Response<T> resp)
    {
        if (resp.IsSuccess) return resp.Data;
        var msg = resp.Error is JObject j ? j.ToString() : resp.Error?.ToString();
        throw new HttpRequestException($"Green API error (HTTP {resp.StatusCode}): {msg}");
    }
}
