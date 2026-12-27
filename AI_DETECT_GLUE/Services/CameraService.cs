using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace AI_DETECT_GLUE.Services
{
    public sealed class CameraService : IDisposable
    {
        private CancellationTokenSource _cts;
        private Task _captureTask;
        private VideoCapture _capture;

        public bool IsRunning => _captureTask != null && !_captureTask.IsCompleted;

        public event Action<Bitmap, double> FrameReceived;
        public event Action<string> CameraError;

        public void Start(string source, int targetFps = 30)
        {
            Stop();

            _cts = new CancellationTokenSource();
            var token = _cts.Token;
            int delayMs = Math.Max(1, 1000 / Math.Max(1, targetFps));

            _captureTask = Task.Run(() =>
            {
                try
                {
                    if (int.TryParse((source ?? "0").Trim(), out int camIndex))
                    {
                        _capture = new VideoCapture(camIndex, VideoCaptureAPIs.DSHOW);
                        if (!_capture.IsOpened())
                        {
                            _capture.Dispose();
                            _capture = new VideoCapture(camIndex);
                        }
                    }
                    else
                    {
                        _capture = new VideoCapture(source);
                    }

                    if (_capture == null || !_capture.IsOpened())
                    {
                        CameraError?.Invoke($"Không thể mở Camera ({source}). Kiểm tra lại kết nối hoặc Camera Source trong Settings.");
                        return;
                    }

                    using (var mat = new Mat())
                    {
                        var sw = Stopwatch.StartNew();
                        int frameCount = 0;
                        double fps = 0;

                        while (!token.IsCancellationRequested)
                        {
                            if (!_capture.Read(mat) || mat.Empty())
                            {
                                Thread.Sleep(30);
                                continue;
                            }

                            frameCount++;
                            if (sw.ElapsedMilliseconds >= 1000)
                            {
                                fps = frameCount * 1000.0 / sw.ElapsedMilliseconds;
                                frameCount = 0;
                                sw.Restart();
                            }

                            var bmp = BitmapConverter.ToBitmap(mat);
                            FrameReceived?.Invoke(bmp, fps);

                            Thread.Sleep(delayMs);
                        }
                    }
                }
                catch (Exception ex)
                {
                    CameraError?.Invoke($"Lỗi Camera: {ex.Message}");
                }
                finally
                {
                    _capture?.Release();
                    _capture?.Dispose();
                    _capture = null;
                }
            }, token);
        }

        public Bitmap CaptureSingleFrame(string source)
        {
            try
            {
                VideoCapture cap = null;
                try
                {
                    if (int.TryParse((source ?? "0").Trim(), out int camIndex))
                    {
                        cap = new VideoCapture(camIndex, VideoCaptureAPIs.DSHOW);
                        if (!cap.IsOpened())
                        {
                            cap.Dispose();
                            cap = new VideoCapture(camIndex);
                        }
                    }
                    else
                    {
                        cap = new VideoCapture(source);
                    }

                    if (cap == null || !cap.IsOpened()) return null;
                    using (var mat = new Mat())
                    {
                        // Đọc vài frame đầu để camera ổn định ánh sáng
                        for (int i = 0; i < 3; i++) cap.Read(mat);
                        if (mat.Empty()) return null;
                        return BitmapConverter.ToBitmap(mat);
                    }
                }
                finally
                {
                    cap?.Release();
                    cap?.Dispose();
                }
            }
            catch
            {
                return null;
            }
        }

        public void Stop()
        {
            if (_cts != null)
            {
                _cts.Cancel();
                try
                {
                    _captureTask?.Wait(1500);
                }
                catch
                {
                    // Ignore cancellation wait errors
                }
                _cts.Dispose();
                _cts = null;
            }
            _captureTask = null;
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
