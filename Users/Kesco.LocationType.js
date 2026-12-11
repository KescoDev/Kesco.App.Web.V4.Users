var users_locationType = {

    markAll: function () {
        var tbl = event.srcElement;
        while (tbl.tagName != 'TABLE') { tbl = tbl.parentElement; }
        var ch = tbl.rows[0].cells[0].children[0].checked;
        for (var i = 1; i < tbl.rows.length; i++) {
            var tr = tbl.rows[i];
            tr.cells[0].children[0].checked = ch;
        }
    },

    getNumbers: function (table) {
        var ids = '';
        if (table == undefined) return '';
        for (var i = 1; i < table.rows.length; i++) {
            var tr = table.rows[i];
            if (tr.cells[0].children[0].checked)
                ids += (ids.length > 0 ? "," : "") + tr.cells[1].innerText;
        }
        return ids;
    },

    move: function () {
        var id1 = users_locationType.getNumbers(document.all("Equipment1"));
        var id2 = users_locationType.getNumbers(document.all("Equipment2"));
        cmdasync('cmd', 'Move', 'id1', id1, 'id2', id2);
    }


}


