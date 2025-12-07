// =============================================================
//  Almacen_Servidor.java  (Java - Servidor de Productos)
//  TODA LA COMUNICACIÓN EN TEXTO PLANO (SIN CIFRADO)
//  Trama CRUD: 1 (tipo) + 10 (código) + 90 (nombre) + 8 (precio*100)
//  Listar: cliente envía solo "L" y recibe
//          OK;cod|nombre|precio|existencia;cod2|nombre2|precio2|existencia2;...
// =============================================================

import java.io.ByteArrayOutputStream;
import java.io.InputStream;
import java.io.OutputStream;
import java.net.ServerSocket;
import java.net.Socket;
import java.nio.charset.StandardCharsets;
import java.sql.*;
import java.util.Locale;
import java.util.concurrent.BlockingQueue;
import java.util.concurrent.LinkedBlockingQueue;

public class Almacen_Servidor {

    private static final int PORT = 5000;

    // SQL SERVER
    private static final String URL =
        "jdbc:sqlserver://MSI:1433;databaseName=Nova_Online;encrypt=true;trustServerCertificate=true;";
    private static final String USER = "sa";
    private static final String PASSWORD = "1234";

    private static final BlockingQueue<String> colaBitacora = new LinkedBlockingQueue<>();
    private static final String FILE_PATH = "bitacora_productos.json";

    private static void log(String mensaje) {
        colaBitacora.offer(mensaje);
    }

    public void start() {

        // Hilo de bitácora (si ya tienes la clase EscritorBitacora)
        EscritorBitacora escritor = new EscritorBitacora(FILE_PATH, colaBitacora);
        new Thread(escritor).start();

        try (ServerSocket serverSocket = new ServerSocket(PORT)) {
            System.out.println("<<<< Servidor de Almacén 1 (Productos) iniciado en puerto " + PORT + " >>>>");
            log("{\"evento\":\"inicio\",\"modulo\":\"ALM1\",\"estado\":\"OK\"}");

            while (true) {
                try (Socket clientSocket = serverSocket.accept()) {
                    clientSocket.setSoTimeout(6000);
                    handleClient(clientSocket);
                } catch (Exception e) {
                    System.err.println("ERROR manejando cliente: " + e.getMessage());
                    log("{\"evento\":\"error_cliente\",\"msg\":\"" + e.getMessage() + "\"}");
                }
            }

        } catch (Exception e) {
            System.err.println("ERROR iniciando servidor: " + e.getMessage());
            log("{\"evento\":\"error_inicio\",\"msg\":\"" + e.getMessage() + "\"}");
        }
    }

    private void handleClient(Socket clientSocket) throws Exception {

        InputStream inputStream = clientSocket.getInputStream();
        OutputStream outputStream = clientSocket.getOutputStream();

        ByteArrayOutputStream baos = new ByteArrayOutputStream();
        byte[] buf = new byte[2048];
        int n;

        while ((n = inputStream.read(buf)) > 0) {
            baos.write(buf, 0, n);
            if (n < buf.length) break;
        }

        byte[] raw = baos.toByteArray();

        if (raw.length == 0) {
            enviarError(outputStream, "ERROR: No se recibieron datos.");
            return;
        }

        // Convertir TODO a texto plano
        String frame = new String(raw, StandardCharsets.UTF_8).trim();

        System.out.println("=======================================");
        System.out.println("TRAMA RECIBIDA:");
        System.out.println("[" + frame + "]");
        System.out.println("len = " + frame.length());
        System.out.println("=======================================");

        String respuesta;

        // =============================================================
        // 1) LISTAR: el cliente envía solamente "L"
        // =============================================================
        if (frame.equals("L")) {
            System.out.println(">>> Solicitud LISTAR productos");
            respuesta = procesarListado();
            System.out.println("RESPUESTA LISTAR: " + respuesta);

            // Respuesta en TEXTO PLANO
            outputStream.write(respuesta.getBytes(StandardCharsets.UTF_8));
            outputStream.flush();
            return;
        }

        // =============================================================
        // 2) CRUD: trama fija de 109 caracteres
        // =============================================================
        if (frame.length() < 109) {
            respuesta = "ERROR: Longitud inválida (" + frame.length() + ")";
            System.out.println("RESPUESTA CRUD: " + respuesta);
            enviarError(outputStream, respuesta);
            return;
        }

        char tipoChar = frame.charAt(0);
        int mov = (tipoChar == '1') ? 1 : (tipoChar == '2') ? 2 : 3;

        String cod10  = frame.substring(1, 11);
        String nom90  = frame.substring(11, 101);
        String prec08 = frame.substring(101, 109);

        String codigo = cod10.replaceAll("[^0-9]", "");
        String nombre = nom90.trim();
        double precio = Integer.parseInt(prec08) / 100.0;

        System.out.println(">>> MOVIMIENTO CRUD:");
        System.out.println("Tipo  : " + mov);
        System.out.println("Codigo: " + codigo);
        System.out.println("Nombre: " + nombre);
        System.out.println("Precio: " + precio);

        respuesta = procesarProducto(mov, codigo, nombre, precio);
        System.out.println("RESPUESTA CRUD: " + respuesta);

        // Respuesta en TEXTO PLANO
        outputStream.write(respuesta.getBytes(StandardCharsets.UTF_8));
        outputStream.flush();
    }

    // ====== INSERT / UPDATE / DELETE ======
    private String procesarProducto(int tipo, String codigo, String nombre, double precio) {
        try {
            Class.forName("com.microsoft.sqlserver.jdbc.SQLServerDriver");

            try (Connection conn = DriverManager.getConnection(URL, USER, PASSWORD);
                 CallableStatement stmt =
                         conn.prepareCall("{call sp_Almacen1_MantenimientoProducto(?,?,?,?)}")) {

                stmt.setInt(1, tipo);
                stmt.setString(2, codigo);
                stmt.setString(3, nombre);
                stmt.setDouble(4, precio);

                try (ResultSet rs = stmt.executeQuery()) {
                    if (rs.next()) {
                        String resp = rs.getString(1);
                        log("{\"evento\":\"crud\",\"codigo\":\"" + codigo + "\",\"tipo\":" + tipo + "}");
                        return resp;
                    }
                }
            }

        } catch (Exception e) {
            e.printStackTrace();
            log("{\"evento\":\"error_crud\",\"msg\":\"" + e.getMessage() + "\"}");
            return "ERROR: " + e.getMessage();
        }

        return "ERROR: No respuesta del SP.";
    }

    // ====== LISTAR ======
    private String procesarListado() {
        System.out.println(">>> EJECUTANDO LISTADO…");

        StringBuilder sb = new StringBuilder();
        int total = 0;

        try {
            Class.forName("com.microsoft.sqlserver.jdbc.SQLServerDriver");

            try (Connection conn = DriverManager.getConnection(URL, USER, PASSWORD);
                 CallableStatement stmt =
                         conn.prepareCall("{call sp_Almacen1_ListarProductos}")) {

                System.out.println(">> SP: sp_Almacen1_ListarProductos");

                try (ResultSet rs = stmt.executeQuery()) {

                    sb.append("OK;");

                    while (rs.next()) {
                        String codigo    = rs.getString("Codigo");
                        String nombre    = rs.getString("Nombre");
                        double precio    = rs.getDouble("Precio");
                        int existencia   = rs.getInt("Existencia");

                        System.out.println("SQL => " + codigo + " | " + nombre + " | " + precio + " | " + existencia);

                        sb.append(codigo).append("|")
                          .append(nombre).append("|")
                          .append(String.format(Locale.US, "%.2f", precio)).append("|")
                          .append(existencia).append(";");
                        total++;
                    }
                }
            }

            System.out.println("TOTAL SQL = " + total);
            log("{\"evento\":\"listar\",\"total\":" + total + "}");
            return sb.toString();

        } catch (Exception e) {
            e.printStackTrace();
            log("{\"evento\":\"error_listar\",\"msg\":\"" + e.getMessage() + "\"}");
            return "ERROR: " + e.getMessage();
        }
    }

    // ====== ENVIAR ERROR EN TEXTO PLANO ======
    private void enviarError(OutputStream outputStream, String mensaje) {
        try {
            System.err.println("ENVIAR ERROR: " + mensaje);
            outputStream.write(mensaje.getBytes(StandardCharsets.UTF_8));
            outputStream.flush();
        } catch (Exception e) {
            System.err.println("Error enviando error: " + e.getMessage());
        }
    }
}
