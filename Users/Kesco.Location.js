$(document).ready(function() {
    $(window).resize(function() {
        users_location.resize();
    });
    users_location.resize();
});

var users_location = {
    location_pageId: "",
    location_loc1: "",
    location_loc2: "",
    location_user: "",
    
    location_ifrIsLoaded: false,

    location_LocType: {
        form: null
    },

    resize: function() {
        var hr = $(window).height();
        var wr = $(window).width();

        if ($('#dialog_divLocationType').height() != null) {
            $('#dialog_divLocationType').height(hr - 6);
            $('#dialog_divLocationType').width(wr - 6);

            $('#divLocationType').height(hr - 6);
            $('#divLocationType').width(wr - 6);
            $('#ifrLocType').height(hr - 35);
            $('#ifrLocType').width(wr - 6);
        }
    },

    location_LocType: function(titleForm, pageId, loc1, loc2, user) {
        if (titleForm && titleForm != "") title = titleForm;

        if (pageId && pageId != "" && loc1 && loc1 != "" && loc2 && loc2 != "" && user && user != "") {
            users_location.location_pageId = pageId;
            users_location.location_loc1 = loc1;
            users_location.location_loc2 = loc2;
            users_location.location_user = user;
        } else {
            users_location.location_pageId = "";
            users_location.location_loc1 = "";
            users_location.location_loc2 = 0;
            users_location.location_user = "";
        }

        var idContainer = "divLocationType";
        var width = 957; var height = 551;

        if (null == users_location.location_LocType.form) {
            var onOpen = function () {
                if (!users_location.location_ifrIsLoaded) {
                    $("#ifrLocType").attr('src', "LocationType.aspx?loc1=" + users_location.location_loc1 + "&loc2=" + users_location.location_loc2 + "&user=" + users_location.location_user);
                    users_location.location_ifrIsLoaded = true;
                }
            };
            var onClose = function () { users_location.location_Close(null, 0); };
            var buttons = null;

            var dialogPostion = { my: "left top", at: "left top", of: window };
            users_location.location_LocType.form = v4_dialog(idContainer, $("#" + idContainer), title, width, height, onOpen, onClose, buttons, dialogPostion);
        }

        $("#divLocationType").dialog("option", "title", title);
        users_location.location_LocType.form.dialog("open");
    },

    location_Close: function (ifrIdp, addFocus) {
        if (null == users_location.location_LocType.form) return;
        if (ifrIdp == null) {
            var location_idp = $("#ifrLocType")[0].contentWindow.idp;
            v4_closeIFrameSrc("ifrLocType", location_idp);
        }
        users_location.location_LocType.form.dialog("close");
        users_location.location_LocType.form = null;
        users_location.location_ifrIsLoaded = false;

        if (addFocus != "") {
            $('#' + addFocus).focus();
        }
        users_location.ResizeDialog(240, 650);
    }, 

    setIframeHeight: function () {
        $('#ifrLocType').height($('#divLocationType').height());
    },

    location_Records_Save: function () {
        cmdasync("cmd", "CloseForm");
    },

    onClearLoc: function () {
        if (document.all("kesLocation").value == "") {
            document.all("btnOK").style.display = "none";
            document.all("btnDel").style.display = "none";
        }
        else {
            document.all("btnOK").style.display = "block";
            document.all("btnDel").style.display = "block";
        }
    },

    resizeDialog: function (dh, dw) {
        var sw = window.screen.availWidth;
        var sh = window.screen.availHeight;
        var twosc = 0;

        if (parseInt(window.dialogLeft) > parseInt(sw)) twosc = parseInt(window.screen.availWidth);

        window.resizeTo(dw, dh);
        window.moveTo(Math.round((sw - dw) / 2 + twosc), Math.round((sh - dh) / 2));
        users_location.resize();
    }

}
