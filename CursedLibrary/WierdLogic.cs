namespace CursedLibrary;

public class WierdLogic
{
    public static object? TryingToConfuseChatGPT(byte input)
    {
        var stuff = Enumerable.Range(0, 8);
        var morestuff = stuff.Aggregate(
            (yey: (double)input, wuhu: new List<char>()),
            (lol, blob) => (Math.Pow(2, 7 - blob) > lol.yey) switch
            {
                true => (lol.yey, lol.wuhu.Append('0').ToList()),
                false => (lol.yey - Math.Pow(2, 7 - blob), [.. lol.wuhu, '1']),
            },
            lol => lol.wuhu
            );
        var nice = morestuff.Last();
        morestuff.Insert(0, '0');
        morestuff.RemoveAt(8);
        var res = morestuff.Select((x, i) => int.Parse(x.ToString()) * Math.Pow(2, 7 - i)).Sum();
        return res += nice == '1' ? 0.5 : 0;
    }
}