# Công cụ hỗ trợ dự án

## Codex

Source plugin nằm ở `tools/fabricated-dawn-assistant`: hai skill `document-reader`, `unity-workflow` và các script Node. Xem [README plugin](../tools/fabricated-dawn-assistant/README.md).

[Plugin riêng tư đã lưu trước đây](https://chatgpt.com/plugins/plugins_6ae89af08fcc8191835a0a977cd9b105) thuộc tài khoản ban đầu; không mặc định tài khoản khác đã cài hoặc có quyền. Plugin không có MCP server điều khiển Unity trực tiếp. Google Docs chỉ đọc.

## Unity

Mở project **Game** với Unity **6000.6.6f1**. Scene chơi hiện tại là `Assets/FabricatedDawn/Chapters/Opening/Opening.unity`; menu Tools → Fabricated Dawn → Game.

Runtime đang dùng là `Game/Packages/com.4koq.fabricated-dawn`, phiên bản 0.2.0. Template và hai gói trong `tools/releases` là bản 0.1.0 cũ, phục vụ cài vào project mới hoặc tham khảo, **không cài chồng vào Game**.

Kiểm tra installer: từ root repo chạy `node tests/plugin-checks.mjs`. Script dùng fixture riêng trong `tests/.tmp`, không thay project Game. Các báo cáo cũ nằm ở `archive/verification`; chúng không thay thế kiểm tra bản hiện tại.
