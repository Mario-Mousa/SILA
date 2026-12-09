window.silaSetLanguage = function (lang) {
    if (lang !== 'ar' && lang !== 'en') return;
    try {
        localStorage.setItem('sila_lang', lang);
        sessionStorage.removeItem('sila_lang_sync');
    } catch (e) {}
    document.cookie = '.AspNetCore.Culture=' + encodeURIComponent('c=' + lang + '|uic=' + lang) + '; path=/; max-age=31536000; SameSite=Lax';
    window.location.reload();
};

document.addEventListener('DOMContentLoaded', function () {
    const validationSummary = document.querySelector('.validation-summary:not(:empty)');
    if (validationSummary) {
        validationSummary.setAttribute('tabindex', '-1');
        validationSummary.focus();
    }

    document.querySelectorAll('form').forEach(form => {
        form.addEventListener('submit', function () {
            setTimeout(() => {
                const firstInvalid = form.querySelector('.input-validation-error');
                if (firstInvalid) {
                    firstInvalid.focus();
                }
            }, 50);
        });
    });

    document.querySelectorAll('.alert.auto-dismiss').forEach(alert => {
        setTimeout(() => {
            const bsAlert = new bootstrap.Alert(alert);
            bsAlert.close();
        }, 6000);
    });
});
