using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GreenApiLib.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NLog;

namespace GreenApiLib.Api;

internal enum HttpVerb
{
    Get,
    Post,
    Put,
    Delete,
    PostBinary
}

internal sealed class BaseRequest : IDisposable
{
    private readonly HttpClient _http;
    private readonly bool _disposeClient;
    private readonly Logger _log;

    public GreenApiOptions Options { get; }
    public JsonSerializerSettings JsonSettings { get; }

    public Dictionary<string, string> DefaultHeaders { get; } = new();

    public BaseRequest(
        GreenApiOptions options,
        HttpClient httpClient = null,
        JsonSerializerSettings jsonSettings = null)
    {
        Options = options ?? throw new ArgumentNullException(nameof(options));
        if (string.IsNullOrWhiteSpace(options.Host))
            throw new ArgumentException("Host is required.", nameof(options));
        if (string.IsNullOrWhiteSpace(options.IdInstance))
            throw new ArgumentException("IdInstance is required.", nameof(options));
        if (string.IsNullOrWhiteSpace(options.ApiTokenInstance))
            throw new ArgumentException("ApiTokenInstance is required.", nameof(options));

        _log = options.Log ?? LogManager.CreateNullLogger();

        _http = httpClient ?? new HttpClient();
        _disposeClient = httpClient == null;

        // разумные значения по умолчанию
        _http.Timeout = TimeSpan.FromSeconds(Options.Timeout);

        JsonSettings = jsonSettings ?? new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        DefaultHeaders["Accept"] = "application/json";
        DefaultHeaders["User-Agent"] = $"GreenApiLib/{typeof(BaseRequest).Assembly.GetName().Version}";
    }

    public void Dispose()
    {
        if (_disposeClient) _http.Dispose();
    }

    // Удобная перегрузка для JSON-тел
    public Task<Response<TResponse>> SendAsync<TRequest, TResponse>(
        HttpVerb verb,
        string urlTemplate,
        TRequest payload = default,
        bool isFiles = false,
        string mimeType = null,
        string filePath = null,
        Dictionary<string, string> headers = null,
        CancellationToken ct = default) =>
        SendCoreAsync<TResponse>(verb, urlTemplate, payload, isFiles, mimeType, filePath, headers, ct);

    public Task<Response<TResponse>> SendAsync<TResponse>(
        HttpVerb verb,
        string urlTemplate,
        object payload = null,
        bool isFiles = false,
        string mimeType = null,
        string filePath = null,
        Dictionary<string, string> headers = null,
        CancellationToken ct = default) =>
        SendCoreAsync<TResponse>(verb, urlTemplate, payload, isFiles, mimeType, filePath, headers, ct);

    private async Task<Response<TResponse>> SendCoreAsync<TResponse>(
        HttpVerb verb,
        string urlTemplate,
        object payload,
        bool isFiles,
        string mimeType,
        string filePath,
        Dictionary<string, string> headers,
        CancellationToken ct)
    {
        var respModel = new Response<TResponse>();

        try
        {
            var url = ApplyPlaceholders(urlTemplate ?? string.Empty);

            // Сборка контента
            HttpContent content = null;

            switch (verb)
            {
                case HttpVerb.PostBinary:
                    {
                        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                            throw new FileNotFoundException("File for PostBinary was not found.", filePath);

                        Stream binaryStream = File.OpenRead(filePath);
                        content = new StreamContent(binaryStream);
                        content.Headers.ContentType =
                            new MediaTypeHeaderValue(mimeType ?? MimeMapping.MimeUtility.GetMimeMapping(filePath));
                        content.Headers.Add("GA-Filename", Path.GetFileName(filePath));
                        break;
                    }
                case HttpVerb.Post:
                case HttpVerb.Put:
                case HttpVerb.Delete:
                    {
                        if (payload != null)
                        {
                            if (!isFiles)
                            {
                                var json = JsonConvert.SerializeObject(payload, JsonSettings);
                                content = new StringContent(json, Encoding.UTF8, "application/json");
                            }
                            else
                            {
                                content = CreateFileContent(payload, mimeType);
                            }
                        }

                        break;
                    }
                case HttpVerb.Get:
                default:
                    {
                        // GET с query string
                        if (payload != null)
                        {
                            var qs = BuildQueryString(payload);
                            if (!string.IsNullOrEmpty(qs))
                                url = url + (url.Contains("?") ? "&" : "?") + qs;
                        }

                        break;
                    }
            }

            using var req = new HttpRequestMessage(ToHttpMethod(verb), url)
            {
                Content = verb is HttpVerb.Get ? null : content
            };

            // Глобальные заголовки
            ApplyHeaders(req, DefaultHeaders);
            // Локальные заголовки
            if (headers?.Count > 0) ApplyHeaders(req, headers);

            _log.Debug("HTTP {method} {url}", req.Method, url);

            using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct)
                .ConfigureAwait(false);

            respModel.StatusCode = (int)resp.StatusCode;
            respModel.Headers = resp.Headers;

            var body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
            respModel.Raw = body;

            // Поведение как в PHP: строка "null" → null
            if (body == @"[]" || string.Equals(body, "null", StringComparison.OrdinalIgnoreCase))
            {
                respModel.IsSuccess = resp.IsSuccessStatusCode;
                respModel.Data = default;
                return respModel;
            }

            // Пытаемся распарсить JSON
            JToken parsed = null;
            try
            {
                parsed = string.IsNullOrWhiteSpace(body) ? null : JToken.Parse(body);
            }
            catch
            {
                /* не JSON — оставим в Raw и, для string, вернём тело */
            }

            if (resp.IsSuccessStatusCode)
            {
                respModel.IsSuccess = true;

                if (typeof(TResponse) == typeof(string))
                {
                    respModel.Data = (TResponse)(object)body;
                    return respModel;
                }

                if (parsed == null || parsed.Type == JTokenType.Null)
                {
                    respModel.Data = default;
                    return respModel;
                }

                respModel.Data = parsed.ToObject<TResponse>(JsonSerializer.Create(JsonSettings));
                return respModel;
            }

            // Ошибка
            respModel.IsSuccess = false;
            respModel.Error = parsed ?? (object)body;
            return respModel;
        }
        catch (Exception ex)
        {
            _log.Error(ex, "Request failed");
            respModel.IsSuccess = false;
            respModel.StatusCode = 0;
            respModel.Error = ex.Message;
            return respModel;
        }
    }

    private string ApplyPlaceholders(string url) =>
        url.Replace("{{host}}", Options.Host)
            .Replace("{{media}}", Options.Media ?? Options.Host)
            .Replace("{{idInstance}}", Options.IdInstance)
            .Replace("{{apiTokenInstance}}", Options.ApiTokenInstance);

    private static HttpMethod ToHttpMethod(HttpVerb v) => v switch
    {
        HttpVerb.Get => HttpMethod.Get,
        HttpVerb.Post => HttpMethod.Post,
        HttpVerb.Put => HttpMethod.Put,
        HttpVerb.Delete => HttpMethod.Delete,
        HttpVerb.PostBinary => HttpMethod.Post, // спец.кейс
        _ => HttpMethod.Get
    };

    private static void ApplyHeaders(HttpRequestMessage req, Dictionary<string, string> headers)
    {
        foreach (var kv in headers)
        {
            // Content headers должны идти в Content
            if (kv.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
            {
                if (req.Content != null)
                    req.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(kv.Value);
            }
            else
            {
                if (!req.Headers.TryAddWithoutValidation(kv.Key, kv.Value))
                    req.Content?.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
            }
        }
    }

    private static HttpContent CreateFileContent(object payload, string mimeType)
    {
        switch (payload)
        {
            case HttpContent hc:
                if (!string.IsNullOrEmpty(mimeType))
                    hc.Headers.ContentType = new MediaTypeHeaderValue(mimeType);
                return hc;

            case byte[] bytes:
                var ba = new ByteArrayContent(bytes);
                ba.Headers.ContentType = new MediaTypeHeaderValue(mimeType ?? "application/octet-stream");
                return ba;

            case IDictionary<string, string> kv:
                var form = new FormUrlEncodedContent(kv);
                if (!string.IsNullOrEmpty(mimeType))
                    form.Headers.ContentType = new MediaTypeHeaderValue(mimeType);
                return form;

            case IDictionary<string, object> parts:
                {
                    var mp = new MultipartFormDataContent();
                    foreach (var p in parts)
                    {
                        switch (p.Value)
                        {
                            case null:
                                continue;
                            case byte[] b:
                                mp.Add(new ByteArrayContent(b), p.Key, p.Key);
                                break;
                            case Stream s:
                                mp.Add(new StreamContent(s), p.Key, p.Key);
                                break;
                            default:
                                mp.Add(new StringContent(Convert.ToString(p.Value, CultureInfo.InvariantCulture) ?? ""),
                                    p.Key);
                                break;
                        }
                    }

                    if (!string.IsNullOrEmpty(mimeType))
                        mp.Headers.ContentType = new MediaTypeHeaderValue(mimeType);
                    return mp;
                }

            default:
                {
                    // Фолбэк — JSON внутри multipart
                    var mp = new MultipartFormDataContent();
                    var json = JsonConvert.SerializeObject(payload, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    });
                    mp.Add(new StringContent(json, Encoding.UTF8, "application/json"), "json");
                    if (!string.IsNullOrEmpty(mimeType))
                        mp.Headers.ContentType = new MediaTypeHeaderValue(mimeType);
                    return mp;
                }
        }
    }

    private static string BuildQueryString(object obj)
    {
        if (obj == null) return string.Empty;

        var token = obj as JToken ?? JToken.FromObject(obj);
        var pairs = new List<KeyValuePair<string, string>>();

        void Walk(string prefix, JToken t)
        {
            switch (t.Type)
            {
                case JTokenType.Object:
                    foreach (var p in (JObject)t)
                        Walk(string.IsNullOrEmpty(prefix) ? p.Key : $"{prefix}.{p.Key}", p.Value);
                    break;

                case JTokenType.Array:
                    foreach (var v in (JArray)t) Walk(prefix, v); // повтор ключей
                    break;

                case JTokenType.Undefined:
                case JTokenType.Null:
                    break;

                default:
                    var val = (t as JValue)?.Value;
                    if (val == null) return;
                    pairs.Add(new KeyValuePair<string, string>(prefix, FormatValue(val)));
                    break;
            }
        }

        Walk("", token);

        var sb = new StringBuilder();
        for (int i = 0; i < pairs.Count; i++)
        {
            if (i > 0) sb.Append('&');
            sb.Append(Uri.EscapeDataString(pairs[i].Key));
            sb.Append('=');
            sb.Append(Uri.EscapeDataString(pairs[i].Value ?? string.Empty));
        }

        return sb.ToString();
    }

    private static string FormatValue(object v) => v switch
    {
        bool b => b ? "true" : "false",
        DateTime dt => dt.ToString("o", CultureInfo.InvariantCulture),
        DateTimeOffset dto => dto.ToString("o", CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => v.ToString()
    };
}