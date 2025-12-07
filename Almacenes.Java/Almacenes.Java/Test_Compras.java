import java.io.InputStream;
import java.io.OutputStream;
import java.net.Socket;
import java.nio.charset.StandardCharsets;

public class Test_Compras {

    public static void main(String[] args) {

        // ===== TRAMA DE PRUEBA (DETALLE) =====
        // Formato: DETALLE;COMPRA;{NumeroIngreso}
        String trama = "DETALLE;COMPRA;1111111111";

        System.out.println("Trama enviada:");
        System.out.println("[" + trama + "]");

        try (Socket sock = new Socket("127.0.0.1", 5002)) {

            OutputStream out = sock.getOutputStream();
            InputStream in = sock.getInputStream();

            // Enviar trama
            out.write(trama.getBytes(StandardCharsets.UTF_8));
            out.flush();
            sock.shutdownOutput();  // 🔵 IMPORTANTE: indica fin del mensaje

            // Leer respuesta
            byte[] buffer = new byte[4096];
            int read = in.read(buffer);

            if (read == -1) {
                System.out.println("ERROR: No se recibió respuesta del servidor.");
                return;
            }

            String respuesta = new String(buffer, 0, read, StandardCharsets.UTF_8);

            System.out.println("\nRespuesta del servidor:");
            System.out.println("[" + respuesta + "]");

        } catch (Exception e) {
            System.out.println("\n==== ERROR EN CLIENTE ====");
            e.printStackTrace();
        }
    }
}
