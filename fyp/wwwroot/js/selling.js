var dataTable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#myTable').DataTable({
        "ajax": {
            url: '/admin/AdminSelling/getall'

        },
        "columns": [
            { data: 'id', "width": "15%" },
            { data: 'email', "width": "15%" },
            { data: 'weight', "width": "10%" },
            { data: 'productPurity', "width": "10%" },
           { data: 'applicationSlot.date', "width": "10%" },
            { data: 'applicationSlot.time', "width": "10%" }

          

        ]
    });

}






