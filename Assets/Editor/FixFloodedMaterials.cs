using UnityEngine;
using UnityEditor;

public class FixFloodedMaterials : EditorWindow
{
    [MenuItem("Tools/Reparar Prefabs de Arboles")]
    public static void FixTreePrefabs()
    {
        // 1. Cargamos tus materiales reparados
        Material realTrunk = AssetDatabase.LoadAssetAtPath<Material>("Assets/Flooded_Grounds/Content/Trees/SrcMaterials/Trunk1.mat");
        Material realBranch = AssetDatabase.LoadAssetAtPath<Material>("Assets/Flooded_Grounds/Content/Trees/SrcMaterials/Branch1.mat");

        if (realTrunk == null || realBranch == null)
        {
            Debug.LogError("Error: No se encontraron los materiales originales. Verifica las rutas.");
            return;
        }

        // 2. Buscamos TODOS los Prefabs de naturaleza en tus carpetas
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Flooded_Grounds/Prefabs/Nature" });
        int fixedCount = 0;

        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

            if (prefab != null)
            {
                bool changed = false;

                // Buscamos los MeshRenderers dentro del Prefab
                MeshRenderer[] renderers = prefab.GetComponentsInChildren<MeshRenderer>(true);

                foreach (MeshRenderer renderer in renderers)
                {
                    Material[] materials = renderer.sharedMaterials;
                    for (int i = 0; i < materials.Length; i++)
                    {
                        if (materials[i] != null)
                        {
                            // Reemplazamos la basura optimizada por los materiales reales
                            if (materials[i].name.Contains("Optimized Bark"))
                            {
                                materials[i] = realTrunk;
                                changed = true;
                            }
                            else if (materials[i].name.Contains("Optimized Leaf"))
                            {
                                materials[i] = realBranch;
                                changed = true;
                            }
                        }
                    }

                    // Si hubo cambios, actualizamos el componente
                    if (changed)
                    {
                        renderer.sharedMaterials = materials;
                    }
                }

                // Guardamos los cambios permanentemente en el disco (en el Prefab)
                if (changed)
                {
                    EditorUtility.SetDirty(prefab);
                    fixedCount++;
                }
            }
        }

        // Obligamos a Unity a guardar todos los archivos modificados
        AssetDatabase.SaveAssets();
        Debug.Log($"¡Moldes originales (Prefabs) arreglados! Se actualizaron permanentemente {fixedCount} árboles en tus carpetas.");
    }
}