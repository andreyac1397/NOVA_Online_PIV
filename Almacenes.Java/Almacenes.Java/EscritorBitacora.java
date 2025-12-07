import java.io.*;
import java.nio.file.Files; // Necesario para la lectura de bytes
import java.nio.file.Paths; // Necesario para la lectura de bytes
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.concurrent.BlockingQueue;
import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

public class EscritorBitacora implements Runnable {
    private final String archivo;
    private final BlockingQueue<String> cola;

    public EscritorBitacora(String archivo, BlockingQueue<String> cola) {
        this.archivo = archivo;
        this.cola = cola;
    }

    @Override
    public void run() {
        while (true) {
            String trama = null;
            try {
                // Espera hasta que haya una trama en la cola
                trama = cola.take();

                // Creamos la variable jsonString con el contenido de la trama
                String jsonString = trama;

                // 🔹 Limpieza robusta del texto recibido (esencial)
                // Usar \uFEFF es más fiable para eliminar el BOM
                jsonString = jsonString.trim().replace("\uFEFF", "");

               

                // Verificación y corrección de límites (Aísla solo el objeto JSON)
                int inicio = jsonString.indexOf('{');
                int fin = jsonString.lastIndexOf('}');
                
                if (inicio != -1 && fin != -1 && fin > inicio) {
                    jsonString = jsonString.substring(inicio, fin + 1);
                } else {
                    // Si no tiene el formato JSON básico ({} o no se pudo aislar), lo ignoramos.
                    System.err.println(" Trama no válida ignorada (no es objeto JSON): " + trama);
                    continue;
                }
                
                // Crear el objeto JSON base
                JSONObject jsonDatos = new JSONObject(jsonString);

                // Agregar la fecha y empaquetar
                JSONObject registro = new JSONObject();
                String fecha = new SimpleDateFormat("dd/MM/yyyy HH:mm:ss").format(new Date());
                registro.put("FechaBitacora", fecha);
                registro.put("Datos", jsonDatos);

                // Guardar el registro en la bitácora
                guardarRegistro(registro);

                System.out.println(" Registro agregado correctamente a la bitácora.");

            } catch (JSONException e) {
                System.err.println(" Error JSON al procesar bitácora: " + e.getMessage());
                if (trama != null) {
                    System.err.println("Trama fallida completa (con limpieza): |" + trama + "|");
                }
            } catch (Exception e) {
                System.err.println(" Error general en EscritorBitacora: " + e.getMessage());
                e.printStackTrace();
            }
        }
    }

    // Guarda el registro dentro de un arreglo JSON en el archivo
    private synchronized void guardarRegistro(JSONObject nuevoRegistro) throws IOException {
        JSONArray bitacoraArray;
        File file = new File(archivo);

        // LEER CONTENIDO EXISTENTE (MODIFICADO AQUÍ)
        if (file.exists() && file.length() > 0) {
            try {
                // Leer todo el contenido como una cadena. Usamos Files.readAllBytes para
                // leer archivos grandes correctamente sin problemas de saltos de línea.
                String contenido = new String(Files.readAllBytes(Paths.get(archivo)));
                
                // 1. Limpieza estricta: Elimina el BOM y recorta espacios
                contenido = contenido.trim().replace("\uFEFF", "");

                if (contenido.isEmpty()) {
                    bitacoraArray = new JSONArray(); // Si estaba vacío después de la limpieza
                } else {
                    // 2. Intentar parsear el contenido limpio como un ARRAY JSON
                    bitacoraArray = new JSONArray(contenido);
                }
                
            } catch (JSONException e) {
                // Si la lectura falló por JSONException, el archivo estaba corrupto 
                // o en un formato antiguo (como el de uno por línea), lo inicializamos
                // como vacío para evitar que el servidor se caiga al inicio.
                System.err.println(" Error JSON al cargar el archivo de bitácora. Creando un nuevo array.");
                bitacoraArray = new JSONArray();
            } catch (Exception e) {
                // Otro error de lectura (ej. permisos), inicializamos array vacío.
                System.err.println(" Error general al cargar el archivo de bitácora: " + e.getMessage());
                bitacoraArray = new JSONArray();
            }
        } else {
            // El archivo no existe o está vacío. ¡Inicio correcto!
            bitacoraArray = new JSONArray();
        }

        // Agregar el nuevo registro
        bitacoraArray.put(nuevoRegistro);

        // Reescribir el archivo en formato JSON válido y legible
        try (PrintWriter out = new PrintWriter(new FileWriter(file))) {
            // Usar toString(4) para un formato bonito con 4 espacios de indentación
            out.println(bitacoraArray.toString(4)); 
        }
    }
}


//javac -cp ".;lib/json-20240303.jar" EscritorBitacora.java
//