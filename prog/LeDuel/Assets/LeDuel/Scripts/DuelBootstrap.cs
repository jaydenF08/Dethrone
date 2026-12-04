using UnityEngine;
using UnityEngine.SceneManagement;

namespace LeDuel
{
    /// <summary>
    /// Filet de sécurité : si on appuie sur Play dans une scène vide « Untitled »
    /// (par exemple si la scène LeDuel n'est pas ouverte), le jeu se crée tout seul.
    /// Les autres scènes enregistrées ne sont jamais touchées.
    /// </summary>
    public static class DuelBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureGame()
        {
            if (!string.IsNullOrEmpty(SceneManager.GetActiveScene().path)) return;
            if (FindAny<DuelGame>() != null) return;
            new GameObject("Le Duel").AddComponent<DuelGame>(); // ajoute aussi PmcHost (RequireComponent)
        }

        public static T FindAny<T>() where T : Object
        {
#if UNITY_2022_2_OR_NEWER
            return Object.FindAnyObjectByType<T>();
#else
            return Object.FindObjectOfType<T>();
#endif
        }
    }
}
