using System.Collections;
using UnityEngine;

public class GamePlay : MonoBehaviour
{
    public Transform player;
    public Transform posts;
    public bool isMoving = false;

    IEnumerator move(int times)
    {
        isMoving = true;

        for (int i = 0; i < times; i++)
        {
            int nextIndex = 0;

            if (player.parent != null && player.parent.parent == posts)
            {
                int current = player.parent.GetSiblingIndex();
                nextIndex = current + 1;
            }
            else
            {
                nextIndex = 0;
            }

            if (nextIndex >= posts.childCount)
            {
            
                break;
            }

            player.SetParent(posts.GetChild(nextIndex), false);

            float timeout = 1.0f;
            float t = 0f;
            while (player.localPosition.magnitude > 0.05f && t < timeout)
            {
                t += Time.deltaTime;
                yield return null;
            }

            player.localPosition = Vector2.zero;

            yield return new WaitForSeconds(0.7f);
        }

        isMoving = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isMoving)
        {
            StartCoroutine(move(4));
        }
    }
}

// INI KODE DARI YT NYA, TPI DI AKU GA WORTH, GA SESUAI EKSPEKTASI SOALNYA, DIA GA MULAI DARI 1 JALANNYA, TPI LANGSUNG KE 6, JDI KU GANTI YG ATAS
//using System.Collections;
//using UnityEngine;

//public class GamePlay : MonoBehaviour
//{
//    public Transform player, posts;
//    IEnumerator move(int times)
//    {
//        for (int i = 0; i < times; i++)
//        {
//            if (player.parent != posts)
//            {
//                player.parent = posts.GetChild(0);
//            }
//            else
//            {
//                player.parent = posts.GetChild(player.parent.GetSiblingIndex() + 1);
//            }
//            player.localPosition = Vector2.zero;
//            yield return new WaitForSeconds(0.7f);
//        }
//    }
//    void Update()
//    {
//        if (Input.GetKeyDown(KeyCode.Space))
//        {
//            StartCoroutine(move(4));
//        }
//    }
//}



