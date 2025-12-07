import java.io.*;
import java.net.*;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.concurrent.BlockingQueue;
import java.util.concurrent.LinkedBlockingQueue;
import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

public class Almacen_Bitacora {
    private static final int PORT = 5007;
    private static final String FILE_PATH = "bitacora.json";
    private static final BlockingQueue<String> colaBitacora = new LinkedBlockingQueue<>();

    public static void main(String[] args) {
        // Crear e iniciar el hilo que escribe en la bitácora
        Thread hiloEscritor = new Thread(new EscritorBitacora(FILE_PATH, colaBitacora));
        hiloEscritor.start();

        try (ServerSocket server = new ServerSocket(PORT)) {
            System.out.println("📡 Almacén 5 Bitácora escuchando en puerto " + PORT);

            while (true) {
                Socket socket = server.accept();
                new Thread(() -> procesar(socket)).start();
            }
        } catch (IOException e) {
            e.printStackTrace();
        }
    }

    private static void procesar(Socket socket) {
        try (BufferedReader in = new BufferedReader(new InputStreamReader(socket.getInputStream()))) {
            String trama = in.readLine();
            if (trama != null && !trama.isBlank()) {
                colaBitacora.offer(trama.trim());
                System.out.println("✅ Trama recibida y encolada para bitácora.");
            }
        } catch (IOException e) {
            System.err.println("⚠️ Error de lectura de socket en Bitácora: " + e.getMessage());
        }
    }
}







// javac -cp ".;lib/json-20240303.jar;lib/mssql-jdbc-13.2.0.jre8.jar" Almacen_Bitacora.java

//java -cp ".;lib/json-20240303.jar;lib/mssql-jdbc-13.2.0.jre8.jar" Almacen_Bitacora


