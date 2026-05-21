function validate{
    var nacionalidad = document.getElementById("nacionalidad").value;
    var ocupacion = document.getElementById("ocupacion").value;
    var estadociv = document.getElementById("estado_civil").value;
    var alergias = document.getElementById("alergias").value;
    var padecimiento = document.getElementById("padecimiento").value;

    if (nacionalidad = "option") {
        alert("Por favor, nacionalidad");

        return false;
    }
    return true;

    if (ocupacion = "option") {
        alert("Por favor, seleccione su ocupación");

        return false;
    }
    return true;

    if (estadociv = "option") {
        alert("Por favor, seleccione su estado civil");

        return false;
    }
    return true;

    if (alergias = "option") {
        alert("Por favor, seleccione su estado civil");

        return false;
    }
    return true;

    if (padecimiento = "option") {
        alert("Por favor, seleccione su estado civil");

        return false;
    }
    return true;
}