// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


document.querySelectorAll('.service-photo[data-fallback]').forEach((image) => {
    image.addEventListener('error', () => {
        image.onerror = null;
        image.src = image.dataset.fallback;
    }, { once: true });
});

