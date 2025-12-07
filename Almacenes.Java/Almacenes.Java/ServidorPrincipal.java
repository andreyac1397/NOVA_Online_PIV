public class ServidorPrincipal {

    public static void main(String[] args) {

        // ================================
        //   ALMACÉN 1 - Productos (5000)
        // ================================
        Thread alm1 = new Thread(
                () -> new Almacen_Servidor().start(),
                "ALM1-Productos"
        );

        // ================================
        //   ALMACÉN 2 - Proveedores (5001)
        // ================================
        Thread alm2 = new Thread(
                () -> new Almacen_Proveedor().start(),
                "ALM2-Proveedores"
        );

        // ================================
        //   ALMACÉN 3 - Compras (5002)
        // ================================
        Thread alm3 = new Thread(
                () -> new Almacen_Compras().start(),
                "ALM3-Compras"
        );

        // Iniciar todos los servidores
        alm1.start();
        alm2.start();
        alm3.start();

        System.out.println(">>> Servidores iniciados:");
        System.out.println("    - Productos (5000)");
        System.out.println("    - Proveedores (5001)");
        System.out.println("    - Compras (5002)");

        // Mantener vivo el proceso principal
        try {
            alm1.join();
            alm2.join();
            alm3.join();
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            System.err.println("Launcher interrumpido: " + e.getMessage());
        }
    }
}
