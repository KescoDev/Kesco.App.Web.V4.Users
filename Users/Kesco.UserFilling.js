var user_filling = {

    confirmDelete: function () {
        if (confirm("Вы уверены, что хотите удалить замещение?"))
            cmd("cmd", "Delete");
    }


}