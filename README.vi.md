<p align="center">
  <img src="War3ChatTranslator/Assets/AppLogo.png" width="128" alt="Logo War3 Chat Translator" />
</p>

<h1 align="center">War3 Reforged Chat Translator</h1>

<p align="center">
  Công cụ dịch chat theo thời gian thực kèm overlay ngay trên màn hình cho <strong>Warcraft III (Classic &amp; Reforged)</strong> — hỗ trợ cả <strong>phòng host (Lobby)</strong> lẫn <strong>trong trận</strong>.
</p>

<p align="center">
  <a href="README.md">English</a> &nbsp;|&nbsp; <strong>Tiếng Việt</strong>
</p>

<p align="center">
  <a href="https://github.com/lowji194/war3-reforged-chat-translator/releases/latest">
    <img src="https://img.shields.io/github/v/release/lowji194/war3-reforged-chat-translator?label=Release&color=c89b3c&style=for-the-badge" alt="Phiên bản mới nhất" />
  </a>
  <a href="https://github.com/lowji194/war3-reforged-chat-translator/releases/download/v1.0.0/War3ChatTranslator-DirectHook-v1.0.0-win-x64.zip">
    <img src="https://img.shields.io/badge/T%E1%BA%A3i%20b%E1%BA%A3n%20ch%E1%BA%A1y-v1.0.0%20Portable%20(Win64)-2ea44f?style=for-the-badge" alt="Tải v1.0.0 Portable" />
  </a>
  <img src="https://img.shields.io/badge/H%E1%BB%87%20%C4%91i%E1%BB%81u%20h%C3%A0nh-Windows%2010%20%2F%2011%20(64--bit)-0078d4?style=for-the-badge" alt="Windows 10/11 64-bit" />
</p>

---

<p align="center">
  <img src="docs/preview-ui.png" width="380" alt="Giao diện War3 Chat Translator" />
</p>

## Giới thiệu

**War3 Reforged Chat Translator** giúp bạn đọc hiểu và giao tiếp mượt mà với người chơi nước ngoài trong **Warcraft III** mà không cần thoát ra ngoài để copy dịch:

- **Dịch chat tức thì cả phòng host & trong trận:** Tự động bắt và dịch tin nhắn từ Đồng đội, Chat tổng, Quan sát viên, Nhắn riêng và phòng chờ host mà không gây giật lag như quét ảnh màn hình.
- **Overlay nổi ngay trong game (click chuột xuyên qua):** Hiển thị bản dịch trên màn hình trong 15 giây rồi tự mờ dần, hoàn toàn không che thao tác chuột hay cướp điều khiển:
  - **Cả khung:** Khung tối viền vàng phong cách Warcraft.
  - **Chỉ text:** Nền trong suốt hoàn toàn, chữ viền đen sắc nét dễ đọc trên mọi nền map.
- **Nhắn lại bằng tiếng Việt (`Shift + Enter`):** Nhấn `Shift + Enter` để gõ tiếng Việt có dấu, tool tự dịch sang ngôn ngữ bạn chọn và gửi thẳng vào phòng host hoặc khung chat trận đấu; phím `Enter` bình thường vẫn giữ nguyên cho chat gốc trong game.
- **Lọc chat của chính bạn:** Nhập tên tài khoản của bạn để tool không tự dịch lại lời của chính mình, đồng thời tự lọc các tin vừa gửi từ tool.
- **Hỗ trợ 2 nguồn AI & tự động dự phòng:** Dùng **Google Gemini** (có hạn mức miễn phí) và tùy chọn thêm **AI Custom**, tự động chuyển dự phòng qua lại nếu một nguồn bị lỗi hoặc hết lượt.
- **Gọn nhẹ, tiện thao tác:** Có nút **Ghim góc** xuống dưới bên phải, đổi ngôn ngữ giao diện **VI / EN**, lịch sử chat cuộn mới nhất ở dưới cùng và nút **Test dịch** kiểm tra nhanh.

---

## Tải bản phát hành

- **Trang Release mới nhất:** [GitHub Releases (Latest)](https://github.com/lowji194/war3-reforged-chat-translator/releases/latest) *(xem tất cả phiên bản: [Releases](https://github.com/lowji194/war3-reforged-chat-translator/releases))*
- **Tải trực tiếp (`v1.0.0` Portable Win64):** [Tải gói Portable (v1.0.0)](https://github.com/lowji194/war3-reforged-chat-translator/releases/download/v1.0.0/War3ChatTranslator-DirectHook-v1.0.0-win-x64.zip)

---

## Hướng dẫn lấy Gemini API Key miễn phí

Bạn chỉ cần có tài khoản Google để lấy **Gemini API key** trong khoảng 1 phút:

1. Truy cập **Google AI Studio** tại **https://aistudio.google.com/** và đăng nhập bằng tài khoản Google của bạn.
2. Chọn mục **Get API key** ở thanh menu → nhấn **Create API key**.
3. Chọn một dự án có sẵn hoặc nhấn **Create API key in new project** để tạo mới.
4. Nhấn **Copy** để sao chép đoạn mã key (bắt đầu bằng `AIza...`) và giữ kín key này.
5. Mở **War3 Reforged Chat Translator** → sang tab **Cài đặt AI** → dán vào ô **Gemini API key** → chọn model từ danh sách tự tải → nhấn **Lưu & Test**.

---

## Hướng dẫn sử dụng

1. **Tải và mở app:** Tải gói `.zip` từ [GitHub Releases](https://github.com/lowji194/war3-reforged-chat-translator/releases/latest), giải nén rồi mở file chạy của tool.
2. **Mẹo hiển thị Overlay:** Trong phần **Cài đặt Hình ảnh (Video)** của Warcraft III, nên chọn chế độ **Windowed (Fullscreen) / Borderless** hoặc **Windowed** để Overlay hiện nổi lên trên game.
3. **Cài đặt ngôn ngữ & tên tài khoản:** Mở tab **Cài đặt AI**:
   - **Chat đến dịch sang:** Ngôn ngữ bạn muốn đọc (mặc định `Vietnamese`).
   - **Chat đi dịch sang:** Ngôn ngữ gửi cho đồng đội/đối thủ (VD: `English`, `Chinese`, `Korean`).
   - **Tên tài khoản loại trừ:** Nhập tên nick hoặc BattleTag của bạn (VD: `TenCuaBan` hoặc `Ten#1234`) để tool bỏ qua tin nhắn của chính bạn.
   - *(Tùy chọn)* Thêm cấu hình **AI Custom** nếu bạn muốn dùng nguồn AI khác làm mặc định hoặc dự phòng.
4. **Kiểm tra & bật theo dõi:** Nhấn **Test dịch** để chắc chắn AI hoạt động ổn định, sau đó quay lại tab **Dịch Chat** và bật **Theo dõi** (bật thêm **Overlay** nếu muốn hiện chữ ngay trên game).
5. **Ghim góc màn hình:** Nhấn nút **Ghim** cạnh nút Donate để cố định cửa sổ gọn ở góc dưới bên phải màn hình.

## Phím tắt & Thao tác

| Phím tắt / Nút bấm | Chức năng |
| :--- | :--- |
| `Shift + Enter` *(khi đang ở trong game/phòng host)* | Mở ô nhập của tool để gõ tiếng Việt, dịch và gửi thẳng vào Warcraft III |
| `Enter` *(khi đang ở trong game/phòng host)* | Mở và gửi khung chat gốc của Warcraft III như bình thường |
| `Esc` *(tại ô nhập của tool)* | Xóa chữ đang nhập và quay lại điều khiển Warcraft III |
| Nút **Dịch & Gửi** | Dịch nội dung vừa gõ trên cửa sổ tool và gửi vào game hoặc phòng host |

> **Lưu ý quan trọng:**
> - **Phù hợp khi chạy game ở chế độ cửa sổ:** Công cụ hoạt động tốt nhất khi bạn đặt Warcraft III ở chế độ **Cửa sổ (Windowed)** hoặc **Cửa sổ toàn màn hình (Windowed Fullscreen / Borderless)** để Overlay và cửa sổ tool ghim góc luôn hiển thị ổn định trên màn hình, tránh bị ẩn hoặc nháy thoát màn hình như chế độ Fullscreen độc chiếm.
> - **Bảo mật:** API key chỉ được lưu an toàn trên máy Windows của riêng bạn và không gửi đi bất kỳ đâu ngoài nhà cung cấp AI bạn đã chọn.

---

## Ủng hộ

<div align="center">
<a href="https://theloi.io.vn/pay/"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/header-dark.svg?lang=vi"><img src="https://theloi.io.vn/pay/embed/header-light.svg?lang=vi" alt="Ủng hộ phát triển mã nguồn mở" width="100%"></picture></a>

<a href="https://theloi.io.vn/pay/?tier=banh-mi"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/banh-mi-dark.svg?lang=vi"><img src="https://theloi.io.vn/pay/embed/banh-mi-light.svg?lang=vi" alt="Mời cái bánh mì – 10.000đ" width="48%"></picture></a>
<a href="https://theloi.io.vn/pay/?tier=ca-phe"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/ca-phe-dark.svg?lang=vi"><img src="https://theloi.io.vn/pay/embed/ca-phe-light.svg?lang=vi" alt="Mời cốc cà phê – 25.000đ" width="48%"></picture></a>

<a href="https://theloi.io.vn/pay/?tier=pho"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/pho-dark.svg?lang=vi"><img src="https://theloi.io.vn/pay/embed/pho-light.svg?lang=vi" alt="Mời bát phở – 50.000đ" width="48%"></picture></a>
<a href="https://theloi.io.vn/pay/?tier=bua-an"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/bua-an-dark.svg?lang=vi"><img src="https://theloi.io.vn/pay/embed/bua-an-light.svg?lang=vi" alt="Mời bữa ăn ngon – 100.000đ" width="48%"></picture></a>

<a href="https://theloi.io.vn/pay/?tier=tuy-tam"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/tuy-tam-dark.svg?lang=vi"><img src="https://theloi.io.vn/pay/embed/tuy-tam-light.svg?lang=vi" alt="Ủng hộ tùy tâm" width="48%"></picture></a>

<a href="https://theloi.io.vn/pay/"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/footer-dark.svg?lang=vi"><img src="https://theloi.io.vn/pay/embed/footer-light.svg?lang=vi" alt="VietQR, PayPal và USDT" width="100%"></picture></a>
</div>
