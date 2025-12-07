import java.io.ByteArrayOutputStream;
import java.io.InputStream;
import java.io.OutputStream;
import java.io.PrintWriter;
import java.io.StringWriter;
import java.net.ServerSocket;
import java.net.Socket;
import java.nio.charset.StandardCharsets;
import java.sql.*;
import java.util.concurrent.BlockingQueue;
import java.util.concurrent.LinkedBlockingQueue;

public class Almacen_Proveedor {

    // ===== Configuración general =====
    private static final int PORT = 5001; // Puerto del servidor Java (Proveedores)

    // Bitácora (JSON Lines)
    private static final BlockingQueue<String> colaBitacora = new LinkedBlockingQueue<>();
    private static final String FILE_PATH = "bitacora_proveedores.json";

    // JDBC SQL Server
    private static final String URL =
        "jdbc:sqlserver://MSI:1433;databaseName=Nova_Online;encrypt=true;trustServerCertificate=true;";
    private static final String USER = "sa";
    private static final String PASSWORD = "1234";

    static {
        try {
            Class.forName("com.microsoft.sqlserver.jdbc.SQLServerDriver");
        } catch (ClassNotFoundException e) {
            throw new RuntimeException("No se encontró el driver JDBC de SQL Server", e);
        }
    }

    // ===== Inicio del servidor =====
    public void start() {

        // Hilo escritor de bitácora
        EscritorBitacora escritor = new EscritorBitacora(FILE_PATH, colaBitacora);
        Thread hiloEscritor = new Thread(escritor, "EscritorBitacora-Alm2");
        hiloEscritor.setDaemon(true);
        hiloEscritor.start();

        System.out.println("Bitácora iniciada: " + FILE_PATH);

        try (ServerSocket serverSocket = new ServerSocket(PORT)) {
            System.out.println("Servidor ALMACÉN 2 (Proveedores) escuchando en puerto " + PORT);

            while (true) {
                try (Socket clientSocket = serverSocket.accept()) {
                    System.out.println("Conexión desde: " + clientSocket.getInetAddress());
                    handleClient(clientSocket);
                } catch (Exception e) {
                    logError("accept/handle", e);
                }
            }

        } catch (Exception e) {
            logError("startup", e);
        }
    }

    // ===== Manejar cliente =====
    // ===== Manejar cliente =====
private void handleClient(Socket clientSocket) throws Exception {

    InputStream inputStream = clientSocket.getInputStream();
    OutputStream outputStream = clientSocket.getOutputStream();

    // 1) Leer TRAMA EN TEXTO PLANO
    byte[] data = readAll(inputStream);
    if (data.length == 0) {
        enviarRespuesta(outputStream, clientSocket, "ERR|Sin datos recibidos");
        return;
    }

    // Convertir a texto directo
    String mensajePlano = new String(data, StandardCharsets.UTF_8).trim();
    System.out.println("DEBUG >>> MensajePlano RAW = [" + mensajePlano + "]");
    System.out.println("DEBUG >>> Upper = [" + mensajePlano.toUpperCase() + "]");
    System.out.println("DEBUG >>> startsWith(LISTAR;PROVEEDORES)? " 
                   + mensajePlano.toUpperCase().startsWith("LISTAR;PROVEEDORES"));


    System.out.println("Mensaje recibido (texto plano): [" + mensajePlano + "]");
    colaBitacora.offer(jsonLine("rx", "ALM2", mensajePlano));

    String respuestaServidor;

    // ==============================
    // PARTIMOS SIEMPRE EN ';'
    // ==============================
    String[] p = mensajePlano.split(";");
    // Esto loguea cuántos campos vienen:
    System.out.println("Campos recibidos: " + p.length);

    // ==============================
    // CASO ESPECIAL: LISTAR
    // ==============================
    if (p.length >= 2
            && p[0].trim().equalsIgnoreCase("LISTAR")
            && p[1].trim().equalsIgnoreCase("PROVEEDORES")) {

        System.out.println("-> Petición LISTAR PROVEEDORES detectada");
        respuestaServidor = listarProveedores();

    } else {

        // ==============================
        // CASOS 3/4: MANTENIMIENTO
        // ==============================
        if (p.length < 7) {
            System.out.println("DEBUG >>> Entrando a bloque de mantenimiento");
            System.out.println("DEBUG >>> p.length = " + p.length);
            for (int i = 0; i < p.length; i++) {
                System.out.println("DEBUG >>> p[" + i + "] = [" + p[i] + "]");
}

            respuestaServidor = "ERR|Formato inválido (se esperaban 7 campos)";
        } else {

            String cedula, empresa, contacto, telefono, correo, estado;
            int transaccion;

            // Formato A: Tipo;Cedula;Empresa;...
            if (p[0].trim().matches("\\d+")) {
                transaccion = Integer.parseInt(p[0].trim());
                cedula      = p[1].trim();
                empresa     = p[2].trim();
                contacto    = p[3].trim();
                telefono    = p[4].trim();
                correo      = p[5].trim();
                estado      = p[6].trim();
            } else {
                // Formato B: Cedula;Empresa;Contacto;Telefono;Correo;Estado;Tipo
                cedula      = p[0].trim();
                empresa     = p[1].trim();
                contacto    = p[2].trim();
                telefono    = p[3].trim();
                correo      = p[4].trim();
                estado      = p[5].trim();
                transaccion = Integer.parseInt(p[6].trim());
            }

            // Remapeo UI -> SP (1/2 → 3/4)
            int op = (transaccion == 1) ? 3 :
                     (transaccion == 2) ? 4 : transaccion;

            if (op != 3 && op != 4) {
                respuestaServidor = "ERR|Tipo inválido (solo 1/2 o 3/4)";
            } else {
                respuestaServidor = procesarProveedor(
                    cedula, empresa, contacto, telefono, correo, estado, op
                );
            }
        }
    }

    // 3) Responder en TEXTO PLANO
    System.out.println("Respuesta a enviar: " + respuestaServidor);
    colaBitacora.offer(jsonLine("proc", "ALM2", respuestaServidor));
    enviarRespuesta(outputStream, clientSocket, respuestaServidor);
}



    // ===== Invocar SP de mantenimiento =====
    private String procesarProveedor(String cedula, String empresa, String contacto,
                                     String telefono, String correo, String estado, int op) {
        try (Connection conn = DriverManager.getConnection(URL, USER, PASSWORD);
             CallableStatement stmt = conn.prepareCall(
                     "{call dbo.sp_Almacen2_MantenimientoProveedor(?,?,?,?,?,?,?,?)}"
             )) {

            // Convertir estado
            int estadoInt;
            if ("A".equalsIgnoreCase(estado))      estadoInt = 1;
            else if ("I".equalsIgnoreCase(estado)) estadoInt = 2;
            else estadoInt = Integer.parseInt(estado);

            // Parámetros EXACTOS del SP
            stmt.setInt(1, op);
            stmt.setString(2, cedula);
            stmt.setString(3, empresa);
            stmt.setString(4, contacto);
            stmt.setString(5, telefono);
            stmt.setString(6, correo);
            stmt.setInt(7, estadoInt);

            stmt.registerOutParameter(8, Types.NVARCHAR);

            stmt.execute();

            String r = stmt.getString(8);
            return (r == null || r.isEmpty()) ? "ERR|Sin respuesta del SP" : r;

        } catch (Exception e) {
            logError("db", e);
            return "ERR|" + e.getMessage();
        }
    }

    // ===== NUEVO: listar proveedores =====
    // ===== LISTAR PROVEEDORES =====
private String listarProveedores() {
    StringBuilder sb = new StringBuilder();

    String sql =
        "SELECT CedulaJuridica, NombreEmpresa, NombreContacto, " +
        "       Telefono, Email, Estado " +
        "FROM Proveedores";

    try (Connection conn = DriverManager.getConnection(URL, USER, PASSWORD);
         PreparedStatement ps = conn.prepareStatement(sql);
         ResultSet rs = ps.executeQuery()) {

        while (rs.next()) {

            if (sb.length() > 0) {
                sb.append("#");  // separador de filas
            }

            sb.append(rs.getString("CedulaJuridica")).append(";")
              .append(rs.getString("NombreEmpresa")).append(";")
              .append(rs.getString("NombreContacto")).append(";")
              .append(rs.getString("Telefono")).append(";")
              .append(rs.getString("Email")).append(";")
              .append(rs.getString("Estado"));
        }

    } catch (Exception e) {
        logError("listarProveedores-db", e);
        return "ERR|" + e.getMessage();
    }

    if (sb.length() == 0) {
        return "OK|SIN_DATOS";
    }

    return "OK|" + sb.toString();
}



    // ===== Enviar respuesta en TEXTO PLANO =====
    private void enviarRespuesta(OutputStream out, Socket sock, String plain) throws Exception {
        try {
            out.write(plain.getBytes(StandardCharsets.UTF_8));
            out.flush();
            sock.shutdownOutput();

            colaBitacora.offer(jsonLine("tx", "ALM2", plain));
        } catch (Exception e) {
            logError("encrypt", e);
            String fallback = "ERR|No se pudo enviar respuesta: " + e.getMessage();
            out.write(fallback.getBytes(StandardCharsets.UTF_8));
            out.flush();
            sock.shutdownOutput();
        }
    }

    // ===== Utilidades =====
    private static byte[] readAll(InputStream in) throws Exception {
        byte[] buf = new byte[4096];
        int n;
        try (ByteArrayOutputStream baos = new ByteArrayOutputStream()) {
            while ((n = in.read(buf)) != -1)
                baos.write(buf, 0, n);
            return baos.toByteArray();
        }
    }

    private static String jsonLine(String evento, String modulo, String msg) {
        String safe = msg.replace("\\", "\\\\")
                         .replace("\"", "\\\"")
                         .replace("\n", "\\n");
        return "{\"evento\":\"" + evento + "\",\"mod\":\"" + modulo + "\",\"msg\":\"" + safe + "\"}";
    }

    private static void logError(String where, Exception e) {
        StringWriter sw = new StringWriter();
        e.printStackTrace(new PrintWriter(sw));
        String st = sw.toString();
        System.err.println("[" + where + "] " + e.getMessage());
        colaBitacora.offer(jsonLine("err", "ALM2",
                where + " :: " + e.getMessage() + " :: " + st.replace("\n", "\\n")));
    }

    
}
