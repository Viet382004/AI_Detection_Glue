using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using AI_DETECT_GLUE.Models;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace AI_DETECT_GLUE.Services
{
    public sealed class YoloInferenceService : IDisposable
    {
        private readonly string[] _classNames = { "hand", "model", "machine_door" };
        private readonly object _sync = new object();
        private InferenceSession _session;
        private int _inputWidth = 640;
        private int _inputHeight = 640;

        public bool IsLoaded { get; private set; }
        public string ErrorMessage { get; private set; }

        public void Load(string modelPath, string provider = "CPU")
        {
            DisposeSession();
            ErrorMessage = null;

            try
            {
                if (string.IsNullOrWhiteSpace(modelPath))
                    throw new ArgumentException("Chưa cấu hình đường dẫn model YOLO.");

                if (!System.IO.Path.IsPathRooted(modelPath))
                    modelPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, modelPath);

                if (!System.IO.File.Exists(modelPath))
                    throw new System.IO.FileNotFoundException("Không tìm thấy file model ONNX.", modelPath);

                var options = new SessionOptions();
                if (string.Equals(provider, "CUDA", StringComparison.OrdinalIgnoreCase))
                    options.AppendExecutionProvider_CUDA(0);

                _session = new InferenceSession(modelPath, options);

                var input = _session.InputMetadata.Values.FirstOrDefault();
                if (input != null)
                {
                    var dims = input.Dimensions;
                    if (dims != null && dims.Length >= 4)
                    {
                        if (dims[2] > 0) _inputHeight = dims[2];
                        if (dims[3] > 0) _inputWidth = dims[3];
                    }
                }

                IsLoaded = true;
            }
            catch (Exception ex)
            {
                IsLoaded = false;
                ErrorMessage = ex.Message;
                DisposeSession();
            }
        }

        public List<DetectionBox> Detect(Bitmap bitmap, float confidenceThreshold, float iouThreshold)
        {
            if (!IsLoaded || bitmap == null) return new List<DetectionBox>();

            lock (_sync)
            {
                try
                {
                    float scale = Math.Min((float)_inputWidth / bitmap.Width, (float)_inputHeight / bitmap.Height);
                    int resizedWidth = Math.Max(1, (int)Math.Round(bitmap.Width * scale));
                    int resizedHeight = Math.Max(1, (int)Math.Round(bitmap.Height * scale));
                    int padX = (_inputWidth - resizedWidth) / 2;
                    int padY = (_inputHeight - resizedHeight) / 2;

                    using (var letterbox = new Bitmap(_inputWidth, _inputHeight, PixelFormat.Format24bppRgb))
                    using (var g = Graphics.FromImage(letterbox))
                    {
                        g.Clear(Color.FromArgb(114, 114, 114));
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Bilinear;
                        g.DrawImage(bitmap, new Rectangle(padX, padY, resizedWidth, resizedHeight));

                        float[] inputData = BitmapToNchwRgb(letterbox);
                        var inputTensor = new DenseTensor<float>(inputData, new[] { 1, 3, _inputHeight, _inputWidth });
                        var inputName = _session.InputMetadata.Keys.First();

                        var inputs = new List<NamedOnnxValue>
                        {
                            NamedOnnxValue.CreateFromTensor(inputName, inputTensor)
                        };

                        using (var results = _session.Run(inputs))
                        {
                            var candidates = new List<DetectionBox>();
                            foreach (var result in results)
                            {
                                var tensor = result.AsTensor<float>();
                                ParseTensor(tensor, bitmap.Width, bitmap.Height,
                                    scale, padX, padY, confidenceThreshold, candidates);
                            }

                            return ApplyNms(candidates, iouThreshold);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ErrorMessage = ex.Message;
                    IsLoaded = false;
                    return new List<DetectionBox>();
                }
            }
        }

        private void ParseTensor(Tensor<float> tensor, int frameWidth, int frameHeight,
            float scale, int padX, int padY, float confidenceThreshold, List<DetectionBox> candidates)
        {
            var dims = tensor.Dimensions.ToArray();
            var data = tensor.ToArray();
            if (dims.Length != 3 || dims[0] != 1) return;

            int dimA = dims[1];
            int dimB = dims[2];

            if (dimB == 6)
            {
                for (int i = 0; i < dimA; i++)
                {
                    int offset = i * dimB;
                    float x1 = data[offset];
                    float y1 = data[offset + 1];
                    float x2 = data[offset + 2];
                    float y2 = data[offset + 3];
                    float confidence = data[offset + 4];
                    int classId = (int)data[offset + 5];
                    AddCandidate(candidates, x1, y1, x2, y2, confidence, classId,
                        frameWidth, frameHeight, scale, padX, padY, confidenceThreshold);
                }
                return;
            }

            if (dimA < dimB)
            {
                int attributeCount = dimA;
                int anchorCount = dimB;
                int classCount = Math.Max(0, attributeCount - 4);

                if (classCount == 1 && data.Length >= anchorCount * attributeCount)
                {
                    // Kept for one-class YOLO exports.
                }

                for (int anchor = 0; anchor < anchorCount; anchor++)
                {
                    float cx = data[0 * anchorCount + anchor];
                    float cy = data[1 * anchorCount + anchor];
                    float w = data[2 * anchorCount + anchor];
                    float h = data[3 * anchorCount + anchor];

                    int bestClass = -1;
                    float bestScore = 0f;
                    for (int cls = 0; cls < classCount && cls < _classNames.Length; cls++)
                    {
                        float score = data[(4 + cls) * anchorCount + anchor];
                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestClass = cls;
                        }
                    }

                    if (bestClass >= 0)
                        AddCandidate(candidates, cx - w / 2f, cy - h / 2f,
                            cx + w / 2f, cy + h / 2f, bestScore, bestClass,
                            frameWidth, frameHeight, scale, padX, padY, confidenceThreshold);
                }
                return;
            }

            int channelCount = dimB;
            int rowCount = dimA;
            int bestClassOffset = channelCount - _classNames.Length;
            if (bestClassOffset < 4) bestClassOffset = 4;

            for (int row = 0; row < rowCount; row++)
            {
                int offset = row * channelCount;
                float cx = data[offset];
                float cy = data[offset + 1];
                float w = data[offset + 2];
                float h = data[offset + 3];

                int bestClass = -1;
                float bestScore = 0f;
                for (int cls = 0; cls < _classNames.Length && (4 + cls) < channelCount; cls++)
                {
                    float score = data[offset + 4 + cls];
                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestClass = cls;
                    }
                }

                if (bestClass >= 0)
                    AddCandidate(candidates, cx - w / 2f, cy - h / 2f,
                        cx + w / 2f, cy + h / 2f, bestScore, bestClass,
                        frameWidth, frameHeight, scale, padX, padY, confidenceThreshold);
            }
        }

        private void AddCandidate(List<DetectionBox> candidates,
            float x1, float y1, float x2, float y2, float confidence, int classId,
            int frameWidth, int frameHeight, float scale, int padX, int padY,
            float confidenceThreshold)
        {
            if (confidence < confidenceThreshold || classId < 0 || classId >= _classNames.Length)
                return;

            x1 = (x1 - padX) / scale;
            x2 = (x2 - padX) / scale;
            y1 = (y1 - padY) / scale;
            y2 = (y2 - padY) / scale;

            float left = Math.Max(0f, Math.Min(frameWidth, Math.Min(x1, x2)));
            float top = Math.Max(0f, Math.Min(frameHeight, Math.Min(y1, y2)));
            float right = Math.Max(0f, Math.Min(frameWidth, Math.Max(x1, x2)));
            float bottom = Math.Max(0f, Math.Min(frameHeight, Math.Max(y1, y2)));

            if (right - left < 2f || bottom - top < 2f) return;

            candidates.Add(new DetectionBox
            {
                Label = _classNames[classId],
                Confidence = confidence,
                Bounds = RectangleF.FromLTRB(left, top, right, bottom)
            });
        }

        private static List<DetectionBox> ApplyNms(List<DetectionBox> detections, float iouThreshold)
        {
            var result = new List<DetectionBox>();

            foreach (var label in detections.Select(d => d.Label).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var remaining = detections
                    .Where(d => d.Label.Equals(label, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(d => d.Confidence)
                    .ToList();

                while (remaining.Count > 0)
                {
                    var selected = remaining[0];
                    result.Add(selected);
                    remaining.RemoveAt(0);

                    for (int i = remaining.Count - 1; i >= 0; i--)
                    {
                        if (CalculateIoU(selected.Bounds, remaining[i].Bounds) > iouThreshold)
                            remaining.RemoveAt(i);
                    }
                }
            }

            return result;
        }

        private static float CalculateIoU(RectangleF a, RectangleF b)
        {
            float left = Math.Max(a.Left, b.Left);
            float top = Math.Max(a.Top, b.Top);
            float right = Math.Min(a.Right, b.Right);
            float bottom = Math.Min(a.Bottom, b.Bottom);

            float intersection = Math.Max(0f, right - left) * Math.Max(0f, bottom - top);
            float union = a.Width * a.Height + b.Width * b.Height - intersection;
            return union <= 0f ? 0f : intersection / union;
        }

        private static float[] BitmapToNchwRgb(Bitmap bitmap)
        {
            int width = bitmap.Width;
            int height = bitmap.Height;
            var data = new float[3 * width * height];

            BitmapData bitmapData = bitmap.LockBits(
                new Rectangle(0, 0, width, height),
                ImageLockMode.ReadOnly,
                PixelFormat.Format24bppRgb);

            try
            {
                int stride = bitmapData.Stride;
                var pixels = new byte[stride * height];
                Marshal.Copy(bitmapData.Scan0, pixels, 0, pixels.Length);
                int planeSize = width * height;
                for (int y = 0; y < height; y++)
                {
                    int rowOffset = y * stride;
                    for (int x = 0; x < width; x++)
                    {
                        int pixel = rowOffset + x * 3;
                        int destination = y * width + x;
                        data[destination] = pixels[pixel + 2] / 255f;
                        data[planeSize + destination] = pixels[pixel + 1] / 255f;
                        data[2 * planeSize + destination] = pixels[pixel] / 255f;
                    }
                }
            }
            finally
            {
                bitmap.UnlockBits(bitmapData);
            }

            return data;
        }

        private void DisposeSession()
        {
            if (_session != null)
            {
                _session.Dispose();
                _session = null;
            }
        }

        public void Dispose()
        {
            DisposeSession();
        }
    }
}
