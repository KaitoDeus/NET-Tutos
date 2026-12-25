// Declarative event delegates replacing inline HTML event attributes for stricter CSP compliance.
(function () {
    'use strict';

    document.addEventListener('change', function (event) {
        const el = event.target.closest('[data-auto-submit="true"]');
        if (el && el.form) {
            el.form.submit();
        }
    });

    document.addEventListener('submit', function (event) {
        const form = event.target;
        if (!(form instanceof HTMLFormElement)) return;

        const confirmMsg = form.getAttribute('data-confirm');
        if (confirmMsg && !window.confirm(confirmMsg)) {
            event.preventDefault();
            return;
        }

        if (form.getAttribute('data-verify-cert-form') === 'true') {
            event.preventDefault();
            const input = document.getElementById('searchCode');
            const code = input ? input.value.trim() : '';
            if (code) {
                window.location.href = '/verify-certificate/' + encodeURIComponent(code);
            }
        }
    });

    document.addEventListener('click', function (event) {
        const target = event.target.closest('[data-csp-action]');
        if (!target) return;

        const action = target.getAttribute('data-csp-action');
        if (action === 'click-id') {
            const targetId = target.getAttribute('data-target-id');
            if (targetId) document.getElementById(targetId)?.click();
        } else if (action === 'command-palette' && typeof window.openCommandPaletteModal === 'function') {
            window.openCommandPaletteModal();
        } else if (action === 'mobile-notifications' && typeof window.openMobileNotifications === 'function') {
            window.openMobileNotifications();
        } else if (action === 'print') {
            window.print();
        } else if (action === 'copy-portfolio' && typeof window.copyPortfolioUrl === 'function') {
            window.copyPortfolioUrl();
        } else if (action === 'copy-snippet' && typeof window.copyCodeSnippet === 'function') {
            window.copyCodeSnippet();
        } else if (action === 'streak-checkin' && typeof window.doPageCheckIn === 'function') {
            window.doPageCheckIn();
        } else if (action === 'telemetry-load' && typeof window.loadTelemetry === 'function') {
            window.loadTelemetry(target.getAttribute('data-arg') === 'true');
        }
    });
})();
