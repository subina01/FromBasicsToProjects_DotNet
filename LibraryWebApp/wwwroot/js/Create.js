
let copyCount = 0;

function addCopy() {
    copyCount++;
    document.getElementById('totalCopies').value = copyCount;
    document.getElementById('availableCopies').value = copyCount;
}

document.addEventListener('DOMContentLoaded', function () {
    const totalInput = document.getElementById('totalCopies');
    const availableInput = document.getElementById('availableCopies');

    copyCount = parseInt(totalInput?.value || 0);
    totalInput.value = copyCount;
    availableInput.value = copyCount;
}
);
