// ===========================================================
//  JS PARA PANTALLA DE PROVEEDORES - NOVA ONLINE
// ===========================================================

document.addEventListener("DOMContentLoaded", function () {

    const filtroInput = document.querySelector("#filtroBuscador");
    const ordenSelect = document.querySelector("#ordenSelect");
    const formFiltros = document.querySelector("#formFiltros");

    // 1. ENTER ejecuta el filtro
    if (filtroInput) {
        filtroInput.addEventListener("keypress", function (e) {
            if (e.key === "Enter") {
                formFiltros.submit();
            }
        });
    }

    // 2. Orden automático
    if (ordenSelect) {
        ordenSelect.addEventListener("change", function () {
            formFiltros.submit();
        });
    }

    // 3. Efectos visuales modernos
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

    // 4. Botones modificar
    const modificarBtns = document.querySelectorAll(".btn-modificar");

    modificarBtns.forEach(btn => {
        btn.addEventListener("click", function () {
            console.log("Abriendo proveedor para modificar...");
        });
    });

    // 5. Confirmación suave para INACTIVAR
    const inactivarBtns = document.querySelectorAll(".btn-inactivar");

    inactivarBtns.forEach(btn => {
        btn.addEventListener("click", function (e) {
            const confirmar = confirm("¿Está seguro de inactivar este proveedor?");
            if (!confirmar) e.preventDefault();
        });
    });

});
