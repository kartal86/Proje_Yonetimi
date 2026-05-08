// ══════════════════════════════════════
// TaskFlow — Kanban Sürükle-Bırak (Drag & Drop)
// HTML5 Drag & Drop API — jQuery YOK
// ══════════════════════════════════════

let draggedCard = null;

// Sürükleme başladığında
function handleDragStart(e) {
    draggedCard = e.target.closest('.kanban-card');
    draggedCard.classList.add('dragging');
    e.dataTransfer.effectAllowed = 'move';
    e.dataTransfer.setData('text/plain', draggedCard.dataset.taskId);
}

// Sürükleme bittiğinde
function handleDragEnd(e) {
    if (draggedCard) {
        draggedCard.classList.remove('dragging');
        draggedCard = null;
    }
    // Tüm kolonlardan drag-over sınıfını kaldır
    document.querySelectorAll('.kanban-column').forEach(function (col) {
        col.classList.remove('drag-over');
    });
}

// Kolonun üzerine gelince
function handleDragOver(e) {
    e.preventDefault();
    e.dataTransfer.dropEffect = 'move';
    var column = e.target.closest('.kanban-column');
    if (column) column.classList.add('drag-over');
}

// Kolondan ayrılınca
function handleDragLeave(e) {
    var column = e.target.closest('.kanban-column');
    if (column && !column.contains(e.relatedTarget)) {
        column.classList.remove('drag-over');
    }
}

// Bırakıldığında
function handleDrop(e) {
    e.preventDefault();
    var column = e.target.closest('.kanban-column');
    if (!column || !draggedCard) return;

    column.classList.remove('drag-over');
    var newStatus = column.dataset.status;
    var taskId = draggedCard.dataset.taskId;

    // Kartı yeni kolona ekle
    var cardsContainer = column.querySelector('.kanban-cards');
    cardsContainer.appendChild(draggedCard);

    // Kolon sayaçlarını güncelle
    updateColumnCounts();

    // Sunucuya AJAX ile bildir
    fetch('/Kanban/UpdateStatus', {
        method: 'POST',
        headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
        body: 'taskId=' + taskId + '&status=' + newStatus
    }).then(function (response) {
        if (!response.ok) {
            console.error('Durum güncellenemedi');
        }
    }).catch(function (err) {
        console.error('Hata:', err);
    });
}

// Kolon sayaçlarını güncelle
function updateColumnCounts() {
    document.querySelectorAll('.kanban-column').forEach(function (col) {
        var count = col.querySelectorAll('.kanban-card').length;
        var badge = col.querySelector('.count');
        if (badge) badge.textContent = count;
    });
}

// Proje filtresi
function filterProject(projectId) {
    var url = '/Kanban';
    if (projectId) url += '?projectId=' + projectId;
    window.location.href = url;
}
