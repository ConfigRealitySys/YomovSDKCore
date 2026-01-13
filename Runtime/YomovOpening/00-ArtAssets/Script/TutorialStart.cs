using UnityEngine;
using UnityEngine.Playables;
/// <summary>
/// 延迟播放Timeline
/// </summary>
public class Ture : MonoBehaviour
{
    public float delayTime = 10f;
    public PlayableDirector MainTime;

    private void Update()
    {
        delayTime -= Time.deltaTime;
        if (delayTime < 0)
        {
            MainTime.Play();
            Destroy(this);
        }
    }
}
