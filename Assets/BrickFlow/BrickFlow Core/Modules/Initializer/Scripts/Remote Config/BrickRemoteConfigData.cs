using Newtonsoft.Json;

namespace BrickFlow
{
    public abstract class BrickRemoteConfigData
    {
        [JsonIgnore]
        public abstract string Key { get; }

        [JsonIgnore]
        public virtual bool PrettyPrint { get; } = false;
    }
}
