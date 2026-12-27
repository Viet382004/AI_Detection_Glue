using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace AI_DETECT_GLUE.Services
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

    public static class RoiConfigService
    {
        public static string DefaultFilePath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "roi_config.json");

        public static RoiConfigData Load(string path = null)
        {
            string target = path ?? DefaultFilePath;
            if (!File.Exists(target))
            {
                return CreateDefault();
            }

            try
            {
                var serializer = new DataContractJsonSerializer(typeof(RoiConfigData));
                string json = File.ReadAllText(target, Encoding.UTF8).TrimStart('\uFEFF');
                using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
                {
                    var data = serializer.ReadObject(ms) as RoiConfigData;
                    return data ?? CreateDefault();
                }
            }
            catch
            {
                return CreateDefault();
            }
        }

        public static void Save(RoiConfigData data, string path = null)
        {
            string target = path ?? DefaultFilePath;
            var serializer = new DataContractJsonSerializer(typeof(RoiConfigData));
            using (var ms = new MemoryStream())
            {
                serializer.WriteObject(ms, data);
                File.WriteAllText(target, Encoding.UTF8.GetString(ms.ToArray()), new UTF8Encoding(false));
            }
        }

        public static List<Point> ToPixelPoints(List<NormalizedPoint> normPoints, int width, int height)
        {
            var result = new List<Point>();
            if (normPoints == null || width <= 0 || height <= 0) return result;
            foreach (var p in normPoints)
            {
                result.Add(new Point((int)Math.Round(p.X * width), (int)Math.Round(p.Y * height)));
            }
            return result;
        }

        public static List<NormalizedPoint> FromPixelPoints(List<Point> pixelPoints, int width, int height)
        {
            var result = new List<NormalizedPoint>();
            if (pixelPoints == null || width <= 0 || height <= 0) return result;
            foreach (var p in pixelPoints)
            {
                result.Add(new NormalizedPoint
                {
                    X = Math.Max(0f, Math.Min(1f, (float)p.X / width)),
                    Y = Math.Max(0f, Math.Min(1f, (float)p.Y / height))
                });
            }
            return result;
        }

        public static RoiConfigData CreateDefault()
        {
            return new RoiConfigData();
        }
    }
}
