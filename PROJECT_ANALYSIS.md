# Phân tích Hệ thống Giám sát Công đoạn OP1 (OP1 AI Inspection System – Glue & UV Process Monitoring)

Tài liệu này phân tích mục tiêu, kiến trúc, luồng xử lý, các điểm rủi ro kỹ thuật và các hạng mục cần chốt trước khi bắt tay vào lập trình dựa trên định hướng dự án đã thống nhất.

---

## 1. Bản chất bài toán & Giá trị cốt lõi

Hệ thống giải quyết bài toán kiểm soát tuân thủ quy trình tại công đoạn OP1 (phủ keo & xử lý UV trước khi chuyển sang lắp Light Guide) bằng cách **kết hợp chéo 2 nguồn bằng chứng độc lập**:

1. **Thị giác máy tính (CV – 1 Camera):** Theo dõi đường đi vật lý của `model` qua các vùng ROI để biết:
   - Chu trình bắt đầu khi nào (`T_Start`) và kết thúc khi nào (`T_End`).
   - `model` có thực sự được đưa vào khu vực cửa máy phủ keo/UV (`ROI_MACHINE`) hay đi thẳng sang Light Guide.
2. **Dữ liệu thiết bị (IoT – SQL Server bảng `LINE_4`):** Xác nhận máy UV có thực sự chạy / hoàn thành chu trình xử lý hay không.

**Điểm mạnh của phương pháp:** Không suy đoán dựa trên hành vi tay của OP hay thao tác nhấn nút (dễ bị đánh lừa hoặc nhận diện sai khi bị che khuất), mà dựa trên **trạng thái vị trí của sản phẩm** kết hợp với **tín hiệu hoàn thành từ máy**. Nguyên tắc **"chỉ kết luận NG khi có đủ bằng chứng"** (nếu thiếu dữ liệu thì trả về `UNKNOWN`) giúp giảm thiểu cảnh báo giả (False Alarm) trong dây chuyền sản xuất.

---

## 2. Phân tích từng thành phần kỹ thuật

### 2.1. Hệ thống Camera (1 Camera)
* **Camera Overview (Góc nghiêng ~60°):**
  * Quan sát toàn cảnh: `ROI_LEFT` (lấy model) → `ROI_MACHINE` (cửa máy) → `ROI_RIGHT` (chuyển sang Light Guide).
  * **Lưu ý kỹ thuật:** Do đặt nghiêng ~60°, hình ảnh bị biến dạng phối cảnh (perspective distortion). Việc dùng **ROI đa giác (Polygon ROI)** cho `ROI_MACHINE` (và có thể áp dụng cho `ROI_LEFT`, `ROI_RIGHT` nếu cần) là hoàn toàn hợp lý.
  * **Điểm kiểm tra va chạm (Hit-test):** Khi kiểm tra model có nằm trong `ROI_MACHINE` hay không, nên cân nhắc dùng điểm đáy giữa bounding box (`bottom-center`) thay vì tâm (`center`), vì ở góc nhìn nghiêng, đáy vật thể phản ánh chính xác hơn vị trí tiếp xúc thực tế trên mặt bàn/cửa máy.
  * **Rủi ro khi chỉ có 1 camera:** Khi model đi sâu vào trong máy hoặc bị tay OP che khuất ở cửa máy, cần Tracker giữ trạng thái đủ tốt và quy định trạng thái `UNKNOWN` nếu mất dấu hoàn toàn trước khi vào `ROI_MACHINE`.

### 2.2. Xử lý ảnh & AI (OpenCvSharp + YOLO ONNX + ONNX Runtime)
* **Nhận diện (Detection):** Dùng YOLO ONNX qua ONNX Runtime. Cần kiểm tra phần cứng thực tế (CPU vs GPU/DirectML/CUDA) để chọn kích thước model (`yolov8n/s`, `yolo11n/s`, kích thước input `640x640` hay `416x416`) đảm bảo FPS đủ cao, không bị bỏ sót chuyển động nhanh của OP.
* **Theo dõi đối tượng (Object Tracking):**
  * Chỉ dùng YOLO từng frame rời rạc sẽ không xác định được *hướng di chuyển* và rất dễ bị đứt quãng khi tay OP che mất model trong 5–15 frame.
  * Cần bổ sung lớp Tracker nhẹ trong C# (ví dụ: IoU / Centroid + Kalman Filter hoặc ByteTrack đơn giản) để giữ ID của `model` xuyên suốt từ `LEFT` → `MACHINE` → `RIGHT`.
* **Chống nhiễu (Debounce / Hysteresis):**
  * Tránh trường hợp bbox nhấp nháy ở mép ROI làm kích hoạt sai sự kiện bắt đầu/kết thúc. Quy ước điều kiện ổn định (ví dụ: model nằm trong/ngoài ROI liên tục `N` frame hoặc `X` ms mới chuyển trạng thái).

### 2.3. State Machine cho Chu trình (Cycle Management)
Luồng trạng thái đề xuất cho 1 chu trình:

```text
IDLE
  │ (Model rời ROI_LEFT ổn định)
  ▼
STARTED (Ghi nhận T_Start, InMachine = Unknown/False)
  │
  ├──► (Xác nhận vào ROI_MACHINE / Cam 2) ──► IN_MACHINE (InMachine = True)
  │                                               │
  ▼                                               ▼
(Model vượt hết ranh giới ROI_RIGHT) ◄────────────┘
  │
  ▼
WAIT_IOT_VERIFY (Ghi nhận T_End, chờ độ trễ IoT nếu chưa có tín hiệu)
  │
  ▼
EVALUATED (Áp dụng bảng quyết định → OK / NG1 / NG2 / UNKNOWN)
  │
  ▼
LOGGED (Lưu SQL Server) ──► IDLE
```

**Các tình huống ngoại lệ (Edge Cases) của State Machine cần xử lý:**
1. **OP hủy thao tác giữa chừng:** OP lấy model từ `ROI_LEFT` ra nhưng đặt trả lại `ROI_LEFT` (không đi qua `ROI_RIGHT`). Hệ thống cần reset về `IDLE` hoặc timeout, không đánh giá nhầm thành chu trình lỗi.
2. **Mất dấu hoàn toàn (Lost Track Timeout):** Model rời `ROI_LEFT` nhưng biến mất quá lâu (OP mang đi nơi khác hoặc bị che khuất hoàn toàn) mà không tới `ROI_RIGHT`. Cần timeout tự động đóng hoặc đánh dấu bất thường để tránh kẹt State Machine.
3. **Nhiều model xuất hiện trong khung hình:** Cần xác định quy trình thực tế tại OP1 là **tuần tự 1 model/lần** hay có thể **2 model nối tiếp nhau** (model trước chưa ra khỏi `RIGHT`, model sau đã rời `LEFT`). Nếu có gối đầu, State Machine phải gắn theo từng `TrackID` thay vì dùng một biến trạng thái toàn cục.

### 2.4. Tích hợp Dữ liệu IoT & SQL Server (Bảng `LINE_4`)
Dữ liệu xác nhận máy có chạy / hoàn thành UV được truy vấn từ bảng **`LINE_4`** trong SQL Server. Đây là phần dễ phát sinh sai số nếu không xử lý đồng bộ thời gian và độ trễ:
* **Ưu tiên tín hiệu UV hoàn thành:** Chỉ chấp nhận bản ghi xác nhận chu trình UV đã hoàn tất (`UV_Complete` / `Status = DONE` / đủ thời lượng UV), không chỉ dựa vào cờ `RUN`.
* **Đồng bộ thời gian (Clock Sync):** Thời gian `T_Start`, `T_End` lấy từ PC chạy WinForms có thể lệch với timestamp do PLC/IoT ghi vào SQL Server.
  * *Giải pháp:* Đồng bộ giờ PC với NTP/Server, hoặc lấy `GETDATE()` từ SQL Server làm mốc tham chiếu độ lệch (`offset`), đồng thời mở rộng cửa sổ truy vấn `[T_Start - MarginBefore, T_End + MarginAfter]`.
* **Xử lý độ trễ IoT (Latency Handling):** Tại thời điểm `T_End` (model vừa qua `ROI_RIGHT`), dữ liệu IoT có thể chưa kịp ghi xuống SQL Server (trễ vài trăm ms đến vài giây).
  * *Giải pháp:* Chạy bất đồng bộ (`async/await`) cơ chế polling/retry trong khoảng thời gian chờ tối đa `IoT_Wait_Timeout` (ví dụ 2–5 giây) trước khi kết luận `NG2` hoặc `UNKNOWN`.
* **Khớp đúng máy & đúng chu trình:** Truy vấn phải lọc theo `Machine_ID` cố định của trạm OP1 và kiểm tra không dùng lại một bản ghi IoT đã được gán cho chu trình trước đó (tránh gán trùng `IoT_Cycle_ID`).

---

## 3. Phân tích Bảng Quyết định (Decision Matrix)

| Model vào máy | UV hoàn thành | Model đến RIGHT | Kết quả | Ý nghĩa & Hành động hệ thống |
| :---: | :---: | :---: | :--- | :--- |
| **Có** | **Có** | **Có** | **OK** | Tuân thủ đúng quy trình. |
| **Không** | **Không** | **Có** | **NG1 – Skip Machine** | Bỏ qua máy phủ keo/UV, đưa thẳng sang Light Guide. Cảnh báo ngay. |
| **Có** | **Không** | **Có** | **NG2 – UV Not Run** | Có đưa vào máy nhưng máy không hoàn thành UV (quên bật, lỗi máy, lấy ra sớm). Cảnh báo ngay. |
| **Không** | **Có** | **Có** | **UNKNOWN – Bất thường** | Mâu thuẫn dữ liệu (Camera không thấy vào máy nhưng IoT báo UV xong). Có thể camera bị che khuất hoặc lệch đồng bộ IoT. Cần QA kiểm tra. |
| **Chưa xác định** | **Bất kỳ** | **Có** | **UNKNOWN – Cần kiểm tra** | Mất dấu model hoặc thiếu bằng chứng từ camera. Không kết luận NG để tránh báo sai. |

**Đề xuất bổ sung:** Khi kết quả là `NG1`, `NG2`, hoặc `UNKNOWN`, hệ thống nên lưu kèm **ảnh snapshot (hoặc clip ngắn trước/sau `T_End`)** với đường dẫn lưu trong SQL Server để kỹ sư/QA có thể đối chiếu lại nguyên nhân thực tế.

---

## 4. Đề xuất Kiến trúc Phần mềm (C# WinForms)

Để code dễ bảo trì, test và không bị giật lag giao diện WinForms khi chạy AI, nên tách thành các module độc lập (không viết logic xử lý ảnh/AI trực tiếp trong `Form.cs`):

1. **`Core/Config`:**
   - Đọc/ghi cấu hình JSON (`roi_config.json`, `app_settings.json`): tọa độ đa giác ROI, đường dẫn model `.onnx`, ngưỡng confidence/IoU, thông số kết nối SQL Server, `Machine_ID`, các tham số timeout.
2. **`Vision/Camera`:**
   - Quản lý `VideoCapture` (OpenCvSharp) cho Camera trên thread riêng (Producer-Consumer / chỉ giữ frame mới nhất để tránh tích tụ độ trễ buffer).
3. **`Vision/AI`:**
   - `YoloOnnxDetector`: Load `.onnx` bằng `Microsoft.ML.OnnxRuntime`, tiền xử lý ảnh (letterbox resize), chạy inference, hậu xử lý NMS.
   - `ObjectTracker`: Gán `TrackID`, tính quỹ đạo di chuyển.
   - `RoiEvaluator`: Kiểm tra `PointPolygonTest` cho `ROI_LEFT`, `ROI_MACHINE`, `ROI_RIGHT`.
4. **`Process/Inspection`:**
   - `CycleStateMachine`: Quản lý vòng đời chu trình, sinh sự kiện `OnCycleCompleted(T_Start, T_End, InMachineStatus)`.
   - `InspectionCoordinator`: Nhận sự kiện chu trình kết thúc, gọi bất đồng bộ `IoTService` để kiểm tra UV, áp dụng Decision Matrix, phát cảnh báo lên UI và lưu xuống `HistoryRepository`.
5. **`Data/Database`:**
   - `IoTQueryService`: Truy vấn bảng IoT theo khoảng thời gian & `Machine_ID` (có retry/delay).
   - `HistoryRepository`: Lưu lịch sử `OK / NG1 / NG2 / UNKNOWN`, `T_Start`, `T_End`, trạng thái vào máy, mã bản ghi IoT, nguyên nhân NG.
6. **`UI (WinForms)`:**
   - Hiển thị live video (vẽ ROI, bbox, TrackID, trạng thái chu trình).
   - Công cụ vẽ/chỉnh sửa ROI đa giác trực tiếp bằng chuột trên khung hình và lưu ra JSON.
   - Chọn file model YOLO `.onnx`, xem log/lịch sử gần nhất và bộ đếm `OK / NG1 / NG2 / UNKNOWN`.

---

## 5. Các điểm cần chốt trước khi lập trình (Checklist)

Trước khi bắt đầu viết code, cần xác nhận các thông tin đầu vào sau:

- [ ] **Thông số Camera & Phần cứng:** Chuẩn kết nối camera (USB hay RTSP IP Camera), độ phân giải/FPS mục tiêu, PC triển khai có GPU (NVIDIA CUDA / DirectML) hay chỉ chạy CPU?
- [ ] **Chi tiết Model YOLO:** Đã có file `.onnx` chưa? Gồm những class nào (chỉ có `model` hay có thêm `hand`, `door`...)?
- [ ] **Schema Database SQL Server:**
  - Cấu trúc chi tiết bảng **`LINE_4`** (các cột timestamp, cột `Machine_ID`/tên máy, cột trạng thái máy chạy / hoàn thành UV).
  - Cấu trúc bảng lưu lịch sử kết quả kiểm tra (tự thiết kế mới hay theo chuẩn có sẵn của nhà máy).
- [ ] **Yêu cầu lưu bằng chứng:** Có cần lưu ảnh/video khi phát hiện `NG1`, `NG2`, `UNKNOWN` không?
- [ ] **Cơ chế cảnh báo hiện trường:** Ngoài hiển thị trên WinForms, khi có NG có cần xuất tín hiệu phần cứng (còi/đèn qua COM/Modbus) hay khóa chuyền không?
