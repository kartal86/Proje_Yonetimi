// ══════════════════════════════════════
// TaskFlow — Genel UI JavaScript
// jQuery YOK — Vanilla JS
// ══════════════════════════════════════

// Sidebar toggle (mobil)
function toggleSidebar() {
    const sidebar = document.getElementById('sidebar');
    const overlay = document.getElementById('sidebarOverlay');
    sidebar.classList.toggle('open');
    overlay.style.display = sidebar.classList.contains('open') ? 'block' : 'none';
}

// Bildirim dropdown toggle
function toggleNotifications() {
    const dropdown = document.getElementById('notifDropdown');
    dropdown.classList.toggle('show');
}

// Kullanıcı değiştirme
function changeUser(userId) {
    // Sayfayı yeniden yükle — aktif kullanıcıyı query string ile gönder
    const url = new URL(window.location.href);
    url.searchParams.set('userId', userId);
    window.location.href = url.toString();
}

// Sayfa dışına tıklayınca dropdown'ı kapat
document.addEventListener('click', function (e) {
    const notifBtn = document.getElementById('notifBtn');
    const notifDropdown = document.getElementById('notifDropdown');
    if (notifBtn && notifDropdown && !notifBtn.contains(e.target) && !notifDropdown.contains(e.target)) {
        notifDropdown.classList.remove('show');
    }
});

// Sayfa yüklendiğinde animasyonları tetikle
document.addEventListener('DOMContentLoaded', function () {
    // Bar chart animasyonu
    document.querySelectorAll('.bar-item .bar').forEach(function (bar) {
        const height = bar.getAttribute('data-height');
        if (height) {
            setTimeout(function () { bar.style.height = height; }, 100);
        }
    });
});
