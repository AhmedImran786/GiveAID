document.addEventListener('DOMContentLoaded', function () {
    // 1. Auto-dismiss TempData alerts after 5 seconds
    const alerts = document.querySelectorAll('.ga-auto-dismiss');
    alerts.forEach(function (alertEl) {
        setTimeout(function () {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alertEl);
            if (bsAlert) {
                bsAlert.close();
            }
        }, 5000);
    });

    // 2. Loading indicator on form submission (when client-side validation passes)
    document.querySelectorAll('form.ga-loading-form').forEach(function (form) {
        form.addEventListener('submit', function () {
            if (typeof $(form).valid === 'function' && !$(form).valid()) {
                return;
            }
            const submitBtn = form.querySelector('button[type="submit"]');
            if (submitBtn && !submitBtn.classList.contains('btn-loading')) {
                submitBtn.classList.add('btn-loading');
                const loadingText = submitBtn.getAttribute('data-loading-text') || 'Processing...';
                submitBtn.innerHTML = `<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>${loadingText}`;
            }
        });
    });
});