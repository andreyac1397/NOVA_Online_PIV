// ===========================================================
//  JS PARA PANTALLA DE PRODUCTOS - NOVA ONLINE
//  Maneja: UX del buscador, animaciones, filtros avanzados
// ===========================================================

document.addEventListener("DOMContentLoaded", function () {

    const filtroInput = document.querySelector("#filtroBuscador");
    const ordenSelect = document.querySelector("#ordenSelect");
    const formFiltros = document.querySelector("#formFiltros");

    // ----------------------------------------------
    // 1. Presionar ENTER en el buscador ejecuta buscar
    // ----------------------------------------------
    if (filtroInput) {
        filtroInput.addEventListener("keypress", function (e) {
            if (e.key === "Enter") {
                formFiltros.submit();
            }
        });
    }

    // ----------------------------------------------
    // 2. Cambiar orden automáticamente recarga la lista
    // ----------------------------------------------
    if (ordenSelect) {
        ordenSelect.addEventListener("change", function () {
            formFiltros.submit();
        });
    }

    // ----------------------------------------------
    // 3. Efecto visual en inputs (moderno)
    // ----------------------------------------------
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

    // ----------------------------------------------
    // 4. Confirmación suave al presionar "Modificar"
    // ----------------------------------------------
    const modificarBtns = document.querySelectorAll(".btn-modificar");

    modificarBtns.forEach(btn => {
        btn.addEventListener("click", function (e) {
            // Se puede agregar un efecto animado después
            console.log("Abriendo pantalla de modificación...");
        });
    });
});
