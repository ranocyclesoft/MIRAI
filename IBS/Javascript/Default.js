function EmptyCheck(inputelement, customHeadMessage) {

    var Msg = customHeadMessage + " must be filled in.";
    try {
        alert(document.getElementById('ContentPlaceHolder1_txtUsername').value + "OK");
        var _ie = document.getElementById("'" + inputelement + "'").value;


        var _ien = _ie.name;
        alert(_ien + 'this ien');
        if (_ie.length > 0) {
            if (_ie.replace(/\s+/g, 'X').length > 0) {
                return true;
            }
        }
        return false;
    } catch (e) {
        Msg = e.message;

    }
    alert(Msg);
    return false;
    //document.getElementById(inputelement.split('_') + 'vsErrorMessage').setAttribute('value', Msg);
}
