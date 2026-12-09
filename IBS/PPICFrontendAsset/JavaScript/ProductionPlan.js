function ShowMessage(State, Message) {
    $('#Messages').text(Message);
    if (State == '0') {
        $('#Title').text('Success');
    }
    if (State == '1') {
        $('#Title').text('Warning');
    }
    if (State == '2') {
        $('#Title').text('Error');
    }
    $('#ErrorModal').modal('show');
};

var rowCount = 0;

$(document).ready(function () {
    $("#C_Search").on("click", function (event) {
        Table = $("#GridPlan").DataTable();
        $.ajax({
            url: "/api/API_ProductionPlan/GetDataSearch",
            contentType: 'application/json',
            type: "post",
            data: JSON.stringify({
                StartDate: $('#I_StartDatePicker').val(),
                EndDate: $('#I_EndDatePicker').val(),
                SOCode: $('#SOCode').val(),
                MachineCode: $('#MachineCode').val()
            })
        }).done(function (result) {
            Table.clear().draw();
            Table.rows.add(result).draw();
            ShowMessage(1, 'Data Loaded')
        }).fail(function (jqXHR, textStatus, errorThrown) {
            ShowMessage(2, errorThrown)
        });
    });

    $("#GridPlan").DataTable({
        "processing": true,
        "serverSide": false,
        "filter": true,
        "orderMulti": false,
        "pageLength": 10,
        //"ajax": {
        //    "url": "/api/API_ProductionPlan/GetDataSearch",
        //    "type": "POST",
        //    "datatype": "json"
        //},

        "columnDefs":
            [
                {
                    "targets": [0],
                    "orderable": false,
                },
                {
                    "targets": [1],
                    "orderable": false,
                },
                {
                    "targets": [2],
                    "searchable": true,
                    "orderable": false,
                },
                {
                    "targets": [3],
                    "searchable": true,
                    "orderable": false,
                },
                {
                    "targets": [4],
                    "searchable": true,
                    "orderable": false,
                },
                {
                    "targets": [5],
                    "searchable": true,
                    "orderable": false,
                },
                {
                    "targets": [6],
                    "orderable": false,
                },
                {
                    "targets": [7],
                    "orderable": false,
                },
                {
                    "targets": [8],
                    "orderable": false,
                },
                {
                    "targets": [9],
                    "searchable": true,
                    "orderable": false,
                },
                {
                    "targets": [10],
                    "searchable": true,
                    "orderable": false,
                },
                {
                    "targets": [11],
                    "searchable": true,
                    "orderable": false,
                },
                {
                    "targets": [12],
                    "orderable": false,
                },
                {
                    "targets": [13],
                    "orderable": false,
                },
                {
                    "targets": [14],
                    "searchable": true,
                    "orderable": false,
                },
                {
                    "targets": [15],
                    "searchable": true,
                    "orderable": false,
                },
                {
                    "targets": [16],
                    "searchable": true,
                    "orderable": false,
                },
                {
                    "targets": [17],
                    "orderable": false,
                },
                {
                    "targets": [18],
                    "orderable": false,
                },
                {
                    "targets": [19],
                    "orderable": false,
                },
                {
                    "targets": [20],
                    "orderable": false,
                },
                {
                    "targets": [21],
                    "orderable": false,
                },
                {
                    "targets": [22],
                    "orderable": false,
                },
                {
                    "targets": [23],
                    "orderable": false,
                },
                {
                    "targets": [24],
                    "orderable": false,
                },
                {
                    "targets": [25],
                    "orderable": false,
                },
                {
                    "targets": [26],
                    "orderable": false,
                },
            ],
        "order": [1, 'desc'],
        "columns": [
            {
                "defaultContent": "<button class='btn btn-danger remove' Id='C_Delete'; >DELETE</button>",
            },
            { "data": "No", "name": "No", "autoWidth": true },
            { "data": "Process", "name": "Process", "autoWidth": true },
            { "data": "SalesOrder", "name": "SalesOrder", "autoWidth": true },
            { "data": "Customer", "name": "Customer", "autoWidth": true, className: 'editable' },
            { "data": "Product", "name": "Product", "autoWidth": true, className: 'editable' },
            { "data": "StockWH", "name": "StockWH", "autoWidth": true, className: 'editable' },
            { "data": "StockWP", "name": "StockWP", "autoWidth": true, className: 'editable' },
            { "data": "QtySO", "name": "QtySo", "autoWidth": true, className: 'editable' },
            { "data": "MaterialCode", "name": "MaterialCode", "autoWidth": true, className: 'editable' },
            { "data": "MaterialName", "name": "MaterialName", "autoWidth": true, className: 'editable' },
            { "data": "MaterialGrade", "name": "MaterialGrade", "autoWidth": true, className: 'editable' },
            { "data": "Qty", "name": "Qty", "autoWidth": true, className: 'editable' },
            { "data": "Unit", "name": "Unit", "autoWidth": true, className: 'editable' },
            { "data": "ToolingMale", "name": "ToolingMale", "autoWidth": true, className: 'editable' },
            { "data": "ToolingFemale", "name": "ToolingFemale", "autoWidth": true, className: 'editable' },
            { "data": "ToolingChamber", "name": "ToolingChamber", "autoWidth": true, className: 'editable' },
            { "data": "M/C", "name": "M/C", "autoWidth": true, className: 'editable' },
            { "data": "CAV", "name": "CAV", "autoWidth": true, className: 'editable' },
            { "data": "C/T", "name": "C/T", "autoWidth": true, className: 'editable' },
            { "data": "StartDate", "name": "StartDate", "autoWidth": true, className: 'editable' },
            { "data": "StartTime", "name": "StartTime", "autoWidth": true, className: 'editable' },
            { "data": "FinishTime", "name": "FinishTime", "autoWidth": true, className: 'editable' },
            { "data": "FinishDate", "name": "FinishDate", "autoWidth": true, className: 'editable' },
            { "data": "TotalTime", "name": "TotalTime", "autoWidth": true, className: 'editable' },
            { "data": "DeliveryDate", "name": "DeliveryDate", "autoWidth": true, className: 'editable' },
            { "data": "Remarks", "name": "Remarks", "autoWidth": true, className: 'editable' },
        ],
        select: false,
        responsive: false
    });

    var t = $('#GridPlan').DataTable();
    var Getdates = new Date().toISOString().slice(0, 10).replaceAll('-', '');
    var today = new Date();

    /*    AddRow*/
    $('#C_Add').on('click', function () {
        var counter = 0;
        if (t.data().count() > 0) {
            counter = parseInt(t.row(parseInt(rowCount) - 1).data().Process.slice(8));
        }
        counter = parseInt(counter) + 1;


        var so = $('#AddSOCode').val();
        var Counts = Getdates.toString().concat(counter.toString().padStart(6, '0'));
        var Stime = today.getHours() + ":00:00";
        var Etime = (today.getHours() + 1) + ":00:00";

        if ($.trim($('#AddSOCode').val()) == '') {
            ShowMessage(1, 'Fill Production SalesOrder First');
        } else {
            t.row.add({
                "No": counter,
                "Process": Counts,
                "SalesOrder": so,
                "Customer": '',
                "Product": '',
                "StockWH": "1",
                "StockWP": "1",
                "QtySO": "1",
                "MaterialCode": '',
                "MaterialName": '',
                "MaterialGrade": '',
                "Qty": "1",
                "Unit": '',
                "ToolingMale": '',
                "ToolingFemale": '',
                "ToolingChamber": '',
                "M/C": '',
                "CAV": '',
                "C/T": '',
                "StartDate": Getdates,
                "StartTime": Stime,
                "FinishTime": Etime,
                "FinishDate": Getdates,
                "TotalTime": "1",
                "DeliveryDate": Getdates,
                "Remarks": ''
            }).draw();
            rowCount = parseInt(rowCount) + 1;
        }
    });

    /*    RemoveRow*/
    $('#GridPlan').on('click', '.remove', function () {
        var table = $('#GridPlan').DataTable();
        table
            .row($(this).parents('tr'))
            .remove()
            .draw();
        rowCount = parseInt(rowCount) - 1;
    });

   

    /*    InlineChange*/
    $('#GridPlan').on('click', 'td.editable', function (e) {
        e.preventDefault();
        if (e.target.localName != 'input') {
            let row = e.target._DT_CellIndex.row
            let col = e.target._DT_CellIndex.column
            if (!e.target.children.length) {
                e.target.innerHTML = `<input id="${row}-${col}" type="text" class="editor" value="${e.target.innerHTML}">`
            }
        }
    })

    $('#GridPlan').on('mouseleave', 'td.editable', function (e) {
        e.preventDefault()
        if (e.target.localName != 'input') {
            let row = e.target._DT_CellIndex.row
            let col = e.target._DT_CellIndex.column
            t.cell(row, col).data(e.target.firstElementChild.value).draw(false)
        }
    })

});



