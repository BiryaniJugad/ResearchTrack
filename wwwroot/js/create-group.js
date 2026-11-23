// Add / remove member rows on the Create page.
(function () {
    const list = document.getElementById('memberList');
    const addButton = document.getElementById('addMember');
    if (!list || !addButton) return;

    function makeRow() {
        const row = document.createElement('div');
        row.className = 'slot';

        const input = document.createElement('input');
        input.type = 'text';
        input.name = 'Input.MemberNames';
        input.maxLength = 120;
        input.placeholder = 'Member name';

        const remove = document.createElement('button');
        remove.type = 'button';
        remove.className = 'btn-remove';
        remove.title = 'Remove member';
        remove.textContent = '\u00D7';

        row.append(input, remove);
        return row;
    }

    addButton.addEventListener('click', function () {
        const row = makeRow();
        list.appendChild(row);
        const input = row.querySelector('input');
        if (input) input.focus();
    });

    list.addEventListener('click', function (event) {
        const target = event.target;
        if (target instanceof HTMLElement && target.classList.contains('btn-remove')) {
            const row = target.closest('.slot');
            if (row) row.remove();
        }
    });
})();