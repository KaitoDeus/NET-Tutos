(function () {
    'use strict';

    const savedTheme = localStorage.getItem('theme') || localStorage.getItem('nettutos-theme');
    const prefersDark = window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;
    const theme = savedTheme === 'light' || savedTheme === 'dark' ? savedTheme : (prefersDark ? 'dark' : 'light');
    document.documentElement.setAttribute('data-bs-theme', theme);

    const savedCulture = (localStorage.getItem('nettutos-culture') || '').toLowerCase();
    const isEn = savedCulture ? savedCulture.startsWith('en') : ((navigator.language || '').toLowerCase().startsWith('en'));
    document.documentElement.lang = isEn ? 'en' : 'vi';

    if (!isEn) {
        document.title = 'Ngoại tuyến | NET-Tutos';
        document.getElementById('statusLabel').textContent = 'Ngoại tuyến · Không có kết nối';
        document.getElementById('offlineTitle').textContent = 'Không thể tải trang';
        document.getElementById('offlineDesc').textContent = 'Trang chưa được lưu offline hoặc thiết bị hiện không có kết nối Internet.';
        document.getElementById('retryLabel').textContent = 'Thử lại';
        document.getElementById('homeLabel').textContent = 'Về trang chủ';
    }

    function handleRetry() {
        const btn = document.getElementById('btnRetry');
        const label = isEn ? 'Retrying...' : 'Đang thử lại...';
        if (btn) {
            btn.disabled = true;
            btn.innerHTML = '<span class="spinner" aria-hidden="true"></span><span>' + label + '</span>';
        }
        setTimeout(function () {
            window.location.reload();
        }, 350);
    }

    document.getElementById('btnRetry')?.addEventListener('click', handleRetry);

    window.addEventListener('online', function () {
        const dot = document.getElementById('statusDot');
        const status = document.getElementById('statusLabel');
        const btn = document.getElementById('btnRetry');
        if (dot) dot.classList.add('is-online');
        if (status) status.textContent = isEn ? 'Connection restored' : 'Đã khôi phục kết nối';
        if (btn) {
            btn.textContent = isEn ? 'Reloading...' : 'Đang tải lại...';
            btn.style.background = '#10b981';
            btn.style.borderColor = '#10b981';
        }
        setTimeout(function () {
            window.location.reload();
        }, 400);
    });
})();
