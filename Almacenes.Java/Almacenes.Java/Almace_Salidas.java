import java.io.IOException;
import java.net.ServerSocket;
import java.net.Socket;
import java.util.concurrent.BlockingQueue;
import java.util.concurrent.LinkedBlockingQueue;

public class Almace_Salidas {

    // Puerto para Almacén 4 (Salida de Productos)
    private static final int PORT = 5004;

    //hilo escritor 
    private static final BlockingQueue<String> colaBitacora = new LinkedBlockingQueue<>(); 
    private static final String FILE_PATH = "bitacora_salidas.json"; // Archivo para el log

    public static void main(String[] args) {

        //hilo escritor para bitacora 
        // Asumiendo que la clase EscritorBitacora existe y está definida en otro archivo.
        EscritorBitacora escritor = new EscritorBitacora(FILE_PATH, colaBitacora);
        Thread hiloEscritor = new Thread(escritor);
        hiloEscritor.start();

        System.err.println("<<<Registro de movimiento en Bitacora>>>"+FILE_PATH);
        
        try (ServerSocket serverSocket = new ServerSocket(PORT)) {
            System.out.println("Servidor Almacén 4 (Salida) iniciado en el puerto " + PORT);

            while (true) {
                Socket clientSocket = serverSocket.accept();
                System.out.println("Conexión entrante desde Verificador 2: " + clientSocket.getInetAddress());

                // CORRECCIÓN CLAVE: Pasamos el 'clientSocket' Y la 'colaBitacora'
                SalidaHandler handler = new SalidaHandler(clientSocket, colaBitacora);
                Thread handlerThread = new Thread(handler);
                handlerThread.start();
            }

        } catch (IOException e) {
            System.err.println("Error al iniciar o ejecutar el servidor: " + e.getMessage());
        }
    }
}
    
    // EN TERMINAL EJECUTAR ESTO PARA QUE FUNCIONE 
    //1
    //javac -cp ".;lib/mssql-jdbc-13.2.0.jre8.jar;lib/json-20240303.jar" Almace_Salidas.java EnvioBitacora.java


    //2
    //java -cp ".;lib/mssql-jdbc-13.2.0.jre8.jar;lib/json-20240303.jar" Almace_Salidas
