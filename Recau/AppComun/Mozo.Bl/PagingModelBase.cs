using System.Collections;
using System.Text.Json.Serialization;

namespace Mozo.Model;
public class PagingModelBase<T> : IEnumerable<T>
{
    [JsonPropertyName("items")] public IEnumerable<T> items { get; set; }

    public IEnumerator<T> GetEnumerator()
    {
        var count = items.Count();
        for (var i = 0; i < count; i++)
            yield return items.ElementAt(i); // [i];
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

}