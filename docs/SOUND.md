# Âm thanh trong phần chơi hiện tại

Đã gắn 44 cue và 2 tiếng môi trường qua `Game/Assets/FabricatedDawn/Audio/Settings/CaseFileSounds.asset`. Mở đầu và Màn 1–4 dùng chung bank; các file `Chapter01–04` là tên kỹ thuật cho từng màn, không phải cách chia chương cốt truyện.

## Khi chơi

- Mở `Opening/Opening.unity` rồi Play → Bắt đầu. Ngày đầu chỉ có sinh hoạt, tiếng quạt và thao tác; không phát tiếng ma. Ra ngõ có tiếng phố.
- Có tiếng nhặt/chọn đồ, tra chìa và mở tủ, cất quần áo, xếp sách, công tắc, vòi nước, bước chân/cầu thang, túi đồ, sổ và hội thoại.
- Tiếng ho/dép lê, bóng trong gương, quả bóng, Vỗ Vai Ma, người ngoài cửa và vòng lặp hành lang chỉ gắn vào các tương tác/hiện tượng đã tồn tại. Không tạo thêm sự kiện hoặc gọi tiếng ma ngẫu nhiên.
- Mở lại HUD, mở túi đồ hay quay lại phòng không phát lại các cue dọa đã tiêu thụ. Cue bị chặn khi tương tác thất bại; thử tủ khóa và vật hộ thân có phản hồi phù hợp.
- Tạm dừng ngưng tiếng trong cảnh và chuỗi cue đang chờ; nút UI vẫn có tiếng. Tiếp tục khôi phục tiếng môi trường. Chuyển cảnh dừng cue cũ; không tạo listener trùng.
- Tạm dừng → **Âm thanh** có âm lượng chung, tiếng động/giao diện, môi trường. Kéo âm lượng chung về 0 để tắt. Chỉ lưu các mức của game vào PlayerPrefs, không đổi âm lượng/mute Windows.
- Chuyển sang không gian ma ở Màn 4 dừng tiếng quạt/đường phố bình thường cho cả hai tầng. Cue chuyển không gian phát một lần khi mở cửa, không phát lại từ việc load/refresh.
- Mốc cuối Màn 4 vẫn là mốc đang phát triển, không biến thành ending thường. Cue ending thường chỉ dùng khi trạng thái gameplay thực sự là ending đó.

## Nguồn và lựa chọn bản mix

Luồng hiện tại dùng thống nhất các bản `New` cho cue và quạt; tiếng phố dùng `Busy Street [Sound Effect].mp3`. Giữ nguyên toàn bộ Original/New/Bundle và bytes nguồn. `bg2.mp3`, những cue chưa có ngữ cảnh và nội dung Màn 5–8 chưa được tự gắn. Không nhập bộ PNG nhân vật đang chờ duyệt.

## Cue được cấu hình

| Cue | File dưới Audio | Kênh | Tiếng ma |
| --- | --- | --- | --- |
| `click` | `UI/New/ui_click.wav` | UI | Không |
| `back` | `UI/New/ui_quay_lai_huy.wav` | UI | Không |
| `reject` | `UI/New/ui_khong_the_nhap.wav` | UI | Không |
| `item-select` | `UI/New/ui_chon_vat_pham.wav` | UI | Không |
| `inventory-open` | `UI/New/ui_mo_inventory.wav` | UI | Không |
| `inventory-close` | `UI/New/ui_dong_inventory.wav` | UI | Không |
| `journal-open` | `UI/New/ui_mo_so_manh_moi.wav` | UI | Không |
| `journal-close` | `UI/New/ui_dong_so_manh_moi.wav` | UI | Không |
| `journal-page` | `UI/New/ui_lat_trang_so.wav` | UI | Không |
| `examine` | `UI/New/ui_mo_khung_quan_sat.wav` | UI | Không |
| `examine-close` | `UI/New/ui_dong_khung_quan_sat.wav` | UI | Không |
| `dialogue-open` | `UI/New/ui_mo_hoi_thoai.wav` | UI | Không |
| `dialogue-next` | `UI/New/ui_hoi_thoai_tiep.wav` | UI | Không |
| `save` | `UI/New/ui_luu_checkpoint.wav` | UI | Không |
| `new-game` | `UI/New/ui_bat_dau_game_moi.wav` | UI | Không |
| `pause` | `UI/New/ui_pause_mo.wav` | UI | Không |
| `resume` | `UI/New/ui_pause_tiep_tuc.wav` | UI | Không |
| `ending-bad` | `Story/New/ending_bad.wav` | UI | Không |
| `ending-good` | `Story/New/ending_good.wav` | UI | Không |
| `pickup` | `Items/New/nhat_vat_pham.wav` | Hiệu ứng | Không |
| `invalid-item` | `Items/New/dung_sai_vat_pham.wav` | UI | Không |
| `unlock` | `Items/New/mo_khoa.wav` | Hiệu ứng | Không |
| `cabinet-open` | `Items/New/mo_tu_ngan_keo.wav` | Hiệu ứng | Không |
| `cloth` | `Items/New/keo_manh_do_vat.wav` | Hiệu ứng | Không |
| `books` | `Items/New/lat_so_giay_to.wav` | Hiệu ứng | Không |
| `switch` | `Items/New/cong_tac_dien.wav` | Hiệu ứng | Không |
| `door-open` | `Items/New/cua_mo_ken_ket.wav` | Hiệu ứng | Không |
| `door-locked` | `Items/New/cua_bi_khoa.wav` | Hiệu ứng | Không |
| `footsteps` | `Ambience/New/buoc_chan_gach.wav` | Hiệu ứng | Không |
| `stairs` | `Ambience/New/buoc_chan_cau_thang.wav` | Hiệu ứng | Không |
| `water` | `Ambience/New/nuoc_nho_giot.wav` | Hiệu ứng | Không |
| `ritual-start` | `Story/New/vo_vai_tat_den.wav` | Sự kiện | Có |
| `cold-shoulder` | `Story/New/cham_vai_lanh.wav` | Hiệu ứng | Có |
| `cough` | `Spirits/New/vong_nam_ho_khan.wav` | Sự kiện | Có |
| `slippers` | `Ambience/New/dep_le_keo.wav` | Hiệu ứng | Có |
| `knocks` | `Spirits/New/vong_nhi_go_tu.wav` | Sự kiện | Có |
| `balloon` | `Spirits/New/vong_nhi_bong_bay.wav` | Hiệu ứng | Có |
| `mirror-flash` | `Story/New/stinger_hien_hinh.wav` | Sự kiện | Có |
| `stranger` | `Spirits/New/vong_vo_hien_hinh.wav` | Sự kiện | Có |
| `father-glimpse` | `Spirits/New/vong_nam_hien_chop_nhoang.wav` | Sự kiện | Có |
| `loop-change` | `Story/New/hanh_lang_lap_doi_bien.wav` | Sự kiện | Có |
| `world-change` | `Story/New/chuyen_canh_nha_qua_khu.wav` | Sự kiện | Có |
| `side-door` | `Story/New/cua_phu_mo_man4.wav` | Hiệu ứng | Không |
| `protection` | `Items/New/vat_ho_than_kich_hoat.wav` | Sự kiện | Có |

## Điểm gắn riêng

| Hotspot hiện có | Cue | Cue kế tiếp | Một lần |
| --- | --- | --- | --- |
| `M1_DAY_CABINET_USE` | `unlock` | `cabinet-open` | Không |
| `M1_CABINET_USE` | `unlock` | `cabinet-open` | Không |
| `M4_UNLOCK` | `unlock` | — | Không |
| `M1_DAY_PACK` | `books` | — | Không |
| `M1_DAY_PUT_CLOTHES` | `cloth` | — | Không |
| `M1_DAY_WASH` | `water` | — | Không |
| `M1_DAY_WC1_TAP` | `water` | — | Không |
| `M1_WASH` | `water` | — | Không |
| `M1_WC1_TAP` | `water` | — | Không |
| `M1_NIGHT_WASH` | `water` | — | Không |
| `M1_SOUND` | `cough` | `slippers` | Có |
| `M1_NIGHT_NOISE` | `slippers` | `knocks` | Có |
| `M1_FLOAT` | `balloon` | — | Có |
| `M1_MIRROR` | `mirror-flash` | — | Có |
| `RUSH_STRANGER` | `stranger` | — | Có |
| `M4_FATHER_GLIMPSE` | `father-glimpse` | `cough` | Có |
| `DEMO_GAME_BEGIN` | `ritual-start` | — | Có |
| `DEMO_CORNER_HOTSPOT_1` | `footsteps` | — | Không |
| `DEMO_CORNER_HOTSPOT_2` | `footsteps` | — | Không |
| `DEMO_CORNER_HOTSPOT_3` | `footsteps` | — | Không |
| `DEMO_CORNER_HOTSPOT_4` | `cold-shoulder` | — | Có |
| `M4_STAIRS_A` | `stairs` | `loop-change` | Có |
| `M4_STAIRS_B` | `stairs` | `loop-change` | Có |
| `M4_WRONG_A` | `door-open` | `loop-change` | Có |
| `M4_WRONG_B` | `door-open` | `loop-change` | Có |
| `M4_OPEN_DOOR` | `side-door` | `world-change` | Có |
| `M1_DAY_HALL_WC` | `door-open` | — | Không |
| `M1_HALL_WC` | `door-open` | — | Không |
| `M1_NIGHT_TO_WC` | `door-open` | — | Không |
| `M1_DAY_HALL_SHRINE` | `door-open` | — | Không |
| `M1_HALL_SHRINE` | `door-open` | — | Không |
| `M4_TO_HIDDEN` | `door-open` | — | Không |

Các thao tác còn lại dùng quy tắc theo loại tương tác trong `CaseFileSoundRules.cs`; không đổi AdventureSession, ID hoặc schema save.

## Kiểm tra

- Tools → Fabricated Dawn → Sound → Verify bindings: kiểm tra clip, ID và tham chiếu của 5 scene.
- Tools → Fabricated Dawn → Sound → Play verification: chạy UI thật với checkpoint riêng, kiểm tra nguồn phát, PCM, pause/mute, các điểm dọa một lần, chuyển màn và hash save người chơi.
- CampaignVerification/CampaignPlayVerification vẫn kiểm tra dữ liệu và chuyển màn/save như trước. Báo cáo thao tác trong workspace chat `worklogs/2026-12-13-sound-integration`.

## Điều chỉnh POV lượt ma — 13/12/2026

Campaign Màn 2 dùng cue stranger lúc ma quay/lộ mặt trong POV, một lần mỗi lượt hoàn chỉnh. Không vỗ ở lượt ma giữ “Một tấm lưng xa lạ.” 3 giây rồi tự quay/tan đi; không phát cold-shoulder vì không chạm. Nhánh vỗ vẫn có cold-shoulder. Binding RUSH_STRANGER trong bank giữ cho dữ liệu/luồng legacy, campaign POV đã bỏ lần hiện mặt ngoài ngưỡng cửa bên trái và không gọi lại binding này.
