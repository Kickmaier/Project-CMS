    window.editorFunctions = {
        getSelection: function (element) {
            return {
        start: element.selectionStart,
    end: element.selectionEnd,
    text: element.value.substring(element.selectionStart, element.selectionEnd)
            };
        }
    };
