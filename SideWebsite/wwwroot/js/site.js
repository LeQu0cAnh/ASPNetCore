// Đợi HTML tải xong mới chạy JS
document.addEventListener("DOMContentLoaded", function () {
    let backToTopBtn = document.getElementById("backToTopBtn");

    // Lắng nghe sự kiện cuộn trang
    window.addEventListener("scroll", function () {
        if (window.scrollY > 100) {
            backToTopBtn.style.display = "block";
        } else {
            backToTopBtn.style.display = "none";
        }
    });

    // Sự kiện khi click vào nút
    backToTopBtn.addEventListener("click", function () {
        window.scrollTo({
            top: 0,
            behavior: "smooth"
        });
    });
});

/* ============================================================ */
/* LÔ-GIC HOẠT ĐỘNG THỰC TẾ CỦA LỊCH                            */
/* ============================================================ */
document.addEventListener("DOMContentLoaded", function () {
    const grid = document.getElementById('calendarGrid');
    if (!grid) return;

    // Dummy Data (Sự kiện và ghi chú ví dụ)
    const dummyData = {
        '2026-07-27': { hasEvent: true, hasNote: false },
        '2026-07-28': { hasEvent: false, hasNote: true },
        '2026-07-30': { hasEvent: true, hasNote: true }
    };

    const modal = document.getElementById('actionModal');
    const eventPanel = document.getElementById('eventPanel');
    const notePanel = document.getElementById('notePanel');
    const pastDateWarning = document.getElementById('pastDateWarning');

    // Biến trạng thái để quản lý việc đổi tháng
    let currentViewDate = new Date(); // Tháng đang xem
    const realToday = new Date();     // Ngày hiện tại thực tế hệ thống

    // Hàm render lưới lịch theo tháng thực tế
    function renderCalendar() {
        grid.innerHTML = '';
        const year = currentViewDate.getFullYear();
        const month = currentViewDate.getMonth();

        // 1. Cập nhật Tiêu đề Tháng/Năm
        const monthNames = ["Tháng 1", "Tháng 2", "Tháng 3", "Tháng 4", "Tháng 5", "Tháng 6", "Tháng 7", "Tháng 8", "Tháng 9", "Tháng 10", "Tháng 11", "Tháng 12"];
        document.getElementById('currentDateDisplay').innerText = `${monthNames[month]}, ${year}`;

        // 2. Tính toán ngày đầu tiên và tổng số ngày trong tháng
        const firstDayIndex = new Date(year, month, 1).getDay(); // 0 là Chủ Nhật
        const lastDay = new Date(year, month + 1, 0).getDate();

        // Đổi lịch bắt đầu từ Thứ 2 thay vì Chủ Nhật
        let startDay = firstDayIndex === 0 ? 6 : firstDayIndex - 1;

        // 3. Render các ô trống của tháng trước
        for (let i = 0; i < startDay; i++) {
            const emptyCell = document.createElement('div');
            emptyCell.className = 'bg-[#1a1c23] cell-border border p-2 opacity-40';
            grid.appendChild(emptyCell);
        }

        // 4. Render các ngày chính thức trong tháng
        for (let i = 1; i <= lastDay; i++) {
            let fullDateStr = `${year}-${String(month + 1).padStart(2, '0')}-${String(i).padStart(2, '0')}`;
            const cellData = dummyData[fullDateStr]; // Mock data

            // Check xem ô này có phải là Today thực sự không
            const isToday = (i === realToday.getDate() && month === realToday.getMonth() && year === realToday.getFullYear());

            const cell = document.createElement('div');
            // Thêm relative để chứa ảnh, flex-col để chia không gian (số phía trên, icon căn giữa)
            cell.className = `calendar-bg cell-border border relative p-2 cursor-pointer hover:bg-gray-600 transition flex flex-col justify-start h-28 overflow-hidden ${isToday ? 'ring-2 ring-[#a34e36] bg-[#2a201c]' : ''}`;

            // Render Số ngày (Nếu là Today thì tô màu khác biệt)
            let dateColor = isToday ? 'text-[#e5d1b3] font-black text-lg bg-[#a34e36] px-2 rounded inline-block shadow' : 'text-[#9aadc2] font-semibold';
            let dateHTML = `<div class="text-right z-10"><span class="${dateColor}">${i}</span></div>`;

            // Render Logo ẩn dưới background (Dành riêng cho Today)
            let logoHTML = '';
            if (isToday) {
                // Nhúng nguyên logo vào giữa ô, làm mờ đi 1 chút để không che mất Icon
                logoHTML = `<img src="/img/logo.png" alt="Today" class="absolute top-1/2 left-1/2 transform -translate-x-1/2 -translate-y-1/2 w-16 h-16 opacity-40 pointer-events-none z-0 filter drop-shadow-lg">`;
            }

            // Render Icon (To ra và Căn giữa ô)
            let iconsHTML = `<div class="flex flex-1 gap-4 justify-center items-center text-3xl z-10">`;
            if (cellData?.hasEvent) {
                iconsHTML += `<i class="fas fa-exclamation-circle text-orange-500 drop-shadow-md" title="Sự kiện"></i>`;
            }
            if (cellData?.hasNote) {
                // Đổi icon note sang dạng vuông giống ảnh mẫu của bạn
                iconsHTML += `<i class="fas fa-sticky-note text-blue-400 drop-shadow-md" title="Ghi chú"></i>`;
            }
            iconsHTML += `</div>`;

            cell.innerHTML = dateHTML + logoHTML + iconsHTML;

            // Bắt sự kiện click mở bảng (truyền date vào để biết đang bấm ngày nào)
            cell.addEventListener('click', () => openModal(fullDateStr, i, cellData, new Date(year, month, i)));
            grid.appendChild(cell);
        }

        // 5. Render các ô trống ở cuối cho đủ hàng
        const totalCells = startDay + lastDay;
        const remaining = (Math.ceil(totalCells / 7) * 7) - totalCells;
        for (let i = 0; i < remaining; i++) {
            const emptyCell = document.createElement('div');
            emptyCell.className = 'bg-[#1a1c23] cell-border border p-2 opacity-40';
            grid.appendChild(emptyCell);
        }
    }

    // Gắn logic cho các Nút chức năng
    document.getElementById('prevBtn').addEventListener('click', () => {
        currentViewDate.setMonth(currentViewDate.getMonth() - 1);
        renderCalendar();
    });

    document.getElementById('nextBtn').addEventListener('click', () => {
        currentViewDate.setMonth(currentViewDate.getMonth() + 1);
        renderCalendar();
    });

    document.getElementById('todayBtn').addEventListener('click', () => {
        currentViewDate = new Date(); // Reset về ngày hôm nay
        renderCalendar();
    });

    // Hàm mở Modal
    function openModal(dateStr, dateNum, cellData, selectedDateObj) {
        if (!dateNum) return;

        // Reset thời gian về 0h0m0s để so sánh chính xác ngày với realToday
        const todayZeroTime = new Date(realToday.getFullYear(), realToday.getMonth(), realToday.getDate());
        const isPast = selectedDateObj < todayZeroTime;

        const monthNames = ["1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12"];
        document.getElementById('modalDateTitle').innerText = `Ngày ${dateNum} Tháng ${monthNames[selectedDateObj.getMonth()]}, ${selectedDateObj.getFullYear()}`;

        const now = new Date();
        document.getElementById('modalCurrentTime').innerText = `Tạo lúc: ${now.getHours().toString().padStart(2, '0')}:${now.getMinutes().toString().padStart(2, '0')}`;

        eventPanel.classList.remove('hidden-panel', 'full-width');
        notePanel.classList.remove('hidden-panel', 'full-width');
        pastDateWarning.classList.add('hidden');

        if (isPast) {
            pastDateWarning.classList.remove('hidden');
            if (!cellData?.hasEvent) {
                eventPanel.classList.add('hidden-panel');
                notePanel.classList.add('full-width');
            }
        } else {
            if (cellData?.hasEvent && !cellData?.hasNote) {
                notePanel.classList.add('hidden-panel');
                eventPanel.classList.add('full-width');
            } else if (!cellData?.hasEvent && cellData?.hasNote) {
                eventPanel.classList.add('hidden-panel');
                notePanel.classList.add('full-width');
            }
        }

        modal.classList.remove('hidden');
    }

    // Logic Đóng Modal
    const closeModal = () => modal.classList.add('hidden');
    document.getElementById('closeModalBtn').addEventListener('click', closeModal);
    document.getElementById('cancelModalBtn').addEventListener('click', closeModal);

    // Logic Bật/Tắt Form Gmail
    function setupNotificationToggle(checkboxId, optionsId, timeInputId) {
        const checkbox = document.getElementById(checkboxId);
        const options = document.getElementById(optionsId);
        const timeInput = document.getElementById(timeInputId);

        checkbox.addEventListener('change', (e) => {
            if (e.target.checked) {
                options.classList.remove('hidden');
                options.classList.add('flex');

                const now = new Date();
                const minTime = `${now.getHours().toString().padStart(2, '0')}:${now.getMinutes().toString().padStart(2, '0')}`;
                timeInput.min = minTime;
            } else {
                options.classList.add('hidden');
                options.classList.remove('flex');
            }
        });
    }

    setupNotificationToggle('notifyEvent', 'notifyEventOptions', 'eventTime');
    setupNotificationToggle('notifyNote', 'notifyNoteOptions', 'noteTime');

    // Chạy Lần Đầu
    renderCalendar();
});