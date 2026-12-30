document.addEventListener("DOMContentLoaded", function () {
    const selectAll = document.getElementById("selectAll");
    const rowSelects = Array.from(document.querySelectorAll(".row-select"));
    const actionButtons = Array.from(document.querySelectorAll("button[name='action']"));

    if (selectAll === null) {
        return;
    }

    function updateToolbar() {
        const selectedCount = rowSelects.filter(checkbox => checkbox.checked).length;
        actionButtons.forEach(button => button.disabled = selectedCount === 0);
    }

    selectAll.addEventListener("change", function () {
        rowSelects.forEach(checkbox => checkbox.checked = selectAll.checked);
        updateToolbar();
    });

    rowSelects.forEach(checkbox => {
        checkbox.addEventListener("change", function () {
            const selectedCount = rowSelects.filter(item => item.checked).length;
            selectAll.checked = selectedCount === rowSelects.length && rowSelects.length > 0;
            selectAll.indeterminate = selectedCount > 0 && selectedCount < rowSelects.length;
            updateToolbar();
        });
    });

    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(element => {
        new bootstrap.Tooltip(element);
    });

    updateToolbar();
});
