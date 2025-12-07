import java.io.*;
import java.net.*;
import org.json.JSONObject;

public class EnvioBitacora {
    public static void enviar(JSONObject json) {
        try (Socket socket = new Socket("localhost", 5004);
             PrintWriter out = new PrintWriter(socket.getOutputStream(), true)) {

            out.println(json.toString());
            System.out.println(" Registro enviado a bitácora.");
        } catch (IOException e) {
            System.out.println(" No se pudo conectar con el Almacén 5 (bitácora): " + e.getMessage());
        }
    }
}
