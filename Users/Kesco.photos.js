var users_photos = {

    has_miniPhoto: false,

    phId: 0,

    paramhImgWidth: 0,
    paramhImgHeight: 0,
    paramhCropWidth: 0,
    paramhCropHeight: 0,
    paramhCropY : 0,
    paramhCropX : 0,

    cropper: null,
    $cropper: $(".cropper"),

    photo_RecordsAdd: {
        form: null
    },

    photo_Print: {
        form: null
    },

    photo_ifrIsLoaded: false,
    photos_pageId: "",
    photos_userId: 0,
    photos_photoId: 0,

    /*Активация кнопок и создание обьекта crop*/
    displayBtns: function(x) {
        if (x == 0) {
            users_photos.$cropper.cropper("destroy");
            $("#trCreate").hide();
            $("#trCrop").show();
        }
        else {
            $("#trCreate").show();
            $("#trCrop").hide();

            var img = document.getElementById("photo");

            users_photos.$cropper.cropper({
                aspectRatio: 1 / 1,
                aspectRatio: 1 / 1,
                rotatable: false,
                scalable: false,
                zoomable: false,
                zoomOnTouch: false,
                zoomOnWheel: false,
                crop: function (e) {
                    users_photos.paramhImgWidth = img.width;
                    users_photos.paramhImgHeight = img.height; users_photos.paramhCropWidth = e.detail.width;
                    users_photos.paramhCropHeight = e.detail.height;
                    users_photos.paramhCropY = e.detail.y;
                    users_photos.paramhCropX = e.detail.x;
                }
            });

            users_photos.cropper = users_photos.$cropper.data("cropper");
            users_photos.$cropper.cropper("enable");
        }
    },

    /*Удаление мини-фото*/
    deleteCrop: function() {
        if (!window.confirm('Удалить мини-фотографию?'))
            return;
        cmd('cmd', 'DeleteCrop');
    },

    /*Создание мини-фото*/
    crop: function() {
        users_photos.$cropper.cropper("destroy");
        cmdasync('cmd', 'Crop', 'ImgWidth', users_photos.paramhImgWidth, 'ImgHeight', users_photos.paramhImgHeight, 'CropWidth', users_photos.paramhCropWidth, 'CropHeight', users_photos.paramhCropHeight, 'CropX', users_photos.paramhCropX, 'CropY', users_photos.paramhCropY, 'phId', users_photos.phId);
    },

    /*Отображение фото*/
    showPhoto: function(phId) {
        if (phId != 0) {
            document.all("photo").src = "photo.ashx?w=300&phId=" + phId;
            $('#btnPrintPass').show();
            $('#btnPrintPhoto').show();
        }
    },

    /*Открытие окна добавления или изменения фото*/
    photo_RecordsAdd: function(titleForm, pageId, userId, photoId) {
        if (titleForm && titleForm != "") var title = titleForm;

        if (pageId && pageId != "" && userId && userId != "" && photoId && photoId != "") {
            users_photos.photos_pageId = pageId;
            users_photos.photos_userId = userId;
            users_photos.photos_photoId = photoId;
        } else {
            users_photos.photos_pageId = "";
            users_photos.photos_userId = 0;
            users_photos.photos_photoId = 0;
        }

        var idContainer = "divPhotoAdd";
        var idFrame = "ifrPhoto";
        var width = 590; var height = 571;

        if (null == users_photos.photo_RecordsAdd.form) {
            var onOpen = function () {
                if (!users_photos.photo_ifrIsLoaded) {
                    $("#" + idFrame).attr('src', "AddPhoto.aspx?idpp=" + users_photos.photos_pageId + "&uId=" + users_photos.photos_userId + "&phId=" + users_photos.photos_photoId);
                    users_photos.photo_ifrIsLoaded = true;
                }
            };
            var onClose = function () { users_photos.photos_Records_Close(null, 0); };
            var buttons = null;

            users_photos.photo_RecordsAdd.form = v4_dialog(idContainer, $("#" + idContainer), title, width, height, onOpen, onClose, buttons);
        }

        $("#" + idContainer).dialog("option", "title", title);
        $("#" + idContainer).dialog({
            resize: function (event, ui) {
                v4_setDialogFrameSize(idFrame, idContainer);
            }
        });

        users_photos.photo_RecordsAdd.form.dialog("open");
        v4_setDialogFrameSize(idFrame, idContainer);
        $("#divProgressBar").show();
    },

    /*Закрытие окна добавления фото*/
    photos_Records_Close: function (ifrIdp, addFocus, reload) {

        if (null == users_photos.photo_RecordsAdd.form) return;
        if (ifrIdp == null) {
            var p_idp = $("#ifrPhoto")[0].contentWindow.idp;
            v4_closeIFrameSrc("ifrPhoto", p_idp);
        }

        users_photos.photo_RecordsAdd.form.dialog("close");
        users_photos.photo_RecordsAdd.form = null;
        users_photos.photo_ifrIsLoaded = false;

        if (addFocus != "") {
            $('#' + addFocus).focus();
        }

        if (reload == 1) {
            if (typeof window.location.reload === "function")
                window.location.reload();
            else
                location.href = location.href;
        }
    },

    /*Изменения размеров фрейма*/
    setIframeHeight: function() {
        $('#ifrPhoto').height($('#divPhotoAdd').height());
    },

    photo_Print: function(title, pid, userId) {
        var idContainer = "divPhotoParam";

        if (null == users_photos.photo_Print.form) {
            var width = 560;
            var height = 150;
            var onOpen = function () { users_photos.openPhoto_Print(); };
            var onClose = function () { users_photos.closePhoto_Print(); };
            var buttons = null;
            users_photos.photo_Print.form = v4_dialog(idContainer, $("#" + idContainer), title, width, height, onOpen, onClose, buttons);
        }

        $("#" + idContainer).dialog("option", "title", title);
        users_photos.photo_Print.form.dialog("open");
    },

    closePhoto_Print: function() {
        if (null != users_photos.photo_Print.form) {
            users_photos.photo_Print.form.dialog("close");
            users_photos.photo_Print.form = null;
        }
    },

    openPhoto_Print: function() {
        if (null != users_photos.photo_Print.form) {

        }
    },

    getPrintQuery: function(reportServer, id, phId, dt) {
        var rptName = 'Photo3x4Color';
        if (document.all('phFormat')[1].checked) rptName = "Photo45x6Color";
        var url = reportServer + "?/INVENTORY/" + rptName + "&rc:parameters=false&rs:ClearSession=true";

        url += "&Id=" + id;
        url += "&phId=" + phId;
        url += "&cnt=" + $('#efCount_0').val();
        url += "&DT=" + dt;
        var params = "menubar=no,location=no,resizable=yes,scrollbars=yes,status=yes";
        window.open(url, "_blank", params); 
    }

}

