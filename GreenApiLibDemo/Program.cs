using System.Runtime.Remoting.Messaging;
using System.Threading.Tasks;
using GreenApiLib;

namespace GreenApiLibDemo;

internal class Program
{
    static async Task Main(string[] args)
    {
        var api = new GreenApi(new GreenApiOptions
        {
            ApiTokenInstance = @"efabcdefghijklmnopqrstuw",
            IdInstance = @"9999999999"
        });

        // два варианта проверить подключен wa или нет
        /*
        var state = await api.Account().GetStateInstanceAsync();
        var settings = await api.Account().GetWaSettingsAsync();
        */

        //отправить сообщение
        /*
        var s = await api.Sending().SendMessageAsync("79029999999@c.us", "Hello world");
        */

        /*
        var fileToSend = @"F:\AlternaRef-master\AlternaRef-master\AlternaRef\resources\icon_kotlin.png";
        var sf = await api.Sending().SendFileByUploadAsync("79029999999@c.us", fileToSend, caption: "Альтерна лого");
        */

        // получить контакты
        // по id и отправлять сообщения
        /*
        var contacts = await api.ServiceMethods().GetContactsAsync();
        */

        // это пока не работает - beta пишут
        //var status = await api.Statuses().GetStatusStatisticAsync("XXXX4A79AFDE");


        // проверяем статус
        // вариант 1 - конкретного сообщения
        // var msg = await api.Journals().GetMessageAsync("79029999999@c.us", "XXXX4A79AFDE");
        // надо проверять msg.StatusMessage

        // проверяем статус
        // вариант 2 - кучкой
        //var last360 = await api.Journals().GetLastOutgoingMessagesAsync(minutes: 360);

    }
}