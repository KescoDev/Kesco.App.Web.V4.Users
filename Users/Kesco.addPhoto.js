var users_addPhoto = {

	selImg: function (e) {

		if (!$('#photo').is(':visible'))
			$('#photo').show();

		$('#tdSize').text("");
		$('#tdAdditionalInfo').html("");

		var reader = new FileReader();
		reader.onload = function (e) {
			$("#photo").attr("src", e.target.result);
		}
		reader.readAsDataURL(e.files[0]);
		users_addPhoto.uploadFile(null, null, 1);
	},


	close: function (parentReload) {
		if (parent != null && parent.users_photos != null) parent.users_photos.photos_Records_Close(null, null, parentReload);
	},

	checkError: function (data, check) {

		var existsError = false;

		if (data.Date != null) {
			$("#trPhotoDate").html(data.Date);
			existsError = true;
		} else {
			$("#trPhotoDate").html("");
		}

		if (data.PixelFormat == null)
			$("#trColor").html("<img src='/styles/ok.gif'>");
		else {
			$("#trColor").html(data.PixelFormat);
			existsError = true;
		}

		if (data.Resolution == null)
			$("#trPhotoSize").html("<img src='/styles/ok.gif'>");
		else {
			$("#trPhotoSize").html(data.Resolution);
			existsError = true;
		}

		if (data.Size == null)
			$("#trSize").html("<img src='/styles/ok.gif'>");
		else {
			$("#trSize").html(data.Size);
			existsError = true;
		}

		if (data.Format == null)
			$("#trFormat").html("<img src='/styles/ok.gif'>");
		else {
			$("#trFormat").html(data.Format);
			existsError = true;
		}

		if (data.AdditionalInfo == null)
			$("#tdAdditionalInfo").html("");
		else {
			$("#tdAdditionalInfo").html(data.AdditionalInfo);
			existsError = true;
		}

		if (check == 1) return true;

		return existsError;
	},

	uploadFile: function (date, uid, check) {
		var file = $('#efFile')[0].files[0];
		if (file == null) {
			v4_showMessage("Не выбрана фотография", "Сообщение", 1);
			return;
		}

		if (uid == null)
			uid = Kesco.getQSParamValue("uid");

		if (date == null)
			date = "";

		var formData = new FormData($('#formUpload')[0]);
		formData.append('photo', file);

		$.ajax({
			url: 'photoUploader.ashx?idp=' + encodeURIComponent(idp) + "&date=" + date + "&uid=" + uid + "&check=" + check,
			type: 'POST',
			data: formData,
			cache: false,
			contentType: false,
			processData: false,
			success: function (data) {
				if (!users_addPhoto.checkError(data, check))
					users_addPhoto.close(1);
			},
			error: function (data) {
				v4_showMessage(data.responseText, "Ошибка", 3);
			}
		});
	}
}

$(document).ready(function () {

	if (parent != null) parent.$("#divProgressBar").hide();

});


