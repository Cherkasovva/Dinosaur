using UnityEngine;

namespace DinoAdventure.Utils
{
    public static class Utils
    {
        /// <summary>
        /// ¬озвращает случайное направление в горизонтальной плоскости (ось Y остаетс€ неизменной)
        /// </summary>
        /// <returns></returns>
        public static Vector3 GetRandomDir()
        {
            return new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        }
    }
}
