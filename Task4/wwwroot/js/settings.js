const list = document.getElementById("moves-list");
function updateIndexes() {
    list.querySelectorAll(".move-row").forEach((row, index) => {
        const input = row.querySelector("input");
        input.name = `Moves[${index}]`;
        input.id = `Moves_${index}`;
        row.querySelector('button[name=index]').value = index;
    });
}

new Sortable(list, {
    draggable: ".move-row",
    handle: ".drag-handle", 
    animation: 150,
    onEnd: updateIndexes
});

list.closest("form").addEventListener("submit", updateIndexes);


