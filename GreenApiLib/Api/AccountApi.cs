using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using GreenApiLib.Models;
using Newtonsoft.Json.Linq;

namespace GreenApiLib.Api;

/// <summary>
/// Методы работы с аккаунтом (Account API).
/// </summary>
public class AccountApi
{
    private readonly GreenApiOptions _options;

    public AccountApi(GreenApiOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    /// Получить текущие настройки аккаунта.
    /// Docs: https://green-api.com/en/docs/api/account/GetSettings/
    /// </summary>
    public async Task<AccountSettings> GetSettingsAsync()
    {
        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<AccountSettings>(
            HttpVerb.Get,
            "{{host}}/waInstance{{idInstance}}/getSettings/{{apiTokenInstance}}");
        return Ensure(resp);
    }

    /// <summary>
    /// Установить настройки аккаунта (передавать только изменяемые поля).
    /// Docs: https://green-api.com/en/docs/api/account/SetSettings/
    /// </summary>
    public async Task<SetSettingsResponse> SetSettingsAsync(SetSettingsRequest body)
    {
        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SetSettingsResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/setSettings/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Получить состояние инстанса.
    /// Docs: https://green-api.com/en/docs/api/account/GetStateInstance/
    /// </summary>
    public async Task<StateInstanceResponse> GetStateInstanceAsync()
    {
        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<StateInstanceResponse>(
            HttpVerb.Get,
            "{{host}}/waInstance{{idInstance}}/getStateInstance/{{apiTokenInstance}}");
        return Ensure(resp);
    }

    /// <summary>
    /// Перезагрузить инстанс.
    /// Docs: https://green-api.com/en/docs/api/account/Reboot/
    /// </summary>
    public async Task<RebootResponse> RebootAsync()
    {
        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<RebootResponse>(
            HttpVerb.Get,
            "{{host}}/waInstance{{idInstance}}/reboot/{{apiTokenInstance}}");
        return Ensure(resp);
    }

    /// <summary>
    /// Разлогинить инстанс.
    /// Docs: https://green-api.com/en/docs/api/account/Logout/
    /// </summary>
    public async Task<LogoutResponse> LogoutAsync()
    {
        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<LogoutResponse>(
            HttpVerb.Get,
            "{{host}}/waInstance{{idInstance}}/logout/{{apiTokenInstance}}");
        return Ensure(resp);
    }

    /// <summary>
    /// Получить QR-код для авторизации (base64 в поле message при type=qrCode).
    /// Docs: https://green-api.com/en/docs/api/account/QR/
    /// </summary>
    public async Task<QrResponse> GetQrAsync()
    {
        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<QrResponse>(
            HttpVerb.Get,
            "{{host}}/waInstance{{idInstance}}/qr/{{apiTokenInstance}}");
        return Ensure(resp);
    }

    /// <summary>
    /// Запросить код авторизации по номеру телефона.
    /// Docs: https://green-api.com/en/docs/api/account/GetAuthorizationCode/
    /// </summary>
    public async Task<AuthorizationCodeResponse> GetAuthorizationCodeAsync(long phoneNumber)
    {
        var body = new AuthorizationCodeRequest { PhoneNumber = phoneNumber };
        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<AuthorizationCodeResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/getAuthorizationCode/{{apiTokenInstance}}",
            payload: body);
        return Ensure(resp);
    }

    /// <summary>
    /// Установить аватар аккаунта (multipart/form-data, поле "file").
    /// Docs: https://green-api.com/en/docs/api/account/SetProfilePicture/
    /// </summary>
    public async Task<SetProfilePictureResponse> SetProfilePictureAsync(string path, string mimeType = "image/jpeg")
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            throw new FileNotFoundException("Файл аватара не найден.", path);

        using var fs = File.OpenRead(path);
        using var fileContent = new StreamContent(fs);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(mimeType);

        using var mp = new MultipartFormDataContent();
        mp.Add(fileContent, "file", Path.GetFileName(path));

        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<SetProfilePictureResponse>(
            HttpVerb.Post,
            "{{host}}/waInstance{{idInstance}}/setProfilePicture/{{apiTokenInstance}}",
            payload: mp,
            isFiles: true);
        return Ensure(resp);
    }

    /// <summary>
    /// Получить текущие настройки/информацию WA-аккаунта.
    /// Docs: https://green-api.com/en/docs/api/account/GetWaSettings/
    /// </summary>
    public async Task<WaSettings> GetWaSettingsAsync()
    {
        using var req = new BaseRequest(_options);
        var resp = await req.SendAsync<WaSettings>(
            HttpVerb.Get,
            "{{host}}/waInstance{{idInstance}}/getWaSettings/{{apiTokenInstance}}");
        return Ensure(resp);
    }

    private static T Ensure<T>(Response<T> resp)
    {
        if (resp.IsSuccess) return resp.Data;
        var msg = resp.Error is JObject j ? j.ToString() : resp.Error?.ToString();
        throw new HttpRequestException($"Green API error (HTTP {resp.StatusCode}): {msg}");
    }
}
