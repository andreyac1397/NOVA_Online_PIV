// ===========================================================
//  JS PARA PANTALLA DE USUARIOS - NOVA ONLINE
// ===========================================================

document.addEventListener("DOMContentLoaded", function () {

    const filtroInput = document.querySelector("#filtroUsuarios");
    const tipoSelect = document.querySelector("#tipoUsuarios");
    const formFiltros = document.querySelector("#formFiltrosUsuarios");

    // ENTER ejecuta el filtro
    if (filtroInput) {
        filtroInput.addEventListener("keypress", function (e) {
            if (e.key === "Enter") {
                formFiltros.submit();
            }
        });
    }

    // Cambio de tipo automáticamente filtra
    if (tipoSelect) {
        tipoSelect.addEventListener("change", function () {
            formFiltros.submit();
        });
    }

    // Efectos visuales
    const inputs = document.querySelectorAll("input[type=text], select");

    inputs.forEach(inp => {
        inp.addEventListener("focus", function () {
            this.style.boxShadow = "0 0 6px rgba(52,152,219,0.4)";
            this.style.borderColor = "#3498db";
        });

        inp.addEventListener("blur", function () {
            this.style.boxShadow = "none";
            this.style.borderColor = "#ccc";
        });
    });

    // Confirmación suave para inactivar usuario
    const inactivarBtns = document.querySelectorAll(".btn-inactivar");

    inactivarBtns.forEach(btn => {
        btn.addEventListener("click", function (e) {
            const confirmar = confirm("¿Desea inactivar este usuario?");
            if (!confirmar) e.preventDefault();
        });
    });

});
