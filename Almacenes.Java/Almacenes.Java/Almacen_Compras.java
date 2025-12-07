import java.io.ByteArrayOutputStream;
import java.io.InputStream;
import java.io.OutputStream;
import java.net.ServerSocket;
import java.net.Socket;
import java.nio.charset.StandardCharsets;
import java.sql.*;

public class Almacen_Compras {

    private static final int PORT = 5002;
    private static final String URL =
        "jdbc:sqlserver://localhost:1433;databaseName=Nova_Online;encrypt=true;trustServerCertificate=true;";
    private static final String USER = "sa";
    private static final String PASSWORD = "1234";

    public static void main(String[] args) {
        new Almacen_Compras().start();
    }

    public void start() {
        System.out.println("===== Servidor ALMACÉN 3 (Compras) iniciado en puerto " + PORT + " =====");

        try (ServerSocket serverSocket = new ServerSocket(PORT)) {
            while (true) {
                try (Socket clientSocket = serverSocket.accept()) {
                    System.out.println("Cliente conectado.");
                    handleClient(clientSocket);
                } catch (Exception ex) {
                    System.err.println("Error manejando cliente: " + ex.getMessage());
                }
            }
        } catch (Exception ex) {
            System.err.println("Error iniciando servidor: " + ex.getMessage());
        }
    }

    private void handleClient(Socket clientSocket) throws Exception {
        InputStream inputStream = clientSocket.getInputStream();
        OutputStream outputStream = clientSocket.getOutputStream();

        ByteArrayOutputStream ms = new ByteArrayOutputStream();
        byte[] buffer = new byte[2048];
        int read;

        while ((read = inputStream.read(buffer)) > 0) {
            ms.write(buffer, 0, read);
            if (read < buffer.length) break;
        }

        String mensaje = new String(ms.toByteArray(), StandardCharsets.UTF_8).trim();

        if (mensaje.isEmpty()) {
            outputStream.write("ERR|No se recibió ninguna trama".getBytes(StandardCharsets.UTF_8));
            outputStream.flush();
            return;
        }

        System.out.println("Trama recibida: " + mensaje);

        String[] p = mensaje.split(";");
        String respuesta;

        // ===== DETALLE COMPRA =====
        if (p.length >= 3
                && p[0].trim().equalsIgnoreCase("DETALLE")
                && p[1].trim().equalsIgnoreCase("COMPRA")) {

            String numeroIngreso = p[2].trim();
            System.out.println("Petición DETALLE COMPRA para ID = [" + numeroIngreso + "]");

            String detalle = obtenerDetalleCompra(numeroIngreso);

            System.out.println("Respuesta enviada al cliente: " + detalle);
            outputStream.write(detalle.getBytes(StandardCharsets.UTF_8));
            outputStream.flush();
            return;
        }

        // ===== LISTAR COMPRAS =====
        if (p.length >= 2
                && p[0].trim().equalsIgnoreCase("LISTAR")
                && p[1].trim().equalsIgnoreCase("COMPRAS")) {

            String filtro = (p.length >= 3) ? p[2].trim() : "";
            System.out.println("Petición LISTAR COMPRAS, filtro = [" + filtro + "]");
            respuesta = listarCompras(filtro);

            System.out.println("Respuesta enviada al cliente: " + respuesta);
            outputStream.write(respuesta.getBytes(StandardCharsets.UTF_8));
            outputStream.flush();
            return;
        }

        // ===== REGISTRAR COMPRA (tipo 5) =====
        if (p.length < 6) {
            outputStream.write("ERR|Formato inválido".getBytes(StandardCharsets.UTF_8));
            outputStream.flush();
            return;
        }

        String tipo           = p[0].trim();
        String numeroIngreso  = p[1].trim();
        String fechaCompra    = p[2].trim();
        String cedula         = p[3].trim();
        String codigoProducto = p[4].trim();
        String cantidad       = p[5].trim();

        System.out.println("Fecha enviada cruda: [" + fechaCompra + "]");
        fechaCompra = fechaCompra.replaceAll("[^0-9]", "");
        System.out.println("Fecha limpia: [" + fechaCompra + "]");

        respuesta = procesarCompra(tipo, numeroIngreso, fechaCompra, cedula, codigoProducto, cantidad);

        System.out.println("Respuesta enviada al cliente: " + respuesta);

        outputStream.write(respuesta.getBytes(StandardCharsets.UTF_8));
        outputStream.flush();
    }

    // ===== LISTAR COMPRAS =====
    private String listarCompras(String filtro) {
        StringBuilder sb = new StringBuilder();

        try (Connection conn = DriverManager.getConnection(URL, USER, PASSWORD);
             CallableStatement stmt = conn.prepareCall("{call dbo.sp_Almacen3_ListarCompras(?)}")) {

            if (filtro == null || filtro.isEmpty()) {
                stmt.setNull(1, Types.NVARCHAR);
            } else {
                stmt.setString(1, filtro);
            }

            try (ResultSet rs = stmt.executeQuery()) {
                while (rs.next()) {

                    if (sb.length() > 0) sb.append("#");

                    sb.append(rs.getString("NumeroIngreso")).append(";")
                      .append(rs.getString("FechaCompra")).append(";")
                      .append(rs.getString("CedulaJuridica")).append(";")
                      .append(rs.getString("NombreEmpresa"));
                }
            }

        } catch (Exception e) {
            e.printStackTrace();
            return "ERR|" + e.getMessage();
        }

        return (sb.length() == 0) ? "OK|SIN_DATOS" : "OK|" + sb.toString();
    }

    // ===== REGISTRAR COMPRA =====
    private String procesarCompra(String tipo, String numeroIngreso, String fechaCompra,
                              String cedula, String codigoProducto, String cantidad) {

    try {
        Class.forName("com.microsoft.sqlserver.jdbc.SQLServerDriver");

        if (!tipo.equals("5"))
            return "ERROR: Tipo de transacción inválido (debe ser 5).";

        // Mantener ceros a la izquierda
        String cod = codigoProducto.replaceAll("[^0-9]", "");
        cod = String.format("%10s", cod).replace(' ', '0');

        int cant = Integer.parseInt(cantidad.replaceAll("[^0-9]", ""));

        try (Connection conn = DriverManager.getConnection(URL, USER, PASSWORD);
             CallableStatement stmt = conn.prepareCall("{call sp_Almacen3_ComprasProductos(?,?,?,?,?,?)}")) {

            stmt.setString(1, tipo);
            stmt.setString(2, numeroIngreso);
            stmt.setString(3, fechaCompra);
            stmt.setString(4, cedula);
            stmt.setString(5, cod);   // CHAR(10)
            stmt.setInt(6, cant);

            ResultSet rs = stmt.executeQuery();

            if (rs.next()) {
                String r = rs.getString(1);
                return r != null ? r : "ERROR: Respuesta nula del SP";
            }

            return "ERROR: No hubo respuesta del SP.";
        }

    } catch (NumberFormatException e) {
        return "ERROR: Código de producto o cantidad inválidos.";
    } catch (Exception e) {
        return "ERROR en servidor: " + e.getMessage();
    }
}


    // ===== DETALLE COMPRA =====
    private String obtenerDetalleCompra(String numeroIngreso) {

        StringBuilder sb = new StringBuilder();

        try (Connection conn = DriverManager.getConnection(URL, USER, PASSWORD);
             CallableStatement stmt = conn.prepareCall("{call dbo.sp_ObtenerDetalleCompra(?)}")) {

            stmt.setString(1, numeroIngreso);

            try (ResultSet rs = stmt.executeQuery()) {

                while (rs.next()) {

                    if (sb.length() > 0) sb.append("#");

                    sb.append(rs.getString("CodigoProducto")).append(";")
                      .append(rs.getString("NombreProducto")).append(";")
                      .append(rs.getString("Cantidad"));
                }
            }

        } catch (Exception e) {
            e.printStackTrace();
            return "ERR|" + e.getMessage();
        }

        return (sb.length() == 0) ? "OK|SIN_DETALLE" : "OK|" + sb.toString();
    }

}
