using System.Net.Http.Headers;

namespace GreenApiLib.Models;

public sealed class Response<T>
{
    public bool IsSuccess { get; set; }
    public int StatusCode { get; set; }
    public object Error { get; set; }
    public T Data { get; set; }
    public string Raw { get; set; }
    public HttpResponseHeaders Headers { get; set; }
}