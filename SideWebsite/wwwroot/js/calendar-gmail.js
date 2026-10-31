/**
 * Xử lý logic gửi email từ Lịch (Calendar)
 */
document.addEventListener('DOMContentLoaded', function () {
    const sendEmailBtn = document.getElementById('sendEmailBtn'); // Nút bấm gửi mail (nếu có trên giao diện modal)

    if (!sendEmailBtn) return;

    sendEmailBtn.addEventListener('click', async function () {
        // 1. Lấy dữ liệu từ form
        const recipientInput = document.getElementById('emailRecipients').value.trim(); // Ô nhập người nhận
        const subject = document.getElementById('emailSubject').value.trim();
        const content = document.getElementById('emailContent').value.trim();
        const sendTime = document.getElementById('eventTime')?.value || null; // Thời gian hẹn giờ (nếu có)

        // 2. Validate phía Client
        if (!recipientInput) {
            alert('Vui lòng nhập ít nhất một địa chỉ email người nhận.');
            return;
        }

        // Tách danh sách email theo dấu phẩy và loại bỏ khoảng trắng thừa
        const rawEmails = recipientInput.split(',').map(e => e.trim()).filter(e => e.length > 0);

        // Validate định dạng email cơ bản
        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        const invalidEmails = rawEmails.filter(email => !emailRegex.test(email));

        if (invalidEmails.length > 0) {
            alert(`Các email sau không hợp lệ: ${invalidEmails.join(', ')}`);
            return;
        }

        if (!subject) {
            alert('Vui lòng nhập tiêu đề email.');
            return;
        }

        // Lấy Anti-Forgery Token bảo mật của ASP.NET Core
        const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
        if (!token) {
            alert('Không tìm thấy mã xác thực chống giả mạo.');
            return;
        }

        // 3. Đóng gói dữ liệu gửi lên API
        const formData = new FormData();
        formData.append('recipients', JSON.stringify(rawEmails)); // Gửi dạng chuỗi JSON danh sách email
        formData.append('subject', subject);
        formData.append('content', content);
        if (sendTime) {
            formData.append('sendTime', sendTime);
        }

        // 4. Gửi request đến Controller
        const button = this;
        button.disabled = true;
        button.innerText = 'Đang gửi...';

        try {
            const response = await fetch('/Home/SendCalendarEmail', {
                method: 'POST',
                headers: {
                    'RequestVerificationToken': token,
                    'Accept': 'application/json'
                },
                body: formData
            });

            const result = await response.json().catch(() => ({}));

            if (!response.ok || result.success === false) {
                alert(result.message || 'Không thể gửi email.');
                return;
            }

            alert('Đã gửi email thành công!');
            // Có thể đóng modal hoặc reset form tại đây nếu cần
        } catch (error) {
            console.error('Lỗi gửi email:', error);
            alert('Đã xảy ra lỗi kết nối khi gửi email. Vui lòng thử lại sau.');
        } finally {
            button.disabled = false;
            button.innerText = 'Gửi email';
        }
    });
});