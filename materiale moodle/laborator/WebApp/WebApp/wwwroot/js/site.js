document.addEventListener('DOMContentLoaded', function() {
    const elems = document.querySelectorAll('.modal');
    const instances = M.Modal.init(elems, {});
});

$(document).ready(function(){
    $('.modal').modal();
});

$(document).on('submit', 'form.modal-form', function (e) {
    e.preventDefault();
    const $form = $(this);
    const $modalDiv = $form.closest('.modal');

    $.ajax({
        url: $form.attr('action'),
        type: 'POST',
        data: $form.serialize(),
        success: function (response) {
            const instance = M.Modal.getInstance($modalDiv[0]);
            if (instance) {
                instance.close();
            }
            location.reload();
        },
        error: function (xhr) {
            // Daca primim componenta cu erori ca modelul este invalid inlocuim HTML-ul
            if (xhr.status === 400) {
                $modalDiv.html(xhr.responseText);
                $.validator.unobtrusive.parse($modalDiv);
                const instance = M.Modal.getInstance($modalDiv[0]);
                if (instance) {
                    instance.open();
                }
            } else {
                alert("An unexpected error occurred.");
            }
        }
    });
});