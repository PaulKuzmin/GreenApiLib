using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using GreenApiLib.Models;
using Newtonsoft.Json.Linq;

namespace GreenApiLib.Api
{
    /// <summary>
    /// Методы работы с очередью исходящих сообщений.
    /// Раздел Queues: https://green-api.com/en/docs/api/queues/
    /// </summary>
    public sealed class QueuesApi
    {
        private readonly GreenApiOptions _options;

        public QueuesApi(GreenApiOptions options)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
        }

        /// <summary>
        /// Очистить очередь сообщений на отправку.
        /// Docs: https://green-api.com/en/docs/api/queues/ClearMessagesQueue/
        /// </summary>
        public async Task<ClearMessagesQueueResponse> ClearMessagesQueueAsync()
        {
            using var req = new BaseRequest(_options);
            var resp = await req.SendAsync<ClearMessagesQueueResponse>(
                HttpVerb.Get,
                "{{host}}/waInstance{{idInstance}}/clearMessagesQueue/{{apiTokenInstance}}");
            return Ensure(resp);
        }

        /// <summary>
        /// Получить список сообщений, ожидающих отправки (первые 500).
        /// Docs: https://green-api.com/en/docs/api/queues/ShowMessagesQueue/
        /// </summary>
        public async Task<List<QueueItem>> ShowMessagesQueueAsync()
        {
            using var req = new BaseRequest(_options);

            // API возвращает массив верхнего уровня — просим сразу List<QueueItem>.
            var resp = await req.SendAsync<List<QueueItem>>(
                HttpVerb.Get,
                "{{host}}/waInstance{{idInstance}}/showMessagesQueue/{{apiTokenInstance}}");

            return Ensure(resp);
        }

        private static T Ensure<T>(Response<T> resp)
        {
            if (resp.IsSuccess) return resp.Data;
            var msg = resp.Error is JObject j ? j.ToString() : resp.Error?.ToString();
            throw new HttpRequestException($"Green API error (HTTP {resp.StatusCode}): {msg}");
        }
    }
}
