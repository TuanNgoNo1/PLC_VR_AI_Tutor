# Trợ giảng AI Bài 1

## Phạm vi và kiến trúc

Backend dùng FastAPI, BM25 và Gemini như luồng Bài 2 hiện có. Bài 1 có quy tắc và system prompt riêng. Hợp đồng API hiện tại được giữ nguyên.

```mermaid
flowchart LR
    unity[Unity VR<br/>câu hỏi và context] --> api[POST /tutor-api/v1/chat]
    api --> rules{Quy tắc Bài 1<br/>before_retrieval}
    rules -->|Trạng thái live hoặc từ chối an toàn| direct[Trả lời từ dữ liệu Unity<br/>hoặc hướng dẫn an toàn]
    rules -->|Câu hỏi kiến thức| retrieval[BM25 theo lesson_id<br/>object label và history]
    retrieval --> wire{Yêu cầu bảng dây?}
    wire -->|Có B1-WIRE-15| table[Trả bảng nối dây có nguồn]
    wire -->|Câu hỏi khác| gemini[Gemini<br/>BAI1_TUTOR]
    gemini --> check{source_ids thuộc<br/>đoạn đã truy xuất?}
    check -->|Có| answer[Câu trả lời và nguồn]
    check -->|Không| no[Thông báo chưa có nguồn]
```

`before_retrieval` xử lý câu hỏi về dữ liệu live, câu hỏi đòi điều khiển thiết bị, yêu cầu đáp án trong lúc thi và đại từ chỉ thiết bị khi chưa chọn đối tượng. Các câu kiến thức đi qua BM25. Câu hỏi nối tiếp dùng tối đa hai câu hỏi nội dung gần nhất. Riêng bảng 15 cặp dây được dựng từ đoạn `B1-WIRE-15`. Với câu trả lời Gemini, server chỉ giữ lại nguồn có ID nằm trong tập đoạn đã gửi.

## Ngữ cảnh từ Unity VR

| Trường | Ý nghĩa trong luồng Bài 1 |
| --- | --- |
| `lesson_id` | Chọn kho và prompt của Bài 1 |
| `session_id` | Phân tách lịch sử hỏi đáp theo phiên và bài |
| `context.step_id` | Bước VR đang mở |
| `context.module_id` | Phần bài học đang hiển thị |
| `context.object_id` | Đối tượng đang chọn trong scene. Server tra ID qua registry để bổ sung nhãn cho BM25 |
| `context.selected_text` | Đoạn chữ người học đang chọn |
| `context.practice_state` | Snapshot có phiên bản và thời điểm lấy mẫu, bước đang xem và thực hành, dây đã nối, điểm, trạng thái test và dữ liệu PLC nếu có |
| Lịch sử phiên | Các câu hỏi và trả lời gần nhất lưu trong bộ nhớ server. Dùng để hiểu câu hỏi nối tiếp và truy xuất BM25 |

Snapshot chỉ được xem là trạng thái hiện tại khi hợp lệ, có múi giờ và còn mới theo bộ kiểm tra của server. Mã đối tượng không được dùng trực tiếp làm nhãn thiết bị. Chỉ các ID trong `contract/scene_objects.json` mới được phép nhận hành động highlight.

## Các đoạn kiến thức và nguồn

BM25 của Bài 1 nạp 18 đoạn trong `kb/bai1` và 1 đoạn dùng chung trong `kb/shared`. Một số đoạn đặt tiền tố `SH-` nhưng vẫn nằm trong scope `bai1`, nên không được nạp vào Bài 2. Bảng dưới liệt kê toàn bộ 19 đoạn mà truy xuất Bài 1 có thể dùng và nguồn được khai báo trong KB.

| ID | Nội dung | Nguồn |
| --- | --- | --- |
| `B1-VR-01` | Trình tự thực hành | `Bao_cao_de_tai.docx` §2.1 và §2.3; `Assets/Scripts/CircuitManager.cs`, `ShowOnlyStep` |
| `B1-WIRE-01` | Chọn và hủy chọn socket | `Assets/Scripts/CircuitManager.cs`, `HandleSocketClicked`, `ShowStepFromNavigation` |
| `B1-WIRE-02` | Dây hiển thị và kết quả đấu nối | `Assets/Scripts/CircuitManager.cs`, `HandleSocketClicked`, `EvaluateCircuit` |
| `B1-HMI-01` | Đặt mục tiêu và khởi động | `Assets/PLCController_v2.cs`, luồng SET và START; `Bao_cao_de_tai.docx` §2.4 |
| `B1-HMI-02` | Phân biệt reset lỗi, bộ đếm và dây | `Assets/PLCController_v2.cs`, `ERR_RESET`, `RESET_COUNTER`; `Assets/Scripts/CircuitManager.cs` |
| `B1-TEST-01` | Chẩn đoán test không đạt | `Assets/Scripts/Point/Bai1PointController.cs`; `Bao_cao_de_tai.docx` §2.4 và §2.6 |
| `B1-TEST-02` | Điểm và trạng thái lượt hiện tại | `Assets/Scripts/Point/Bai1PointController.cs`; `01_CONTRACT.md` mục 2 và 5 |
| `B1-WIRE-15` | 15 cặp dây của scene mô phỏng | `BAI1_MAPPING_15_DAY_CANONICAL.md`; các prefab bước 1–3, trường `correctSocketA/B` |
| `B1-PLC-IO` | Ý nghĩa X, Y, M, D và C | KB-0002, KB-0011; `BAI1_MAPPING_15_DAY_CANONICAL.md` |
| `B1-WIRE-03` | Đủ dây nhưng chưa chuyển bước | `Assets/Scripts/CircuitManager.cs`, `EvaluateCircuit`, `HandleSocketClicked`, `ResetVisibleStep`; KB-0005 |
| `B1-TEST-03` | Khác biệt giữa Test 1 và Test 2 | `Assets/Scripts/Point/Bai1PointController.cs`, `ConfigureTestCard`, `ConfigureStatus`; KB-0011 |
| `B1-TEST-04` | Bắt đầu chấm và phản hồi encoder | `Assets/Scripts/Point/Bai1PointController.cs`; KB-0011 và KB-0012 |
| `B1-SERVO-001` | Vai trò servo driver | `2.-Hướng-dẫn-thí-nghiệm-thực-hành (1).pdf`, mục 3.4, trang in 8 |
| `SH-PLC-01` | Vai trò PLC, scope `bai1` | `Bao_cao_de_tai.docx`, §1.7 |
| `SH-SERVO-01` | Driver, motor và Pulse/Direction, scope `bai1` | `Bao_cao_de_tai.docx`, §1.7; hướng dẫn thí nghiệm, trang in 8–9 |
| `SH-MOTOR-01` | Chức năng motor servo, scope `bai1` | `Bao_cao_de_tai.docx`, §1.7 |
| `SH-ENC-01` | Encoder và xác định chiều, scope `bai1` | `Bao_cao_de_tai.docx`, §1.7; hướng dẫn thí nghiệm, trang in 8–9 |
| `SH-ENC-02` | Quy đổi vòng và góc theo count, scope `bai1` | `Bao_cao_de_tai.docx`, §1.7–1.8 |
| `SH-ENC-001` | Vai trò encoder trong bàn thực hành, scope `shared` | `2.-Hướng-dẫn-thí-nghiệm-thực-hành (1).pdf`, mục 3.5, trang in 9 |

`B1-WIRE-15` là mapping trong mô phỏng. Nội dung KB nhắc rõ rằng chân thay thế, điện áp thực và quy trình trên thiết bị thật cần đối chiếu manual và người phụ trách.

## Quy tắc riêng của Bài 1

`server/bai1_rules.py` từ chối yêu cầu điều khiển motor, PLC, Ladder hoặc điểm. Quy tắc cũng từ chối đưa đáp án hay cặp dây khi người học đang thi. Câu hỏi trạng thái phiên được trả lời từ `practice_state` đã kiểm tra. Hỏi “thiết bị này” mà không có `object_id` thì server yêu cầu chọn thiết bị.

Hàm `wiring_table` chỉ trả danh sách khi tìm được `B1-WIRE-15` trong kết quả. Nó kiểm tra đủ ba bước và đúng 15 cặp trước khi tạo bảng. `BAI1_TUTOR` hướng dẫn Gemini dùng bước, nhãn thiết bị, selected text và snapshot phù hợp; ưu tiên gợi ý; không bịa chân, dây, số đo hoặc trạng thái; phân biệt mô phỏng với thiết bị thật. Server tiếp tục tự kiểm soát ID nguồn và hành động scene.

## Kiểm kê và quyết định tích hợp

Đối chiếu được thực hiện giữa nhánh Unity `luong-04-12` của `TuanNgoNo1/Digital-Twin` (commit `9c59cf2`) và nhánh backend `web-v31` (commit `913520d`). Nhánh `luong` của Unity có commit cũ hơn từ tháng 6, nên dùng `luong-04-12` làm bản đối chiếu.

| Thành phần ở bản Lương | Trạng thái trong `web-v31` | Quyết định |
| --- | --- | --- |
| `PLC_AI_TUTOR/kb/bai1/vr.md` | Nội dung thiết bị, đấu dây, HMI và Test đã có trong các mục KB Bài 1 và mục dùng chung. Các nội dung mapping chính đã có nguồn và ID chuẩn. | Giữ các ID hiện tại; không nhập đoạn trùng hoặc tạo ID trùng. |
| `PLC_AI_TUTOR/docs/bai1-questions.tsv` | Các câu hỏi kiến thức cơ bản đã được đại diện trong `docs/eval_questions.jsonl`. | Thêm bốn ca truy xuất mới, trong đó có hai cặp hỏi nối tiếp cho Encoder và hai Test. |
| `PLC_AI_TUTOR/server/main.py`, `knowledge.py`, `practice_state.py` | Là service riêng, route chat là `/api/v1/chat` và route transcription là `/api/v1/transcribe`. Trong backend chung, wrapper `/tutor-api/v1/chat` trước đó còn trả 403 cho Bài 1 dù handler nội bộ đã có nhánh Bài 1. | Không thay nguyên service. Dùng lại mục tiêu xử lý Bài 1 trong `server/bai1_rules.py`, `BAI1_TUTOR` và schema context hiện có. Sửa wrapper để nhận cả hai `lesson_id` đã hỗ trợ và vẫn kiểm tra header. |
| `Assets/AI_Tutor_UI/Scripts/AITutorVoiceClient.cs` | Là mã Unity, không thuộc backend. Hiện gọi `/api/v1/chat` và `/api/v1/transcribe`, chưa gửi header `X-Tutor-Request`. | Để file trong repo Unity. Client cần đổi sang prefix `/tutor-api/v1` và gửi header theo hợp đồng backend chung trước khi nối tới backend đó. |
| `Assets/Scripts/CircuitManager.cs`, `Assets/Scripts/Point/Bai1PointController.cs`, `Assets/Scripts/RuntimeUI/Bai1RuntimeStatusProvider.cs` | Các hành vi scene, chấm điểm và snapshot là mã chạy trong Unity. Một số nguồn của chúng đã được trích trong KB Bài 1. | Không chuyển C# sang server. Dùng các hành vi làm căn cứ cho KB và quy tắc xử lý snapshot. |

Các xung đột được xử lý bằng cách giữ hợp đồng API, model, retrieval và toàn bộ hành vi Bài 2 của `web-v31`. Mã server của service riêng không được chép đè lên API chung. Context Bài 1 dùng các trường chung đã có như `step_id`, `object_id` và `practice_state`; không cần đổi schema. Wrapper production được nới để cho phép `bai1` theo schema hiện có và tiếp tục yêu cầu header `X-Tutor-Request`. Lịch sử hỏi đáp vốn chỉ được chuyển cho BM25 ở Bài 2 nay được chuyển cho cả hai bài. Bộ kiểm thử và eval xác nhận kết quả Bài 2 không đổi.

## Kết quả kiểm thử

| Chỉ số | Trước thay đổi | Sau thay đổi |
| --- | ---: | ---: |
| Pytest | 32/32 đạt | 35/35 đạt |
| Bài 1, số câu eval | 15 | 19 |
| Bài 1 top-1 | 13/15 (87%) | 17/19 (89%) |
| Bài 1 top-5 | 15/15 (100%) | 19/19 (100%) |
| Bài 1 lẫn KB Bài 2 | 0 | 0 |
| Bài 2 top-1 | 37/44 (84%) | 37/44 (84%) |
| Bài 2 top-5 | 44/44 (100%) | 44/44 (100%) |
| Bài 2 lẫn KB Bài 1 | 0 | 0 |
| Gemini thật | Chưa chạy | 2/10 ca trả lời được |

Eval BM25 chạy offline bằng `python tools/eval_retrieval.py`. Nó đo vị trí đoạn KB, không đo độ đúng của câu trả lời Gemini. Bộ Gemini thật trả lời được bảng nối dây và ca từ chối khi đang thi. Tám ca còn lại nhận HTTP 503 hoặc 504 từ provider, nên tỷ lệ 2/10 không đại diện cho chất lượng câu trả lời. Cần chạy lại khi Gemini phản hồi ổn định và đọc lại từng câu trả lời trước khi đưa kết quả vào báo cáo.

Các cặp câu nối tiếp mới cho Encoder và hai Test đều giữ đúng đoạn kỳ vọng trong top-5. `docs/EVAL.md` được tạo lại bằng tool sau khi cập nhật bộ câu hỏi.

## Hạn chế và hướng phát triển

Đánh giá câu trả lời Gemini thật bị giới hạn bởi các lỗi 503/504 từ provider trong lần chạy này. Snapshot phụ thuộc Unity gửi đủ trường và timestamp còn mới. BM25 vẫn phụ thuộc cách đặt từ khóa và tài liệu nguồn. Cần chạy lại bộ Gemini khi provider ổn định, đọc lại câu trả lời, rồi thử thủ công trong headset với các tình huống nối sai và câu hỏi giọng nói.

## Tác động phía Unity VR

Schema chung đã có các trường context tùy chọn. Client hiện gửi `step_id`, `object_id` và `practice_state`, đủ cho các hành vi Bài 1 được tích hợp. Khi nối với backend chung, Unity cần đổi hai URL chat/transcription từ `/api/v1/...` sang `/tutor-api/v1/...` và thêm header `X-Tutor-Request: 1`. Client đã giữ `session_id` ổn định trong phiên. Không cần gửi thêm trường context cho thay đổi này. Bộ đánh giá Gemini thật dùng `tools/eval_answers_bai1.py` và lưu `docs/EVAL_AI_BAI1.md`; bộ hiện có `tools/eval_answers.py` vẫn dành cho Bài 2.
