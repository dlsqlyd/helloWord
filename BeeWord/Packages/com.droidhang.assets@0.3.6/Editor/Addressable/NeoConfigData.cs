namespace DH.Asset.Editor
{
    /***
     * "bundle_id": "com.dh.bpc.gp",
    "app_version": "1.0.1",
    "version_code": "11",
    "bundle_env": "0"
     */
    public sealed class NeoConfigData
    {
        public string bundle_id = "";
        public string app_version = "";
        public string version_code = "";
        public string bundle_env = "";

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(bundle_id) && !string.IsNullOrEmpty(app_version);
        }

        public override string ToString()
        {
            return
                $"bundle_id={bundle_id} , app_version={app_version} , version_code={version_code} , bundle_env={bundle_env}";
        }
    }
}