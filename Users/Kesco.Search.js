var users_search = {
	setDataSize: function () {
		var hWin = $(window).height();
		var hDivSelected = 0;
		var hasSelected = $('#divSelected').css('display');
		if (hasSelected == 'block') {
			hDivSelected = hWin * 0.3;
			$('#divSelected').css({ 'height': hDivSelected + 'px' });
			$('#divEmplSelected').css({ 'height': hDivSelected - 55 + 'px' });
			hDivSelected = $('#divSelected').height();
		}
		var hDivGrid = $(window).height() - hDivSelected - 67;
		$('#divGrid').css({ 'height': hDivGrid + 'px' });
	},

	return: function (id, name) {
		v4_returnValue(id, name);
	},

	returnArray: function (eml) {
		var result = [];
		if (eml) {
			var parsed = ("" + eml).split(String.fromCharCode(30));
			for (var i = 0; i < parsed.length; i++) {
				var item = parsed[i].split(String.fromCharCode(31));
				result[result.length] = { value: item[0], label: item[1] };
			}
		}
		v4_returnValueArray(result);
	},

	choice: function (id, name) {
		cmd('cmd', 'EmplChoice', 'Id', id, 'Name', name);
	},

	choiceDelete: function (id) {
		cmd('cmd', 'EmplChoiceDelete', 'Id', id);
	},

	search: function () {
		var val = $('#tbSearch').val();
		if (IsIE)
			cmdasync('cmd', 'Search', 'Value', val);
		else {
			Kesco.wait(true);
			cmd('cmd', 'Search', 'Value', val);
		}
	}

}

$(document).ready(function () {

	try {
		$("#divMyTreeContainer").resizable({ handles: 'e' });
	} catch (e) { }

	$(window).resize();
	v4_setResizableInDialog();

	/* Умещаем дерево в пределах окна, в зависимости от высоты других элементов (второй параметр), при готовности страницы и при изменении размеров окна */
	v4_treeViewHandleResize('tvUsers');

	$(window).resize(function () {
		v4_treeViewHandleResize('tvUsers');
		users_search.setDataSize();
	});

	setTimeout(function () { $('#tbSearch').focus(); }, 2000);

	setTimeout(function () {
		$('#tbSearch').keypress(function (e) {
			if (e.keyCode == 13) {
				users_search.search();
			}
		});
	}, 0);


});



