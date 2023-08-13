using CoreLibrary.Collections;
using CoreLibrary.Threads.Utility;

namespace DapperLibrary.Data.Helpers;

public class DataRowExtensionInstanceDictionaryHelper
{
    static DataRowExtensionInstanceDictionaryHelper()
    {
        Instance = new DataRowExtensionInstanceDictionaryHelper();
    }

    private DataRowExtensionInstanceDictionaryHelper()
    {
    }

    public IInstanceDictionary<string, string[]>? GetDataRowExtensionInstanceDictionary
    {
        get =>
            (IInstanceDictionary<string, string[]>?)ThreadProperty.Instance.GlobalData[
                "GetDataRowExtension_InstanceDictionary"];
        set => ThreadProperty.Instance.GlobalData["GetDataRowExtension_InstanceDictionary"] = value;
    }

    public static DataRowExtensionInstanceDictionaryHelper Instance { get; }
}