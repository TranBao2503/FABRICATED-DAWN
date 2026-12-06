# Kiểm tra công cụ

Chạy từ root repo:

```powershell
node tests/plugin-checks.mjs
```

Script kiểm tra plugin trong `tools/fabricated-dawn-assistant`, đối chiếu template 0.1.0 với `archive/toolkit-prototype/Packages/com.4koq.fabricated-dawn`, và thử installer trong `tests/.tmp/installer-fixture`. Nó không cài đè runtime 0.2.0 của Game. Fixture phải là thư mục mới; nếu chạy lại, chuyển fixture cũ sang lưu trữ trước thay vì ghi đè.

Report mới nằm trong `tests/reports/plugin-report.json`; fixture và report sinh ra được Git bỏ qua. Test gameplay/UI nằm trong `Game/Assets/FabricatedDawn/Integrations/HorrorCaseFile/Editor`; xem `docs/DEMO_1_4.md`.
