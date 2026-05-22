using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class FileManager : MonoBehaviour
{
    public string nombreArchivo = "JuegoGuardado";
    public string nombreDirectorio = "Partidas";

    // RÉCORDS
    public GameData datosJuego;
    public static int record;
    public static string nombreR;

    private void Awake()
    {
        LoadFile();
    }

    public void SaveToFile()
    {
        // DIRECTORIO
        if (!Directory.Exists(nombreDirectorio))
        {
            Directory.CreateDirectory(nombreDirectorio);
        }

        BinaryFormatter formatter = new BinaryFormatter();
        FileStream saveFile = File.Create(nombreDirectorio + "/" + nombreArchivo + ".bin");

        GameData datosJuego = new GameData(ManagerDisparo.puntosPlayer, 5.1f, Navegacion.nombreJugador);

        formatter.Serialize(saveFile, datosJuego);
        saveFile.Close();

        Debug.Log("Guardado en: " + Directory.GetCurrentDirectory() + "/Saves/" + nombreArchivo + ".bin");
    }

    public void LoadFile()
    {
        if (File.Exists(nombreDirectorio + "/" + nombreArchivo + ".bin"))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream saveFile = File.Open(nombreDirectorio + "/" + nombreArchivo + ".bin", FileMode.Open);

            GameData loadData = (GameData)formatter.Deserialize(saveFile);
            saveFile.Close();

            // Guardar RÉCORDS
            record = loadData.puntos;
            nombreR = loadData.nombre;

            Debug.Log("Datos cargados: " + loadData.nombre + " | " + loadData.puntos + " pts");
        }
        else
        {
            Debug.Log("Archivo no encontrado: Primera partida detectada.");
        }
    }
}