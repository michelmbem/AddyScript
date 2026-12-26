using System.Collections.Generic;
using System.Linq;


namespace AddyScript.Runtime.Frames;


/// <summary>
/// Represents a block related frame.
/// </summary>
/// <remarks>
/// Initializes an instance of BlockFrame.
/// </remarks>
/// <param name="items">The items to be registered to this frame</param>
public class BlockFrame(Dictionary<string, IFrameItem> items) : Frame
{
    private readonly Dictionary<string, IFrameItem> items = items;

    /// <summary>
    /// Initializes an instance of BlockFrame.
    /// </summary>
    public BlockFrame() : this([]) { }

    #region Overrides

    public override IEnumerable<string> GetNames() => items.Keys;

    public override IFrameItem GetItem(string name)
    {
        items.TryGetValue(name, out var item);
        return item;
    }

    public override void PutItem(string name, IFrameItem item)
    {
        items[name] = item;
    }

    public override bool UpdateItem(string name, IFrameItem item)
    {
        if (!items.ContainsKey(name)) return false;
        items[name] = item;
        return true;
    }

    #endregion

    /// <summary>
    /// Copies the items of another frame.
    /// </summary>
    /// <param name="otherFrame">The frame to copy</param>
    public void CopyItemsFrom(BlockFrame otherFrame)
    {
        foreach (var (name, value) in otherFrame.items.Where(pair => !items.ContainsKey(pair.Key)))
        {
            items[name] = value;
        }
    }
}
