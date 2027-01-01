// Kanvas Kütüphane

(function () {
    'use strict';

    // Türkçe aramada I, İ, ı ve i aynı harf sayılır.
    function normalize(text) {
        return text.toLocaleLowerCase('tr').replace(/ı/g, 'i');
    }

    // Tablo arama ve süzme:
    //   <input data-table-search="#tablo">
    //   <select data-table-filter="#tablo" data-filter-key="status">  ->  <tr data-status="active overdue">
    function applyTableFilters(table) {
        const selector = '#' + table.id;
        const search = document.querySelector(`[data-table-search="${selector}"]`);
        const filters = document.querySelectorAll(`[data-table-filter="${selector}"]`);
        const term = search ? normalize(search.value.trim()) : '';

        table.querySelectorAll('tbody tr').forEach(row => {
            const matchesSearch = normalize(row.textContent).includes(term);
            const matchesFilters = [...filters].every(filter => {
                const value = row.dataset[filter.dataset.filterKey];
                return !filter.value || value === filter.value || value.split(' ').includes(filter.value);
            });
            row.hidden = !(matchesSearch && matchesFilters);
        });
    }

    document.querySelectorAll('[data-table-search], [data-table-filter]').forEach(control => {
        const table = document.querySelector(control.dataset.tableSearch || control.dataset.tableFilter);
        if (!table) return;
        control.addEventListener('input', () => applyTableFilters(table));
        // Tarayıcı geri dönüşte eski arama değerini korursa tablo da ona uysun.
        window.addEventListener('pageshow', () => applyTableFilters(table));
    });

    // Şifre göster/gizle
    document.querySelectorAll('[data-toggle-password]').forEach(button => {
        button.addEventListener('click', () => {
            const input = document.querySelector(button.dataset.togglePassword);
            const show = input.type === 'password';
            input.type = show ? 'text' : 'password';
            button.setAttribute('aria-pressed', show);
            button.querySelector('i').className = show ? 'fas fa-eye-slash' : 'fas fa-eye';
        });
    });

    // Onay ve çift gönderim koruması. Doğrulama hatası olan form buraya defaultPrevented olarak gelir;
    // düğmesi kilitlenmez.
    document.addEventListener('submit', event => {
        const form = event.target;
        if (event.defaultPrevented) return;
        if (form.dataset.confirm && !window.confirm(form.dataset.confirm)) {
            event.preventDefault();
            return;
        }
        if (form.method === 'post') {
            form.querySelectorAll('button[type="submit"]').forEach(button => button.disabled = true);
        }
    });

    window.addEventListener('pageshow', () => {
        document.querySelectorAll('form button[type="submit"]:disabled').forEach(button => button.disabled = false);
    });
})();
