import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.PrintWriter;
import java.net.Socket;
import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.util.concurrent.BlockingQueue;
import java.util.List;
import java.util.ArrayList;
import java.text.SimpleDateFormat;
import java.util.Date;
import org.json.JSONObject;

public class SalidaHandler implements Runnable {

    private final Socket clientSocket;
    // La cola de bitácora debe ser final
    private final BlockingQueue<String> colaBitacora; 
    
    // --- CONFIGURACIÓN SQL SERVER ---
    private static final String DB_URL = "jdbc:sqlserver://localhost:1433;databaseName=Nova_Online;encrypt=false;trustServerCertificate=true;";
    private static final String USER = "AlmacenUser"; 
    private static final String PASS = "Almacen1234"; 

    /**
     * Constructor: Recibe el socket y la cola de bitácora (CORREGIDO).
     */
    // 🛠️ FIX: Ahora el constructor SÍ acepta la cola como argumento
    public SalidaHandler(Socket socket, BlockingQueue<String> cola) { 
        this.clientSocket = socket;
        this.colaBitacora = cola; // Asignación correcta
    }
    
    private Connection getConnection() throws SQLException {
        try {
            Class.forName("com.microsoft.sqlserver.jdbc.SQLServerDriver");
        } catch (ClassNotFoundException e) {
            throw new SQLException("Fallo al cargar el driver JDBC: " + e.getMessage());
        }
        return DriverManager.getConnection(DB_URL, USER, PASS);
    }

    /**
     * Registra un mensaje en la cola de bitácora usando formato JSON estructurado.
     */
    private void log(String mensaje, String tipo, String datos) {
        try {
            JSONObject json = new JSONObject();
            json.put("Componente", "Almacen_Salidas");
            json.put("TipoMovimiento", tipo);
            json.put("Mensaje", mensaje);
            json.put("Detalle", datos);
            // 🛠️ FIX: Usar la clase estática EnvioBitacora para centralizar el envío por socket
            EnvioBitacora.enviar(json); 
        } catch(Exception e) { 
            // Si falla la conversión a JSON o el envío, logueamos la falla
            System.err.println("Error al intentar loguear a la bitacora: " + e.getMessage());
        }
    }

    @Override
    public void run() {
        String respuesta = "ERROR";
        String trama = null;
        try (
            BufferedReader in = new BufferedReader(new InputStreamReader(clientSocket.getInputStream()));
            PrintWriter out = new PrintWriter(clientSocket.getOutputStream(), true)
        ) {
            trama = in.readLine();
            
            if (trama == null || trama.isEmpty()) {
                respuesta = "ERROR: Trama vacía";
                log(respuesta, "FALLO", "Sin datos recibidos");
            } else {
                log("Trama de salida recibida", "ENTRADA", trama);
                respuesta = procesarSalida(trama);
                log("Respuesta de salida enviada", "SALIDA", respuesta);
            }
            out.println(respuesta);
        } catch (IOException e) {
            log("Error de comunicación I/O", "ERROR_GENERAL", e.getMessage() + " Trama: " + trama);
            System.err.println("Error de comunicación: " + e.getMessage());
        } finally {
            try {
                clientSocket.close();
            } catch (IOException e) {
                System.err.println("Error al cerrar el socket: " + e.getMessage());
            }
        }
    }
    
    private String procesarSalida(String trama) {
        Connection conn = null;
        try {
            conn = getConnection();
            conn.setAutoCommit(false); 

            // 1. ANÁLISIS DE TRAMA Y EXTRACCIÓN DE PRODUCTOS (Lógica de ancho fijo)
            if (trama.length() < 21) {
                log("Trama muy corta", "FALLO", trama);
                return "DATO INVÁLIDO";
            }
            
            String tipoTransaccion = trama.substring(0, 1); // 1 caracter
            String numFactura = trama.substring(1, 11).trim(); // 10 caracteres
            String fechaVenta = trama.substring(11, 21).trim(); // 10 caracteres
            
            if (!tipoTransaccion.equals("4")) {
                log("Tipo de transacción incorrecto", "FALLO", tipoTransaccion);
                return "DATO INVÁLIDO";
            }

            int posicion = 21;
            List<String[]> productos = new ArrayList<>(); 
            
            while (posicion < trama.length()) {
                // Cada bloque de producto es de 17 caracteres (10 código + 7 cantidad)
                if (posicion + 17 > trama.length()) {
                    log("Trama de producto incompleta al final", "FALLO", trama.substring(posicion));
                    break; 
                }
                String codigoProducto = trama.substring(posicion, posicion + 10).trim(); 
                posicion += 10;
                String cantidad = trama.substring(posicion, posicion + 7).trim();
                posicion += 7;
                
                // Solo añadir si ambos campos no están vacíos
                if (!codigoProducto.isEmpty() && !cantidad.isEmpty()) {
                    productos.add(new String[]{codigoProducto, cantidad});
                }
            }
            
            if (productos.isEmpty()) {
                log("No hay productos válidos en la trama", "FALLO", trama);
                return "ERROR: No hay productos en la trama."; 
            }

            // Usamos el código del primer producto para el encabezado (puede que quieras ID_Cliente/Vendedor)
            String primerCodigo = productos.get(0)[0];
            
            // 2. Validación de Inventario
            for (String[] prod : productos) {
                String codigo = prod[0];
                int cantidadSolicitada = Integer.parseInt(prod[1]);
                
                // 2a. Validar existencia del producto
                String checkProdSql = "SELECT COUNT(*) FROM Productos WHERE Codigo_Producto = ?";
                try (PreparedStatement checkStmt = conn.prepareStatement(checkProdSql)) {
                    checkStmt.setInt(1, Integer.parseInt(codigo));
                    try (ResultSet rs = checkStmt.executeQuery()) {
                        if (rs.next() && rs.getInt(1) == 0) {
                            log("Producto inválido para salida", "FALLO_VALIDACION", codigo);
                            return "PRODUCTO INVÁLIDO";
                        }
                    }
                }

                // 2b. Validar cantidad disponible en Inventario
                // Nota: Usamos 'Existencia' (con 'E' mayúscula) según tu confirmación.
                String checkInvSql = "SELECT Existencia FROM Inventario WHERE Codigo_Producto = ?"; 
                try (PreparedStatement checkStmt = conn.prepareStatement(checkInvSql)) {
                    checkStmt.setInt(1, Integer.parseInt(codigo));
                    try (ResultSet rs = checkStmt.executeQuery()) {
                        if (!rs.next() || rs.getInt("Existencia") < cantidadSolicitada) {
                            log("Stock insuficiente para salida", "FALLO_VALIDACION", "Prod: " + codigo + ", Solicitado: " + cantidadSolicitada);
                            return "STOCK INSUFICIENTE";
                        }
                    }
                }
            }

            // 3. Ejecución de la Transacción (si todo es válido)

            // 3a. Insertar ENCABEZADO (Salidas)
            String insertSalidaSql = "INSERT INTO Salidas (No_Factura, Codigo_Producto, Cantidad_Total, Fecha) VALUES (?, ?, ?, ?)";
            try (PreparedStatement insertSalidaStmt = conn.prepareStatement(insertSalidaSql)) {
                // Cantidad total ficticia, ya que la trama no la provee, usamos la del primer producto o 0
                int totalFicticio = Integer.parseInt(productos.get(0)[1]); 
                
                insertSalidaStmt.setString(1, numFactura);
                insertSalidaStmt.setInt(2, Integer.parseInt(primerCodigo));
                insertSalidaStmt.setInt(3, totalFicticio); // Cantidad total del primer producto (AJUSTAR SI NECESITAS EL TOTAL REAL)
                insertSalidaStmt.setString(4, fechaVenta); // Fecha
                
                insertSalidaStmt.executeUpdate();
            }

            // 3b. Insertar DETALLE (Detalle_Salida) y actualizar Inventario
            String insertDetalleSql = "INSERT INTO Detalle_Salida (No_Factura, Codigo_Producto, Cantidad) VALUES (?, ?, ?)";
            String updateInventarioSql = "UPDATE Inventario SET Existencia = Existencia - ? WHERE Codigo_Producto = ?";
            
            for (String[] prod : productos) {
                int codigo = Integer.parseInt(prod[0]);
                int cantidad = Integer.parseInt(prod[1]);
                
                // 3b.1. Insertar en Detalle_Salida
                try (PreparedStatement insertDetalleStmt = conn.prepareStatement(insertDetalleSql)) {
                    insertDetalleStmt.setString(1, numFactura);
                    insertDetalleStmt.setInt(2, codigo); // Codigo_Producto
                    insertDetalleStmt.setInt(3, cantidad); // Cantidad
                    insertDetalleStmt.executeUpdate();
                }

                // 3b.2. Actualizar Inventario (RESTA)
                try (PreparedStatement updateInvStmt = conn.prepareStatement(updateInventarioSql)) {
                    updateInvStmt.setInt(1, cantidad);
                    updateInvStmt.setInt(2, codigo);
                    updateInvStmt.executeUpdate();
                }
            }

            conn.commit();
            log("Transaccion de Salida exitosa", "EXITO", "Factura: " + numFactura);
            return "EXITOSO";

        } catch (NumberFormatException e) {
            log("Error de formato de número", "FALLO", e.getMessage());
            return "DATO INVÁLIDO"; 
        } catch (SQLException e) {
            log("Error de Base de Datos", "ERROR_SQL", e.getMessage());
            System.err.println("Error de Base de Datos (SQL Server): " + e.getMessage());
            try { if (conn != null) conn.rollback(); } catch (SQLException rollbackEx) { /* Ignorar */ }
            return "ERROR";
        } catch (Exception e) {
            log("Error general en el proceso", "ERROR_GENERAL", e.getMessage());
            System.err.println("Error general en el proceso: " + e.getMessage());
            return "ERROR";
        } finally {
            try { if (conn != null) conn.close(); } catch (SQLException e) { /* Ignorar */ }
        }
    }
}