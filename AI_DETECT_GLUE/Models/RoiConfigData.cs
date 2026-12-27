using System.Collections.Generic;
using System.Runtime.Serialization;

namespace AI_DETECT_GLUE.Models
{
    [DataContract]
    public class NormalizedPoint
    {
        [DataMember(Name = "x")]
        public float X { get; set; }

        [DataMember(Name = "y")]
        public float Y { get; set; }
    }

    [DataContract]
    public class RoiConfigData
    {
        [DataMember(Name = "roi_left")]
        public List<NormalizedPoint> RoiLeft { get; set; } = new List<NormalizedPoint>();

        [DataMember(Name = "roi_machine")]
        public List<NormalizedPoint> RoiMachine { get; set; } = new List<NormalizedPoint>();

        [DataMember(Name = "roi_right")]
        public List<NormalizedPoint> RoiRight { get; set; } = new List<NormalizedPoint>();
    }
}
