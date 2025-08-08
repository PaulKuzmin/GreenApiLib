using GreenApiLib.Api;
using NLog;

namespace GreenApiLib;

public class GreenApi
{
    private readonly GreenApiOptions _options;

    public GreenApi(GreenApiOptions options)
    {
        _options = options;
        _options.Log ??= LogManager.CreateNullLogger();
    }

    /// <summary>
    /// Методы работы с аккаунтом (Account API).
    /// </summary>
    public AccountApi Account() => new(_options);

    /// <summary>
    /// Методы журналов (история/последние сообщения).
    /// </summary>
    public JournalsApi Journals() => new(_options);

    /// <summary>
    /// Методы пометок (marking): отметить чат/сообщения как прочитанные.
    /// </summary>
    public MarkingApi Marking() => new(_options);

    /// <summary>
    /// Методы работы с очередью исходящих сообщений.
    /// Раздел Queues: https://green-api.com/en/docs/api/queues/
    /// </summary>
    public QueuesApi Queues() => new(_options);

    /// <summary>
    /// Методы получения файлов и работы с очередью входящих нотификаций (HTTP API).
    /// </summary>
    public ReceivingApi Receiving() => new(_options);

    /// <summary>
    /// Методы отправки сообщений/файлов.
    /// </summary>
    public SendingApi Sending() => new(_options);

    /// <summary>
    /// Сервисные методы (проверки, контакты, архивирование, удаление/редактирование сообщений и т.п.).
    /// </summary>
    public ServiceMethodsApi ServiceMethods() => new(_options);

    /// <summary>
    /// Методы для работы со статусами (статусами WhatsApp).
    /// </summary>
    public StatusesApi Statuses() => new(_options);
}