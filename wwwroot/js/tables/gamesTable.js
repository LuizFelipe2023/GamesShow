$(document).ready(function () {
    $('#gamesTable').DataTable({
        pageLength: 10,
        responsive: true,
        dom: '<"d-flex justify-content-between align-items-center mb-3"l f>rt<"d-flex justify-content-between align-items-center mt-3"i p>',
        language: {
            search: "Buscar:",
            lengthMenu: "Mostrar _MENU_ registros",
            info: "Mostrando _START_ até _END_ de _TOTAL_ jogos",
            infoEmpty: "Nenhum registro disponível",
            infoFiltered: "(filtrado de _MAX_ total de jogos)",
            paginate: {
                next: "Próximo",
                previous: "Anterior"
            },
            zeroRecords: "Nenhum jogo encontrado"
        }
    });
});