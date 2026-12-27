using System;
using System.Collections.Generic;
using System.Drawing;
using AI_DETECT_GLUE.Models;

namespace AI_DETECT_GLUE.Helpers
{
    public static class RoiGeometryHelper
    {
        public static List<Point> ToPixelPoints(List<NormalizedPoint> normPoints, int width, int height)
        {
            var result = new List<Point>();
            if (normPoints == null || width <= 0 || height <= 0) return result;

            foreach (var p in normPoints)
            {
                result.Add(new Point(
                    (int)Math.Round(p.X * width),
                    (int)Math.Round(p.Y * height)));
            }
            return result;
        }

        public static NormalizedPoint ToNormalizedPoint(Point pixelPoint, int width, int height)
        {
            return new NormalizedPoint
            {
                X = Math.Max(0f, Math.Min(1f, (float)pixelPoint.X / Math.Max(1, width))),
                Y = Math.Max(0f, Math.Min(1f, (float)pixelPoint.Y / Math.Max(1, height)))
            };
        }

        public static bool IsPointInPolygon(PointF point, IList<PointF> polygon)
        {
            if (polygon == null || polygon.Count < 3) return false;

            bool inside = false;
            int j = polygon.Count - 1;
            for (int i = 0; i < polygon.Count; i++)
            {
                if (((polygon[i].Y > point.Y) != (polygon[j].Y > point.Y)) &&
                    (point.X < (polygon[j].X - polygon[i].X) * (point.Y - polygon[i].Y) / (polygon[j].Y - polygon[i].Y + 1e-6f) + polygon[i].X))
                {
                    inside = !inside;
                }
                j = i;
            }
            return inside;
        }

        public static void DrawPolygonRoi(
            Graphics g,
            string label,
            List<NormalizedPoint> normPts,
            int width,
            int height,
            Color color,
            bool isActive = false,
            int highlightIndex = -1,
            bool drawVertices = false)
        {
            var pts = ToPixelPoints(normPts, width, height);
            if (pts.Count == 0) return;

            float stroke = isActive ? 3f : 2f;
            int fillAlpha = isActive ? 45 : 28;

            using (var pen = new Pen(color, stroke))
            using (var fillBrush = new SolidBrush(Color.FromArgb(fillAlpha, color)))
            using (var textBrush = new SolidBrush(color))
            using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
            {
                if (pts.Count >= 3)
                {
                    g.FillPolygon(fillBrush, pts.ToArray());
                    g.DrawPolygon(pen, pts.ToArray());
                }
                else if (pts.Count == 2)
                {
                    g.DrawLine(pen, pts[0], pts[1]);
                }

                if (drawVertices)
                {
                    for (int i = 0; i < pts.Count; i++)
                    {
                        var p = pts[i];
                        bool highlight = isActive && i == highlightIndex;
                        int r = highlight ? 6 : 4;
                        g.FillEllipse(textBrush, p.X - r, p.Y - r, r * 2, r * 2);
                        if (highlight)
                        {
                            g.DrawEllipse(Pens.White, p.X - r - 1, p.Y - r - 1, (r + 1) * 2, (r + 1) * 2);
                        }
                    }
                }

                if (pts.Count >= 2 || drawVertices)
                {
                    g.DrawString(label, font, textBrush, pts[0].X + 4, Math.Max(4, pts[0].Y - 20));
                }
            }
        }
    }
}
